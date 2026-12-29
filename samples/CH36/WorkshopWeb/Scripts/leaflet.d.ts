// 27.4: típusleírás a kész Leaflethez.
// Csak az, amit a Leafletből használunk.
declare namespace L {
    type Point = [latitude: number, longitude: number];

    interface Layer {
        addTo(map: Map): this;
    }

    interface Marker extends Layer {
        bindPopup(content: HTMLElement): this;
        openPopup(): this;
        on(event: "click", handler: () => void): this;
    }

    interface Map {
        fitBounds(points: Point[], options?: { padding?: [number, number]; maxZoom?: number }): this;
    }

    function map(element: HTMLElement): Map;
    function marker(point: Point, options?: { title?: string; alt?: string }): Marker;
    function tileLayer(url: string, options: { maxZoom: number; attribution: string }): Layer;
}
