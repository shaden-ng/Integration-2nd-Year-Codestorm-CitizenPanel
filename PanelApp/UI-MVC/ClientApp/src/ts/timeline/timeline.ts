let stapIndex = 0;

document.addEventListener('DOMContentLoaded', () => {
    document.getElementById('addStepButton')?.addEventListener('click', voegStapToe);

    function reindexSteps() {
        const stepItems = document.querySelectorAll('.step-item');
        stepItems.forEach((item, index) => {
            item.querySelectorAll('[name]').forEach(input => {
                const field = input as HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement;
                if (field.name) {
                    field.name = field.name.replace(/Steps\[\d+\]/, `Steps[${index}]`);
                }
            });
        });
    }

    document.querySelectorAll('.delete-step-btn').forEach(btn => {
        btn.addEventListener('click', function () {
            const stapElement = (btn as HTMLElement).closest('.step-item');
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
            updateAanbevelingOpties();
        });
    });
    
    document.querySelectorAll('.deselect-all-btn').forEach(btn => {
        btn.addEventListener('click', function () {
            const parent = btn.closest('.step-item');
            const select = parent?.querySelector('select.form-select[multiple][name^="Steps"]') as HTMLSelectElement;
            if (select) {
                Array.from(select.options).forEach(option => option.selected = false);
                updateAanbevelingOpties();
            }
        });
    });

    updateAanbevelingOpties();
});

document.addEventListener('change', function (e) {
    if (e.target && (e.target as HTMLElement).matches('select.form-select[multiple][name^="Steps"]')) {
        updateAanbevelingOpties();
    }
});

function updateAanbevelingOpties() {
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

function voegStapToe() {
    const container = document.getElementById('steps');
    if (!container) return;
    const optiesTemplate = document.getElementById('recommendation-options-template');
    const aanbevelingsOpties = optiesTemplate ? optiesTemplate.innerHTML : '';

    const nieuwElement = document.createElement('div');
    nieuwElement.className = 'step-item card mb-3 p-3 bg-light bg-opacity-10';
    nieuwElement.innerHTML = `
        <div class="form-floating mb-3">
            <input type="text" name="Steps[${stapIndex}].Title" class="form-control" 
                   data-val="true" data-val-required="Titel is verplicht." 
                   placeholder="Titel van de stap"/>
            <label>Titel van de stap</label>
            <span class="text-danger field-validation-valid" 
                  data-valmsg-for="Steps[${stapIndex}].Title" 
                  data-valmsg-replace="true"></span>
        </div>
        <div class="form-floating mb-3">
            <textarea name="Steps[${stapIndex}].Description" class="form-control"
                      data-val="true" data-val-required="Beschrijving is verplicht."
                      placeholder="Beschrijving"></textarea>
            <label>Beschrijving</label>
            <span class="text-danger field-validation-valid" 
                  data-valmsg-for="Steps[${stapIndex}].Description" 
                  data-valmsg-replace="true"></span>
        </div>
        <div class="row g-2 mb-3">
            <div class="col">
                <div class="form-floating">
                    <input type="datetime-local" name="Steps[${stapIndex}].Period.StartDate" class="form-control" />
                    <label>Startdatum en tijd</label>
                </div>
            </div>
            <div class="col">
                <div class="form-floating">
                    <input type="datetime-local" name="Steps[${stapIndex}].Period.EndDate" class="form-control" />
                    <label>Einddatum en tijd</label>
                </div>
            </div>
        </div>
        <div class="mb-3">
            <label>Selecteer aanbevelingen</label>
            <button type="button" class="btn btn-secondary btn-sm deselect-all-btn mb-2 ms-2">Deselecteer alles</button>
            <select class="form-select" multiple name="Steps[${stapIndex}].Recommendations">
                ${aanbevelingsOpties}
            </select>
        </div>
        <div class="mb-3">
            <label>Upload bestanden</label>
            <input type="file" name="Steps[${stapIndex}].UploadedFiles" multiple class="form-control" />
        </div>
        <button type="button" class="btn btn-danger btn-sm delete-step-btn mt-2">Verwijder stap</button>
    `;
    container.appendChild(nieuwElement);

    // Voeg event listeners toe
    nieuwElement.querySelector('.deselect-all-btn')?.addEventListener('click', function () {
        const select = nieuwElement.querySelector('select.form-select[multiple][name^="Steps"]') as HTMLSelectElement;
        if (select) {
            Array.from(select.options).forEach(option => option.selected = false);
            updateAanbevelingOpties();
        }
    });

    nieuwElement.querySelector('.delete-step-btn')?.addEventListener('click', () => {
        nieuwElement.remove();
        updateAanbevelingOpties();
    });

    stapIndex++;
    updateAanbevelingOpties();
}

