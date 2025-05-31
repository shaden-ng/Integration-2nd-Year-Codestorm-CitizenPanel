import { updateAanbevelingOpties, handleDeleteStep } from '../utils/timelineUtils';

let stapIndex = 0;

document.addEventListener('DOMContentLoaded', () => {
    const addStepButton = document.getElementById('addStepButton');
    if (addStepButton) {
        addStepButton.addEventListener('click', voegStapToe);
    }

    document.querySelectorAll('.delete-step-btn').forEach(btn => {
        btn.addEventListener('click', () => {
            handleDeleteStep(btn as HTMLElement);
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

    document.addEventListener('change', function (e) {
        const target = e.target as HTMLElement;
        if (target.matches('select.form-select[multiple][name^="Steps"]')) {
            updateAanbevelingOpties();
        }
    });

    updateAanbevelingOpties();
});

function voegStapToe(): void {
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
    
    const deleteBtn = nieuwElement.querySelector('.delete-step-btn') as HTMLElement;
    deleteBtn.addEventListener('click', () => {
        handleDeleteStep(deleteBtn);
        updateAanbevelingOpties();
    });

    const deselectBtn = nieuwElement.querySelector('.deselect-all-btn') as HTMLElement;
    deselectBtn.addEventListener('click', () => {
        const select = nieuwElement.querySelector('select.form-select[multiple][name^="Steps"]') as HTMLSelectElement;
        if (select) {
            Array.from(select.options).forEach(option => option.selected = false);
            updateAanbevelingOpties();
        }
    });

    stapIndex++;
    updateAanbevelingOpties();
}