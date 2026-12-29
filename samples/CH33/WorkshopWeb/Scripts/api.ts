// 14.3: minden API-hívás ezen át megy, így a hibakezelés egyetlen helyen van.
import { find } from "./dom.js";

// Az ASP.NET Core hibaválasza (RFC 9457).
interface ProblemDetails {
    detail?: string;
    errors?: Record<string, string[]>;
}

const statusMessages: Record<number, string> = {
    400: "A szerver nem fogadta el az adatokat.",
    401: "Lejárt a belépésed. Lépj be újra egy másik lapon, és próbáld meg még egyszer.",
    403: "Ehhez nincs jogosultságod.",
    404: "Ez már nem létezik, lehet, hogy közben törölték.",
    429: "Túl sok kérés jött egyszerre. Várj egy kicsit, és próbáld újra."
};

export class ApiError extends Error {
    readonly status: number;
    readonly fields: Record<string, string[]>;

    constructor(status: number, problem: ProblemDetails) {
        super(problem.detail ?? statusMessages[status] ?? `A szerver válasza: ${status}.`);
        this.status = status;
        this.fields = problem.errors ?? {};
    }
}

export async function getJson<T>(url: string, signal?: AbortSignal): Promise<T> {
    const response = await request(url, { signal });
    return await response.json() as T;
}

export async function send(
    method: "POST" | "PUT" | "DELETE", url: string, body?: unknown): Promise<Response> {
    const token = find<HTMLInputElement>("[name=__RequestVerificationToken]").value;
    return await request(url, {
        method,
        headers: {
            "Content-Type": "application/json",
            RequestVerificationToken: token
        },
        body: body === undefined ? undefined : JSON.stringify(body)
    });
}

// A fetch csak akkor dob kivételt, ha válasz sem jött. A 400-as és az 500-as
// válasz neki siker, ezért azokat itt alakítjuk hibává.
async function request(url: string, options: RequestInit): Promise<Response> {
    let response: Response;
    try {
        response = await fetch(url, options);
    } catch (error) {
        if (error instanceof DOMException && error.name === "AbortError") {
            throw error;
        }
        throw new ApiError(0, { detail: "A szerver nem érhető el. Próbáld meg később." });
    }
    if (response.ok) {
        return response;
    }
    const type = response.headers.get("Content-Type") ?? "";
    // Hiba esetén nem biztos, hogy JSON jön: lehet üres vagy HTML is.
    const problem = type.includes("json") ? await response.json() as ProblemDetails : {};
    throw new ApiError(response.status, problem);
}
