// 30.4: a grafikon; a számokat az oldalba írt JSON-ból olvassa ki.
import { find } from "./dom.js";

interface IncomeMonth {
    month: string;
    workshops: number;
    shop: number;
}

const months = JSON.parse(find("#income-data").textContent!) as IncomeMonth[];

const monthName = new Intl.DateTimeFormat("hu-HU", { year: "2-digit", month: "short", timeZone: "UTC" });
const money = new Intl.NumberFormat("hu-HU");
// A két oszloprész között kétképpontnyi fehér marad.
const bar = { borderColor: "white", borderWidth: 1, borderRadius: 4, maxBarThickness: 40 };

new Chart(find<HTMLCanvasElement>("#income-chart"), {
    type: "bar",
    data: {
        labels: months.map(m => monthName.format(new Date(m.month))),
        datasets: [
            { label: "Foglalkozások", data: months.map(m => m.workshops), backgroundColor: "#257de0", ...bar },
            { label: "Bolt", data: months.map(m => m.shop), backgroundColor: "#f47230", ...bar }
        ]
    },
    options: {
        maintainAspectRatio: false,
        interaction: { mode: "index", intersect: false },
        scales: {
            x: { stacked: true, grid: { display: false } },
            y: { stacked: true, beginAtZero: true, ticks: { callback: value => money.format(value) } }
        },
        plugins: {
            tooltip: { callbacks: { label: item => `${item.dataset.label}: ${money.format(item.parsed.y)} Ft` } }
        }
    }
});
