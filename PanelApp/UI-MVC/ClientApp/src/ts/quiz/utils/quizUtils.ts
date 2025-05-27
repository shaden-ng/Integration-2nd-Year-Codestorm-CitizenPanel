export function getRequiredElement<T extends HTMLElement>(element: T | null): T {
    if (!element) {
        throw new Error('Required element not found');
    }
    return element;
}