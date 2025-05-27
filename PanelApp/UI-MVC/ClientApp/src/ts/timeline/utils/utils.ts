export function handleDeleteStep(button: HTMLElement): void {
    const stapElement = button.closest('.step-item');
    const idInput = stapElement?.querySelector('input[name$=".Id"]') as HTMLInputElement;

    if (idInput && idInput.value) {
        let deletedInput = document.getElementById('DeletedStepIds') as HTMLInputElement;
        if (!deletedInput) {
            deletedInput = document.createElement('input');
            deletedInput.type = 'hidden';
            deletedInput.name = 'DeletedStepIds';
            deletedInput.id = 'DeletedStepIds';
            deletedInput.value = '';
            stapElement?.closest('form')?.appendChild(deletedInput);
        }
        deletedInput.value += (deletedInput.value ? ',' : '') + idInput.value;
    }

    stapElement?.remove();
    reindexSteps();
}

function reindexSteps(): void {
    const stepItems = document.querySelectorAll('.step-item');
    stepItems.forEach((item, index) => {
        item.querySelectorAll('[name]').forEach(input => {
            const field = input as HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement;
            if (field.name) {
                field.name = field.name.replace(/Steps\[\d+\]/g, `Steps[${index}]`);
            }
        });
    });
}

export function updateAanbevelingOpties(): void {
    const selects = Array.from(document.querySelectorAll('select.form-select[multiple][name^="Steps"]')) as HTMLSelectElement[];
    const optiesTemplate = document.getElementById('recommendation-options-template');

    if (!optiesTemplate) return;

    const geselecteerdeIds = new Set<number>();
    selects.forEach(select => {
        Array.from(select.selectedOptions).forEach(option => geselecteerdeIds.add(Number(option.value)));
    });

    selects.forEach(huidigeSelect => {
        const huidigGeselecteerd = Array.from(huidigeSelect.selectedOptions).map(opt => opt.value);

        const tempDiv = document.createElement('div');
        tempDiv.innerHTML = optiesTemplate.innerHTML;
        let templateOpties = Array.from(tempDiv.children) as HTMLOptionElement[];

        huidigGeselecteerd.forEach(value => {
            if (!templateOpties.some(opt => opt.value === value)) {
                let text = value;
                for (const sel of selects) {
                    const gevonden = Array.from(sel.options).find(o => o.value === value);
                    if (gevonden) {
                        text = gevonden.text;
                        break;
                    }
                }
                const opt = document.createElement('option');
                opt.value = value;
                opt.text = text;
                templateOpties.push(opt);
            }
        });

        const nieuweOpties = templateOpties.filter(optionEl => {
            return !geselecteerdeIds.has(Number(optionEl.value)) || huidigGeselecteerd.includes(optionEl.value);
        });

        huidigeSelect.innerHTML = '';
        nieuweOpties.forEach(optionEl => {
            huidigeSelect.appendChild(optionEl.cloneNode(true));
        });

        Array.from(huidigeSelect.options).forEach(option => {
            if (huidigGeselecteerd.includes(option.value)) {
                option.selected = true;
            }
        });
    });
}