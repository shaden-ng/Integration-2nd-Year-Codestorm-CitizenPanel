import { ProcessPhaseTypeSelectListItem } from "../types/ambitionLevelTypes";

export function generatePhaseTypeOptions(types: ProcessPhaseTypeSelectListItem[]): string {
    if (!types || types.length === 0) {
        console.warn("Geen procesfase typen beschikbaar.");
        return '<option value="">Geen typen geladen</option>';
    }
    return types
        .map((type) => `<option value="${type.Value}">${type.Text}</option>`)
        .join("");
}

export function reindexPhaseDetails(container: HTMLElement): number {
    const items = container.querySelectorAll<HTMLElement>('.phase-detail-item');
    items.forEach((item, newIndex) => {
        const formElements = item.querySelectorAll<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>(
            'input, select, textarea'
        );
        formElements.forEach((element) => {
            const oldName = element.getAttribute('name');
            const oldId = element.getAttribute('id');

            if (oldName) {
                const newElementName = oldName.replace(/PhaseDetails\[\d+\]/, `PhaseDetails[${newIndex}]`);
                element.setAttribute('name', newElementName);
                const validationSpan = item.querySelector<HTMLElement>(
                    `span[data-valmsg-for="${oldName}"]`
                );
                if (validationSpan) {
                    validationSpan.setAttribute('data-valmsg-for', newElementName);
                }
            }

            if (oldId) {
                const newElementId = oldId.replace(/PhaseDetails_\d+__/, `PhaseDetails_${newIndex}__`);
                element.setAttribute('id', newElementId);
                const label = item.querySelector<HTMLLabelElement>(`label[for="${oldId}"]`);
                if (label) {
                    label.setAttribute('for', newElementId);
                }
            }
        });

        const titleElement = item.querySelector<HTMLElement>('.card-title');
        if (titleElement) {
            titleElement.textContent = `Fase ${newIndex + 1}`;
        }
    });
    return items.length;
}

declare var $: any;
export function reparseFormValidation(container: HTMLElement): void {
    const form = container.closest('form');
    if (form && typeof $ !== 'undefined' && $.validator && $.validator.unobtrusive) {
        $.validator.unobtrusive.parse(form);
    }
}