let recommendationIndex: number = 1;

document.addEventListener('DOMContentLoaded', () => {
    document.getElementById('addRecommendationButton')?.addEventListener('click', addRecommendation);

    const initialSelect = document.querySelector<HTMLSelectElement>('select[name="Recommendations[0].SelectedVoteOptionType"]');
    if (initialSelect) {
        toggleVoteOptions(initialSelect, 0);
    }

    // Verwijderknoppen voor bestaande aanbevelingen
    document.querySelectorAll('.delete-recommendation-btn').forEach((btn) => {
        btn.addEventListener('click', handleDeleteClick);
    });
});

function addRecommendation(): void {
    const container = document.getElementById('recommendations');
    if (!container) return;

    const newItem = document.createElement('div');
    newItem.className = 'recommendation-item card mb-3 p-3 bg-light bg-opacity-10';
    newItem.innerHTML = `
        <div class="form-floating mb-3">
            <input type="text" name="Recommendations[${recommendationIndex}].Title" class="form-control"
                   placeholder="Vul je titel in" required />
            <label>Titel aanbeveling</label>
            <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${recommendationIndex}].Title" data-valmsg-replace="true"></span>
        </div>

        <div class="form-floating mb-3">
            <input type="text" name="Recommendations[${recommendationIndex}].Description" class="form-control"
                   placeholder="Beschrijving" required />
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
                <input type="date" name="Recommendations[${recommendationIndex}].Period.StartDate" class="form-control"/>
                <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${recommendationIndex}].Period.StartDate" data-valmsg-replace="true"></span>
            </div>
            <div class="col-md-6">
                <label class="form-label">Einddatum</label>
                <input type="date" name="Recommendations[${recommendationIndex}].Period.EndDate" class="form-control"/>
                <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${recommendationIndex}].Period.EndDate" data-valmsg-replace="true"></span>
            </div>
        </div>
        
    <div class="mb-4">
        <div class="form-check form-switch">
        <input id="isPublic" class="form-check-input" type="checkbox"/>
        <label for="isPublic" class="form-check-label">Publiek zichtbaar</label>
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
        if (majorityOptions) majorityOptions.style.display = 'block';
        if (opinionOptions) opinionOptions.style.display = 'none';
    } else if (selectElement.value === 'Opinion') {
        if (majorityOptions) majorityOptions.style.display = 'none';
        if (opinionOptions) opinionOptions.style.display = 'block';
    } else {
        if (majorityOptions) majorityOptions.style.display = 'none';
        if (opinionOptions) opinionOptions.style.display = 'none';
    }
}

async function handleDeleteClick(e: Event): Promise<void> {
    const button = e.currentTarget as HTMLElement;
    const item = button.closest('.recommendation-item');
    if (!item) return;

    const confirmed = confirm("Weet je zeker dat je deze aanbeveling wilt verwijderen?");
    if (!confirmed) return;

    try {
        // Verwijder het item direct (client-side)
        item.remove();

        // Als het een server-side item is, stuur dan een delete request
        const recommendationId = button.getAttribute('data-recommendation-id');
        if (recommendationId) {
            const response = await fetch(`/PanelPage/DeleteRecommendation/${recommendationId}`, {
                method: 'DELETE'
            });

            if (!response.ok) {
                alert("Verwijderen mislukt. Herlaad de pagina en probeer opnieuw.");
                // Je zou het item hier weer kunnen toevoegen als de delete mislukt
            }
        }
    } catch (error) {
        console.error("Verwijderfout:", error);
        alert("Er is iets fout gegaan tijdens het verwijderen.");
    }
}
