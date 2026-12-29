const results = document.querySelector("#results");
const form = document.querySelector("#filterForm");

// ----- Üzenet az oldal tetején -----

function showMessage(text, type = "success") {
    const box = document.createElement("div");
    box.className = `alert alert-${type}`;
    box.textContent = text;
    document.querySelector("#messages").replaceChildren(box);
}

// ----- Törlés a táblázatból -----

// 7.1: egyetlen figyelő az oldalon, így a később betöltött sorok gombja is működik.
document.addEventListener("click", async (event) => {
    const button = event.target.closest("[data-delete-url]");
    if (!button || !confirm(`Biztosan törlöd: ${button.dataset.title}?`)) {
        return;
    }
    const token = document.querySelector("[name=__RequestVerificationToken]").value;
    const response = await fetch(button.dataset.deleteUrl, {
        method: "DELETE",
        headers: {
            // 7.1: a fetch is csak a tokennel együtt mehet át.
            RequestVerificationToken: token,
            "X-Requested-With": "XMLHttpRequest"
        }
    });
    // A fetch a 409-et sem tekinti hibának, a státuszt nekünk kell megnézni.
    if (response.status === 409) {
        showMessage(await response.text(), "danger");
        return;
    }
    if (!response.ok) {
        showMessage(`A törlés nem sikerült (${response.status}).`, "danger");
        return;
    }
    showMessage(`Törölve: ${button.dataset.title}.`);
    if (results) {
        await loadResults(location.search);
    } else {
        button.closest("tr").remove();
    }
});

// ----- Keresés gépelés közben -----

async function loadResults(query) {
    const response = await fetch(`/workshops/results${query}`);
    if (response.ok) {
        results.innerHTML = await response.text();
    }
}

async function loadSuggestions(term) {
    const response = await fetch(`/workshops/suggest?term=${encodeURIComponent(term)}`);
    if (!response.ok) {
        return;
    }
    const titles = await response.json();
    const options = titles.map((title) => new Option(title, title));
    document.querySelector("#suggestions").replaceChildren(...options);
}

let timer;

form?.addEventListener("input", () => {
    clearTimeout(timer);
    // 7.2: 300 ezredmásodperc csend után keres, nem minden leütésnél.
    timer = setTimeout(async () => {
        const query = `?${new URLSearchParams(new FormData(form))}`;
        // 7.2: a cím követi a keresést, de a Vissza gomb nem betűnként lépked.
        history.replaceState(null, "", query);
        await loadResults(query);
        await loadSuggestions(form.elements.search.value);
    }, 300);
});
