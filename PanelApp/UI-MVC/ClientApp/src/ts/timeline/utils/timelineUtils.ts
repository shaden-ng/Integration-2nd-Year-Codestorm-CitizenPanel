export function handleDeleteStep(button: HTMLElement): void {
    const stapElement = button.closest('.step-item');
    const alleStappen = document.querySelectorAll('.step-item');

    if (alleStappen.length <= 1) {
        alert("Je kunt niet alle stappen verwijderen. Er moet minstens één stap overblijven.");
        return;
    }
    
    if (stapElement) {
        const idInput = stapElement.querySelector('input[name$=".Id"]') as HTMLInputElement;
        const deletedIdsInput = document.getElementById("DeletedStepIds") as HTMLInputElement;

        if (idInput && idInput.value) {
            const deletedIds = deletedIdsInput.value.split(',').filter(Boolean);
            deletedIds.push(idInput.value);
            deletedIdsInput.value = deletedIds.join(',');
        }

        stapElement.remove();
        reindexSteps(); 
        updateAanbevelingOpties(); 
    }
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