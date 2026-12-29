// 14.3–14.4: a karbantartó oldal szkriptje: lista, szerkesztő, hibák a mezők mellett.
import { ApiError, getJson, send } from "./api.js";
import { find, showMessage } from "./dom.js";

// ----- A szerver válaszai: WorkshopListItem, WorkshopPage, WorkshopDto -----

interface WorkshopListItem {
    id: number;
    title: string;
    categoryName: string;
    startsAt: string;
    price: number;
    freeSeats: number;
}

interface WorkshopPage {
    items: WorkshopListItem[];
    totalCount: number;
    pageNumber: number;
    pageCount: number;
}

interface WorkshopDto {
    id: number;
    title: string;
    description: string;
    categoryId: number;
    startsAt: string;
    durationHours: number;
    capacity: number;
    price: number;
    isForBeginners: boolean;
    version: string;
}

const apiUrl = "/api/workshops";
const search = find<HTMLInputElement>("#search");
const editor = find<HTMLDialogElement>("#editor");
const form = find<HTMLFormElement>("#editorForm");
const template = find<HTMLTemplateElement>("#rowTemplate");

let pageNumber = 1;
let editedId: number | null = null;

// ----- Lista -----

let request = new AbortController();

async function loadPage(wantedPage: number): Promise<void> {
    // Az előző, még úton lévő kérés válasza már nem érdekel.
    request.abort();
    request = new AbortController();
    const query = new URLSearchParams({
        search: search.value,
        pageNumber: String(wantedPage)
    });
    const page = await getJson<WorkshopPage>(`${apiUrl}?${query}`, request.signal);
    pageNumber = page.pageNumber;
    find("#rows").replaceChildren(...page.items.map(createRow));
    find("#pageInfo").textContent =
        `${page.pageNumber}. oldal, összesen ${page.pageCount} (${page.totalCount} találat)`;
    find<HTMLButtonElement>("#previous").disabled = page.pageNumber === 1;
    find<HTMLButtonElement>("#next").disabled = page.pageNumber === page.pageCount;
}

function createRow(item: WorkshopListItem): DocumentFragment {
    const row = template.content.cloneNode(true) as DocumentFragment;
    const setText = (field: string, text: string) => {
        find(`[data-field=${field}]`, row).textContent = text;
    };
    setText("title", item.title);
    setText("categoryName", item.categoryName);
    setText("startsAt", new Date(item.startsAt).toLocaleString("hu-HU",
        { dateStyle: "medium", timeStyle: "short" }));
    setText("price", item.price.toLocaleString("hu-HU", { useGrouping: true }));
    setText("freeSeats", item.freeSeats > 0 ? String(item.freeSeats) : "Betelt");
    find("[data-action=edit]", row).addEventListener("click",
        () => run(() => openEditor(item.id)));
    find("[data-action=delete]", row).addEventListener("click",
        () => run(() => remove(item)));
    return row;
}

async function remove(item: WorkshopListItem): Promise<void> {
    if (!confirm(`Biztosan törlöd: ${item.title}?`)) {
        return;
    }
    await send("DELETE", `${apiUrl}/${item.id}`);
    showMessage(`Törölve: ${item.title}.`);
    await loadPage(pageNumber);
}

// ----- Szerkesztő -----

function setValue(name: keyof WorkshopDto, value: string): void {
    // A mezők neve nagybetűs: a Razor a C#-tulajdonságból készítette.
    const field = name[0].toUpperCase() + name.slice(1);
    find<HTMLInputElement>(`[name=${field}]`, form).value = value;
}

async function openEditor(id: number | null): Promise<void> {
    form.reset();
    showErrors(null);
    if (id !== null) {
        const workshop = await getJson<WorkshopDto>(`${apiUrl}/${id}`);
        setValue("title", workshop.title);
        setValue("description", workshop.description);
        setValue("categoryId", String(workshop.categoryId));
        setValue("startsAt", workshop.startsAt);
        setValue("durationHours", String(workshop.durationHours));
        setValue("capacity", String(workshop.capacity));
        setValue("price", String(workshop.price));
        setValue("version", workshop.version);
        find<HTMLInputElement>("[name=IsForBeginners]", form).checked =
            workshop.isForBeginners;
    }
    editedId = id;
    find("#editorTitle").textContent = id === null ? "Új foglalkozás" : "Módosítás";
    editor.showModal();
}

// Az üres mező null legyen, ne 0 vagy üres szöveg: a szerver így veszi hiányzónak.
function readForm() {
    const data = new FormData(form);
    const text = (name: string) => String(data.get(name) ?? "").trim() || null;
    const number = (name: string) => text(name) === null ? null : Number(text(name));
    return {
        title: text("Title"),
        description: text("Description"),
        categoryId: number("CategoryId"),
        startsAt: text("StartsAt"),
        durationHours: number("DurationHours"),
        capacity: number("Capacity"),
        price: number("Price"),
        isForBeginners: data.get("IsForBeginners") === "true",
        version: text("Version")
    };
}

async function save(): Promise<void> {
    // Dupla kattintásra se menjen el kétszer.
    const button = find<HTMLButtonElement>("[type=submit]", form);
    button.disabled = true;
    try {
        if (editedId === null) {
            await send("POST", apiUrl, readForm());
        } else {
            await send("PUT", `${apiUrl}/${editedId}`, readForm());
        }
    } catch (error) {
        if (error instanceof ApiError) {
            showErrors(error);
            return;
        }
        throw error;
    } finally {
        button.disabled = false;
    }
    editor.close();
    showMessage("Elmentettük.");
    await loadPage(pageNumber);
}

// A hibák ugyanazokba a helyekbe kerülnek, mint a Razor-űrlapnál.
function showErrors(error: ApiError | null): void {
    const fields = { ...error?.fields };
    for (const place of form.querySelectorAll<HTMLElement>("[data-valmsg-for]")) {
        const field = place.dataset.valmsgFor ?? "";
        place.textContent = fields[field]?.join(" ") ?? "";
        delete fields[field];
    }
    find<HTMLElement>("#formError").textContent = getGeneralError(error, fields);
    find<HTMLElement>("#formError").hidden = find("#formError").textContent === "";
}

// Ami egyik mezőhöz sem tartozik, annak is látszania kell valahol.
function getGeneralError(error: ApiError | null, rest: Record<string, string[]>): string {
    if (error === null) {
        return "";
    }
    if (rest[""] !== undefined) {
        return rest[""].join(" ");
    }
    if (Object.keys(rest).length > 0) {
        return "Az egyik értéket nem lehet értelmezni. Nézd át a számokat és a dátumot.";
    }
    return Object.keys(error.fields).length === 0 ? error.message : "";
}

// ----- Események -----

// Minden művelet ezen át indul, így egyetlen hiba sem marad néma.
async function run(action: () => Promise<void>): Promise<void> {
    try {
        await action();
    } catch (error) {
        if (error instanceof ApiError) {
            showMessage(error.message, "danger");
        } else if (!(error instanceof DOMException && error.name === "AbortError")) {
            // Ez már a mi hibánk: a részletek a konzolon.
            console.error(error);
            showMessage("Váratlan hiba történt.", "danger");
        }
    }
}

let timer: number | undefined;

search.addEventListener("input", () => {
    clearTimeout(timer);
    timer = setTimeout(() => run(() => loadPage(1)), 300);
});
find("#previous").addEventListener("click", () => run(() => loadPage(pageNumber - 1)));
find("#next").addEventListener("click", () => run(() => loadPage(pageNumber + 1)));
find("#new").addEventListener("click", () => run(() => openEditor(null)));
find("#cancel").addEventListener("click", () => editor.close());
form.addEventListener("submit", event => {
    event.preventDefault();
    run(save);
});

run(() => loadPage(1));
