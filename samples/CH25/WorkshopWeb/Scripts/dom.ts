// 14.2: az első modul.
// Megkeres egy elemet. Ha nincs ott, azonnal szól, nem később egy null miatt.
export function find<T extends Element>(
    selector: string, root: ParentNode = document): T {
    const element = root.querySelector<T>(selector);
    if (element === null) {
        throw new Error(`Nincs ilyen elem az oldalon: ${selector}`);
    }
    return element;
}

export function showMessage(text: string, type: "success" | "danger" = "success"): void {
    const box = document.createElement("div");
    box.className = `alert alert-${type}`;
    box.textContent = text;
    find("#messages").replaceChildren(box);
}
