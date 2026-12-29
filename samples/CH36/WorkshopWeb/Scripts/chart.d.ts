// 30.4: típusleírás a kész Chart.js-hez.
// Csak az, amit a Chart.js-ből használunk.
interface ChartItem {
    dataset: { label: string };
    parsed: { y: number };
}

interface ChartDataset {
    label: string;
    data: number[];
    backgroundColor: string;
    borderColor?: string;
    borderWidth?: number;
    borderRadius?: number;
    maxBarThickness?: number;
}

interface ChartConfig {
    type: "bar" | "line";
    data: { labels: string[]; datasets: ChartDataset[] };
    options: {
        maintainAspectRatio?: boolean;
        interaction?: { mode: "index"; intersect: boolean };
        scales?: Record<"x" | "y", {
            stacked?: boolean;
            beginAtZero?: boolean;
            grid?: { display: boolean };
            ticks?: { callback: (value: number) => string };
        }>;
        plugins?: { tooltip?: { callbacks: { label: (item: ChartItem) => string } } };
    };
}

declare class Chart {
    constructor(canvas: HTMLCanvasElement, config: ChartConfig);
}
