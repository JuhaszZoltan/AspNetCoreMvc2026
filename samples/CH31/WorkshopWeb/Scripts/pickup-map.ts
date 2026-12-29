// 27.4: átvevőpont választása a térképen; a választógombok térkép nélkül is működnek.
import { find } from "./dom.js";

const box = find<HTMLElement>("#pickup-map");
const radios = document.querySelectorAll<HTMLInputElement>("#pickup-points input[data-lat]");

const map = L.map(box);
L.tileLayer(box.dataset.tiles!, {
    maxZoom: 19,
    attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
}).addTo(map);

const points: L.Point[] = [];
for (const radio of radios) {
    const point: L.Point = [Number(radio.dataset.lat), Number(radio.dataset.lng)];
    const name = radio.dataset.name!;
    // A buborék HTML-t vár, ezért elemet kap: a név így biztosan csak szöveg.
    const label = document.createElement("strong");
    label.textContent = name;
    const marker = L.marker(point, { title: name, alt: name }).bindPopup(label).addTo(map);
    marker.on("click", () => { radio.checked = true; });
    radio.addEventListener("change", () => marker.openPopup());
    points.push(point);
}
map.fitBounds(points, { padding: [30, 30], maxZoom: 13 });
