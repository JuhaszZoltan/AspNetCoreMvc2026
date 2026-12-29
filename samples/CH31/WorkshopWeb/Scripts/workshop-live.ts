// 22.2: az adatlapon élőben változik a szabad helyek száma.
import { find } from "./dom.js";
import { createConnection, start } from "./live.js";

const freeSeats = find<HTMLElement>("#freeSeats");
const status = find<HTMLElement>("#liveStatus");
const workshopId = Number(freeSeats.dataset.workshopId);

const connection = createConnection("/hubs/seats");
let changes = 0;
connection.on("SeatsChanged", (seats: number) => {
    changes++;
    show(seats);
});
connection.onreconnecting(() => { status.hidden = false; });

await start(connection, async () => {
    const before = changes;
    const seats = await connection.invoke<number | null>("Watch", workshopId);
    // Ha a válaszra várva változás is érkezett, akkor az a frissebb.
    if (seats !== null && changes === before) {
        show(seats);
    }
    status.hidden = true;
});

function show(seats: number): void {
    freeSeats.textContent = String(seats);

    // Az űrlap csak akkor van az oldalon, ha a látogató jelentkezhet.
    const form = document.querySelector<HTMLFormElement>("#bookingForm");
    if (form !== null) {
        find<HTMLInputElement>("[name=seats]", form).max = String(Math.min(4, seats));
        find<HTMLButtonElement>("[type=submit]", form).disabled = seats === 0;
    }
    const freed = document.querySelector<HTMLElement>("#seatsFreed");
    if (freed !== null) {
        freed.hidden = seats === 0;
    }
}
