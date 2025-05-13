"use strict";
let recommendationIndex = 1;
document.addEventListener('DOMContentLoaded', () => {
    var _a;
    (_a = document.getElementById('addRecommendationButton')) === null || _a === void 0 ? void 0 : _a.addEventListener('click', addRecommendation);
    const initialSelect = document.querySelector('select[name="Recommendations[0].SelectedVoteOptionType"]');
    if (initialSelect) {
        toggleVoteOptions(initialSelect, 0);
    }
});
function addRecommendation() {
    const container = document.getElementById('recommendations');
    if (!container)
        return;
    const newItem = document.createElement('div');
    newItem.className = 'recommendation-item card mb-3 p-3 bg-light bg-opacity-10';
    newItem.innerHTML = `
<div id="recommendations">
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
        <label>Type stemoptie</label>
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
   </div>
    `;
    container.appendChild(newItem);
    recommendationIndex++;
}
function toggleVoteOptions(selectElement, index) {
    const majorityOptions = document.getElementById(`majorityVoteOptions_${index}`);
    const opinionOptions = document.getElementById(`opinionVoteOptions_${index}`);
    if (selectElement.value === 'Majority') {
        if (majorityOptions)
            majorityOptions.style.display = 'block';
        if (opinionOptions)
            opinionOptions.style.display = 'none';
    }
    else if (selectElement.value === 'Opinion') {
        if (majorityOptions)
            majorityOptions.style.display = 'none';
        if (opinionOptions)
            opinionOptions.style.display = 'block';
    }
    else {
        if (majorityOptions)
            majorityOptions.style.display = 'none';
        if (opinionOptions)
            opinionOptions.style.display = 'none';
    }
}
