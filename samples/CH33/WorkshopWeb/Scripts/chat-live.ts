// 33.3–33.4: a belépett felhasználó minden oldalán fut. Egyetlen kapcsolat van,
// a beszélgetés oldala is ezt használja.
import { getJson } from "./api.js";
import { find } from "./dom.js";
import { createConnection, start } from "./live.js";

export const connection = createConnection("/hubs/chat");

const badge = find("#unreadCount") as HTMLElement;
let timer = 0;

connection.on("MessageArrived", refreshSoon);
connection.on("UnreadChanged", refreshSoon);

// Akkor teljesül, amikor először sikerült csatlakozni.
export const connected = start(connection, refresh);

// Ha épp a beszélgetés van nyitva, az üzenet azonnal olvasott lesz.
// Ezért várunk egy kicsit: a szám ne villanjon fel feleslegesen.
function refreshSoon(): void {
    clearTimeout(timer);
    timer = setTimeout(refresh, 300);
}

async function refresh(): Promise<void> {
    try {
        const count = await getJson<number>("/api/messages/unread");
        badge.textContent = String(count);
        badge.hidden = count === 0;
    } catch {
        // Csak egy szám a menüben. A következő üzenetnél újra megpróbáljuk.
    }
}
