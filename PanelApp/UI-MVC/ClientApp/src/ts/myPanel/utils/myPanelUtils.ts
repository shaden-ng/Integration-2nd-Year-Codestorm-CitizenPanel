export const createPlaceholder = (text: string): HTMLElement => {
    const placeholder = document.createElement("em");
    placeholder.className = "form-text text-muted d-block text-center";
    placeholder.textContent = text;
    return placeholder;
};