// 22.2: típusleírás a kész SignalR-klienshez.
// Csak az, amit a SignalR kliensből használunk.
declare module "*/signalr.min.js";

declare namespace signalR {
    interface RetryContext {
        readonly previousRetryCount: number;
    }

    interface IRetryPolicy {
        nextRetryDelayInMilliseconds(context: RetryContext): number | null;
    }

    class HubConnection {
        start(): Promise<void>;
        invoke<T>(method: string, ...args: unknown[]): Promise<T>;
        send(method: string, ...args: unknown[]): Promise<void>;
        on(method: string, handler: (...args: any[]) => void): void;
        onreconnecting(callback: () => void): void;
        onreconnected(callback: () => void): void;
    }

    class HubConnectionBuilder {
        withUrl(url: string): this;
        withAutomaticReconnect(policy: IRetryPolicy): this;
        build(): HubConnection;
    }
}
