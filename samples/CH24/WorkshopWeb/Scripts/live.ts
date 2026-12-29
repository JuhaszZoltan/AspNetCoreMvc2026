// 22.2: a kapcsolat felépítése és újraépítése.
// Nem modul, de az import is lefuttatja: utána a signalR globális névként él.
import "/lib/signalr/dist/browser/signalr.min.js";

export function createConnection(url: string): signalR.HubConnection {
    return new signalR.HubConnectionBuilder()
        .withUrl(url)
        .withAutomaticReconnect({
            nextRetryDelayInMilliseconds: context => getDelay(context.previousRetryCount)
        })
        .build();
}

// Addig próbálja, amíg nem sikerül. Az onConnected minden csatlakozás után lefut,
// az elsőnél és a megszakadás utániaknál is.
export async function start(
    connection: signalR.HubConnection, onConnected: () => Promise<void>): Promise<void> {
    connection.onreconnected(onConnected);
    // Az automatikus újracsatlakozás csak az első siker után él.
    for (let attempt = 0; ; attempt++) {
        try {
            await connection.start();
            break;
        } catch {
            await new Promise(resolve => setTimeout(resolve, getDelay(attempt)));
        }
    }
    await onConnected();
}

// 1, 2, 4 … legfeljebb 30 másodperc, és egy kis véletlen: a szerver
// újraindítása után ne egyszerre jöjjön vissza minden nyitott oldal.
function getDelay(attempt: number): number {
    return Math.min(30, 2 ** attempt) * 1000 * (0.5 + Math.random() / 2);
}
