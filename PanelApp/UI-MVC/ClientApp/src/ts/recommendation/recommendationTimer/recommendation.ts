import { deleteRecommendation } from "../restclient/recommendationRestclient";

let recommendationIndex: number = 1;

document.addEventListener('DOMContentLoaded', () => {
    document.getElementById('addRecommendationButton')?.addEventListener('click', addRecommendation);
    document.querySelectorAll('.delete-recommendation-btn').forEach(btn => {
        btn.addEventListener('click', handleDeleteClick);
    });

    document.querySelectorAll<HTMLSelectElement>('select[name*="SelectedVoteOptionType"]').forEach((select, index) => {
        toggleVoteOptions(select, index);
    });
});

function addRecommendation(): void {
    const container = document.getElementById('recommendations');
    if (!container) return;

    const newItem = document.createElement('div');
    newItem.className = 'recommendation-item card mb-3 p-3 bg-light bg-opacity-10';

    newItem.innerHTML = `
        <div class="form-floating mb-3">
            <input type="text" name="Recommendations[${recommendationIndex}].Title" class="form-control" placeholder="Vul je titel in" required />
            <label>Titel aanbeveling</label>
            <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${recommendationIndex}].Title" data-valmsg-replace="true"></span>
        </div>
        <div class="form-floating mb-3">
            <input type="text" name="Recommendations[${recommendationIndex}].Description" class="form-control" placeholder="Beschrijving" required />
            <label>Beschrijving</label>
            <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${recommendationIndex}].Description" data-valmsg-replace="true"></span>
        </div>
        <div class="form-floating mb-3">
            <select name="Recommendations[${recommendationIndex}].SelectedVoteOptionType" class="form-control">
                <option value="Majority">Meerderheid (Voor/Tegen)</option>
                <option value="Opinion">Mening (Eens/Oneens/Neutraal)</option>
            </select>
            <label class="form-label">Type stemoptie</label>
        </div>
        <div class="form-floating mb-3">
            <div class="col-md-6">
                <label class="form-label">Startdatum</label>
                <input type="datetime-local" name="Recommendations[${recommendationIndex}].Period.StartDate" class="form-control" />
                <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${recommendationIndex}].Period.StartDate" data-valmsg-replace="true"></span>
            </div>
            <div class="col-md-6">
                <label class="form-label">Einddatum</label>
                <input type="datetime-local" name="Recommendations[${recommendationIndex}].Period.EndDate" class="form-control" />
                <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${recommendationIndex}].Period.EndDate" data-valmsg-replace="true"></span>
            </div>
        </div>
        <div class="mb-4">
            <div class="form-check form-switch">
                <input type="checkbox" name="Recommendations[${recommendationIndex}].IsPublic" class="form-check-input" value="true" />
                <label class="form-check-label">Publiek zichtbaar</label>
                <input type="hidden" name="Recommendations[${recommendationIndex}].IsPublic" value="false" />
            </div>
            <small class="text-muted">Publieke posts zijn zichtbaar voor alle panelleden</small>
        </div>
        <button type="button" class="btn btn-danger delete-recommendation-btn mt-2 d-flex justify-content-center align-items-center custom-btn-width">
            <i class="bi bi-trash me-1"></i> Verwijderen
        </button>
    `;

    container.appendChild(newItem);

    const deleteButton = newItem.querySelector('.delete-recommendation-btn') as HTMLElement;
    deleteButton?.addEventListener('click', handleDeleteClick);

    recommendationIndex++;
}


function toggleVoteOptions(selectElement: HTMLSelectElement, index: number): void {
    const majorityOptions = document.getElementById(`majorityVoteOptions_${index}`);
    const opinionOptions = document.getElementById(`opinionVoteOptions_${index}`);

    if (selectElement.value === 'Majority') {
        majorityOptions!.style.display = 'block';
        opinionOptions!.style.display = 'none';
    } else if (selectElement.value === 'Opinion') {
        majorityOptions!.style.display = 'none';
        opinionOptions!.style.display = 'block';
    } else {
        majorityOptions!.style.display = 'none';
        opinionOptions!.style.display = 'none';
    }
}

async function handleDeleteClick(e: Event): Promise<void> {
    const button = e.currentTarget as HTMLElement;
    const item = button.closest('.recommendation-item');
    if (!item) return;

    if (!confirm("Weet je zeker dat je deze aanbeveling wilt verwijderen?")) return;

    item.remove();

    const recommendationId = button.getAttribute('data-recommendation-id');
    if (recommendationId) {
        try {
            await deleteRecommendation(parseInt(recommendationId, 10));
        } catch (err) {
            alert("Er is iets fout gegaan tijdens het verwijderen.");
        }
    }
}