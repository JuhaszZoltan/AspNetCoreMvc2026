// 33.3–33.5: egy nyitott beszélgetés.
import { ApiError, getJson, send } from "./api.js";
import { connected, connection } from "./chat-live.js";
import { find } from "./dom.js";

// A szerver MessageRow rekordja.
interface MessageRow {
    id: number;
    isMine: boolean;
    text: string;
    time: string;
    clientId: string;
}

const list = find<HTMLElement>("#messageList");
const template = find<HTMLTemplateElement>("#messageTemplate");
const typing = find<HTMLElement>("#typing");
const seen = find<HTMLElement>("#seen");
const offline = find<HTMLElement>("#offline");
const form = document.querySelector<HTMLFormElement>("#messageForm");

const conversationId = Number(list.dataset.conversationId);
const url = `/api/messages/${conversationId}`;
let partnerReadId = Number(list.dataset.partnerReadId);

// ---- Megjelenítés ----

function createBubble(text: string, isMine: boolean): HTMLElement {
    const copy = template.content.cloneNode(true) as DocumentFragment;
    const bubble = find<HTMLElement>(".message", copy);
    bubble.classList.toggle("mine", isMine);
    // textContent: amit a másik fél írt, az szöveg, nem HTML.
    find(".message-text", bubble).textContent = text;
    delete bubble.dataset.id;
    return bubble;
}

// Ugyanaz az üzenet háromfelől is jöhet: a küldés válaszaként, a SignalR-en
// és a pótlásból. Akárhányszor jön, egyszer látszik, és a helyére kerül.
function show(message: MessageRow): void {
    if (list.querySelector(`[data-id="${message.id}"]`) !== null) {
        return;
    }
    // Ha én küldtem erről a lapról, a buboréka már ott van, csak azonosító nélkül.
    const bubble = list.querySelector<HTMLElement>(
        `.message:not([data-id])[data-client-id="${message.clientId}"]`)
        ?? createBubble(message.text, message.isMine);
    bubble.dataset.id = String(message.id);
    bubble.dataset.clientId = message.clientId;
    find(".message-info", bubble).textContent = message.time;
    const wasAtBottom = list.scrollHeight - list.scrollTop - list.clientHeight < 80;
    // Az elküldetlennek nincs azonosítója: az a végén marad.
    const next = [...list.querySelectorAll<HTMLElement>("[data-id]")]
        .find(other => Number(other.dataset.id) > message.id)
        ?? list.querySelector(".message:not([data-id])");
    list.insertBefore(bubble, next);
    if (wasAtBottom || message.isMine) {
        list.scrollTop = list.scrollHeight;
    }
    showSeen();
}

// 33.4: a „Látta” csak akkor áll ott, ha az utolsó üzenet az enyém.
function showSeen(): void {
    const last = list.lastElementChild as HTMLElement | null;
    seen.hidden = last === null || !last.classList.contains("mine")
        || last.dataset.id === undefined || Number(last.dataset.id) > partnerReadId;
}

function getLastId(): number {
    const ids = [...list.querySelectorAll<HTMLElement>("[data-id]")];
    return Number(ids[ids.length - 1]?.dataset.id ?? 0);
}

// ---- Fogadás ----

connection.on("MessageArrived", (id: number, message: MessageRow) => {
    if (id !== conversationId) {
        return;
    }
    if (!message.isMine) {
        typing.hidden = true;
    }
    show(message);
    void markRead();
});

connection.on("PartnerRead", (id: number, messageId: number) => {
    if (id === conversationId) {
        partnerReadId = Math.max(partnerReadId, messageId);
        showSeen();
    }
});

let typingTimer = 0;
connection.on("PartnerTyping", (id: number) => {
    if (id === conversationId) {
        typing.hidden = false;
        clearTimeout(typingTimer);
        typingTimer = setTimeout(() => { typing.hidden = true; }, 4000);
    }
});

// Ami a szakadás alatt érkezett. Egyszerre legfeljebb ötvenet ad a szerver.
async function catchUp(): Promise<void> {
    let missed: MessageRow[];
    let after = getLastId();
    do {
        missed = await getJson<MessageRow[]>(`${url}?after=${after}`);
        missed.forEach(show);
        // Nem a lista végéről folytatjuk: oda közben élő üzenet is érkezhetett.
        after = missed[missed.length - 1]?.id ?? after;
    } while (missed.length === 50);
    offline.hidden = true;
    await markRead();
}

// ---- Olvasottság ----

let sentReadId = getLastId();

// A háttérben lévő lapot senki nem olvassa.
async function markRead(): Promise<void> {
    const lastId = getLastId();
    if (document.visibilityState === "visible" && lastId > sentReadId) {
        sentReadId = lastId;
        await send("PUT", `${url}/read`, lastId);
    }
}

document.addEventListener("visibilitychange", () => void markRead());

// ---- Küldés ----

async function sendMessage(text: string, bubble: HTMLElement): Promise<void> {
    const info = find(".message-info", bubble);
    info.textContent = "küldés…";
    try {
        const response = await send("POST", url, { text, clientId: bubble.dataset.clientId });
        show(await response.json() as MessageRow);
    } catch (error) {
        if (bubble.dataset.id !== undefined) {
            // Csak a válasz veszett el: a SignalR közben visszahozta az üzenetet.
            return;
        }
        const retry = document.createElement("button");
        retry.type = "button";
        retry.className = "btn btn-link btn-sm p-0";
        retry.textContent = "Újra";
        // Ugyanaz a clientId megy újra: ha az első mégis megérkezett, nem lesz belőle kettő.
        retry.addEventListener("click", () => void sendMessage(text, bubble));
        const reason = error instanceof ApiError ? error.message : "Nem ment el.";
        info.replaceChildren(`${reason} `, retry);
    }
}

if (form !== null) {
    const input = find<HTMLTextAreaElement>("textarea", form);

    form.addEventListener("submit", event => {
        event.preventDefault();
        const text = input.value.trim();
        if (text === "") {
            return;
        }
        const bubble = createBubble(text, true);
        bubble.dataset.clientId = crypto.randomUUID();
        list.append(bubble);
        list.scrollTop = list.scrollHeight;
        showSeen();
        input.value = "";
        void sendMessage(text, bubble);
    });

    // Enter: küldés, Shift+Enter: új sor.
    input.addEventListener("keydown", event => {
        if (event.key === "Enter" && !event.shiftKey && !event.isComposing) {
            event.preventDefault();
            form.requestSubmit();
        }
    });

    // 33.5: legfeljebb három másodpercenként szólunk, hogy gépel.
    let typedAt = 0;
    input.addEventListener("input", () => {
        if (Date.now() - typedAt > 3000 && input.value !== "") {
            typedAt = Date.now();
            connection.send("Typing", conversationId).catch(() => { });
        }
    });
}

list.scrollTop = list.scrollHeight;
showSeen();
connection.onreconnecting(() => { offline.hidden = false; });
connection.onreconnected(catchUp);
await connected;
await catchUp();
