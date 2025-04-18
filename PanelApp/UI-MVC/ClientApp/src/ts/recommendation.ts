let recommendationIndex: number = 1;

document.addEventListener('DOMContentLoaded', () => {
    document.getElementById('addRecommendationButton')?.addEventListener('click', addRecommendation);
    
    const initialSelect = document.querySelector<HTMLSelectElement>('select[name="Recommendations[0].SelectedVoteOptionType"]');
    if (initialSelect) {
        toggleVoteOptions(initialSelect, 0);
    }
});

export function addRecommendation(): void {
    const container = document.getElementById('recommendations');
    if (!container) return;

    const newItem = document.createElement('div');
    newItem.className = 'recommendation-item mt-2';
    newItem.innerHTML = `
        <div class="form-group mt-3">
            <label>Titel aanbeveling</label>
            <input type="text" name="Recommendations[${recommendationIndex}].Title" class="form-control" placeholder="Vul je titel in" required/>
            <span data-valmsg-for="Recommendations[${recommendationIndex}].Title" data-val="true" class="text-danger"></span>
        </div>

        <div class="form-group mt-3">
            <label>Beschrijving</label>
            <input type="text" name="Recommendations[${recommendationIndex}].Description" class="form-control" placeholder="Description" required/>
            <span data-valmsg-for="Recommendations[${recommendationIndex}].Description" data-val="true" class="text-danger"></span>
        </div>

        <div class="form-group mt-3">
            <label>Type stemoptie</label>
            <select name="Recommendations[${recommendationIndex}].SelectedVoteOptionType" class="form-control">
                <option value="Majority">Meerderheid (Voor/Tegen)</option>
                <option value="Opinion">Mening (Eens/Oneens/Neutraal)</option>
            </select>
        </div>
    `;
    container.appendChild(newItem);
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