// 30.2: a „mindet kijelöl” négyzet.
import { find } from "./dom.js";

// Minden olyan űrlaphoz jó, amelyben van egy data-select-all négyzet.
for (const all of document.querySelectorAll<HTMLInputElement>("[data-select-all]")) {
    const form = all.form!;
    const boxes = [...form.querySelectorAll<HTMLInputElement>("[name=selected]:enabled")];

    const refresh = () => {
        const count = boxes.filter(box => box.checked).length;
        all.checked = count > 0 && count === boxes.length;
        // Se nem üres, se nem pipa: néhány ki van jelölve. HTML-ből nem adható meg.
        all.indeterminate = count > 0 && count < boxes.length;
        find("[data-selected-count]", form).textContent = String(count);
        find<HTMLButtonElement>("[type=submit]", form).disabled = count === 0;
    };

    all.addEventListener("change", () => {
        for (const box of boxes) {
            box.checked = all.checked;
        }
        refresh();
    });
    form.addEventListener("change", refresh);
    // Visszalépéskor a böngésző visszaállítja a pipákat, azok is számítanak.
    window.addEventListener("pageshow", refresh);
}
