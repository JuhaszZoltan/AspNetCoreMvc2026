// 22.4: a friss jelentkezések sávja a munkatársak oldalán.
import { find } from "./dom.js";
import { createConnection, start } from "./live.js";

// A szerver BookingNotice rekordja.
interface BookingNotice {
    workshopId: number;
    workshopTitle: string;
    fullName: string;
    seats: number;
}

const template = find<HTMLTemplateElement>("#noticeTemplate");

const connection = createConnection("/hubs/staff");
connection.on("BookingArrived", (notice: BookingNotice) => {
    const copy = template.content.cloneNode(true) as DocumentFragment;
    // textContent: a nevet a látogató írta be, bármi lehet benne.
    find("[data-field=fullName]", copy).textContent = notice.fullName;
    find("[data-field=seats]", copy).textContent = String(notice.seats);
    const link = find<HTMLAnchorElement>("[data-field=workshopTitle]", copy);
    link.textContent = notice.workshopTitle;
    link.href = `/workshops/details/${notice.workshopId}`;
    find("#notices").append(copy);
});

// Az elmaradt értesítéseket nem pótoljuk: a jelentkezések listája a valódi forrás.
await start(connection, async () => { });
