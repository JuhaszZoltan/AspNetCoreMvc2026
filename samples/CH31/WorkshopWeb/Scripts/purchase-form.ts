// 29.1–29.2: sorok hozzáadása és törlése, a beszállítótól függő anyaglista.
import { getJson } from "./api.js";
import { find, showMessage } from "./dom.js";

interface MaterialItem {
    id: number;
    name: string;
    unit: string;
    price: number;
}

const supplier = find<HTMLSelectElement>("#SupplierId");
const rows = find<HTMLElement>("#rows");
const template = find<HTMLTemplateElement>("#row-template");

// ----- Sorok -----

function addRow(): void {
    rows.append(template.content.cloneNode(true));
    renumber();
    find<HTMLSelectElement>("tr:last-child select", rows).focus();
}

// A modellkötés 0-tól induló, hézag nélküli sorszámokat vár.
function renumber(): void {
    [...rows.children].forEach((row, index) => {
        // Items[3].Quantity vagy Quantity: az utolsó pont utáni rész kell.
        const rename = (name: string) => `Items[${index}].${name.split(".").pop()}`;
        const fields = row.querySelectorAll<HTMLInputElement | HTMLSelectElement>("[name]");
        for (const field of fields) {
            if (field.name === "__Invariant") {
                // Az ASP.NET rejtett mezője: az értéke egy számmező neve.
                field.value = rename(field.value);
            } else {
                field.name = rename(field.name);
                field.id = field.name.replace(/\W/g, "_");
            }
        }
    });
    showTotals();
}

function showTotals(): void {
    let total = 0;
    for (const row of rows.children) {
        const price = find<HTMLSelectElement>("select", row).selectedOptions[0]?.dataset.price;
        const quantity = find<HTMLInputElement>("[type=number]", row).valueAsNumber;
        const sum = Number(price ?? 0) * (quantity || 0);
        find("[data-field=total]", row).textContent = format(sum);
        total += sum;
    }
    find("#total").textContent = format(total);
}

function format(amount: number): string {
    return `${amount.toLocaleString("hu-HU", { useGrouping: true })} Ft`;
}

// ----- Beszállító és anyag -----

let request = new AbortController();
let chosenSupplier = supplier.value;

async function changeSupplier(): Promise<void> {
    const hasMaterial = [...rows.querySelectorAll("select")].some(s => s.value !== "");
    if (hasMaterial && !confirm("Más beszállítónál más az árlista, a tételek törlődnek. Folytatod?")) {
        supplier.value = chosenSupplier;
        return;
    }
    chosenSupplier = supplier.value;
    setMaterials([]);

    // Ha gyorsan vált kétszer, az első válasza ne írja felül a másodikat.
    request.abort();
    request = new AbortController();
    if (chosenSupplier !== "") {
        const url = `${supplier.dataset.materialsUrl}?supplierId=${chosenSupplier}`;
        setMaterials(await getJson<MaterialItem[]>(url, request.signal));
    }
}

// Üres sorral indul újra, a sablonban már az új listával.
function setMaterials(materials: MaterialItem[]): void {
    const select = find<HTMLSelectElement>("select", template.content);
    select.replaceChildren(select.options[0], ...materials.map(material => {
        const option = new Option(`${material.name} (${material.unit})`, String(material.id));
        option.dataset.price = String(material.price);
        return option;
    }));
    rows.replaceChildren();
    addRow();
}

// ----- Események -----

find("#add-row").addEventListener("click", addRow);
rows.addEventListener("click", event => {
    const button = (event.target as Element).closest("[data-action=remove]");
    if (button !== null) {
        button.closest("tr")?.remove();
        renumber();
    }
});
rows.addEventListener("input", showTotals);
supplier.addEventListener("change", () => {
    changeSupplier().catch((error: unknown) => {
        if (!(error instanceof DOMException && error.name === "AbortError")) {
            showMessage("Az anyagok listája nem töltődött be. Válaszd ki újra a beszállítót.", "danger");
        }
    });
});

renumber();
