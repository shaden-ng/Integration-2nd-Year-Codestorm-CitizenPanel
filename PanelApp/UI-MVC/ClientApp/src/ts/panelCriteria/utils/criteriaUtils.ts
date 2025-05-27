export function appendHTML(container: HTMLElement, html: string): void {
    container.insertAdjacentHTML("beforeend", html);
}

export function getElementOrThrow(id: string): HTMLElement {
    const el = document.getElementById(id);
    if (!el) throw new Error(`Element with id "${id}" not found`);
    return el;
}