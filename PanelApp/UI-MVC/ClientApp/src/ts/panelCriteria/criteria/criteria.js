"use strict";
let criteriaIndex = 0;
let optionIndexes = {};

// let optionIndex = 0;
function addAnswerOption(index) {
    if (!(index in optionIndexes)) {
        optionIndexes[index] = 0;
    }
    const answerContainer = document.getElementById(`answerOptionsList_${index}`);
    const optionIdx = optionIndexes[index];
    const html = `
                <div class="row mb-2">
                    <label class="col-sm-2 col-form-label">Beschrijving</label>
                    <div class="col-sm-4">
                        <input required name="Criterias[${index}].AnswerOptions[${optionIdx}].Description" class="form-control"/>
                        <span class="text-danger"></span>
                    </div>
                    <label class="col-sm-2 col-form-label">Percentage</label>
                    <div class="col-sm-4">
                        <input required type="number" name="Criterias[${index}].AnswerOptions[${optionIdx}].Weight" class="form-control"/>
                        <span class="text-danger"></span>
                    </div>
                </div>
            `;
    answerContainer.insertAdjacentHTML("beforeend", html);
    optionIndexes[index]++;
}

function addCriteria() {
    const container = document.getElementById("criteriaList");
    const html = `
                <div class="card p-3 mb-2 border rounded" id="criteria_${criteriaIndex}">
                    <div class="row mb-2">
                        <label class="col-sm-2 col-form-label">Criteria Genre</label>
                        <div class="col-sm-10">
                            <input class="form-control" name="Criterias[${criteriaIndex}].CitizenCharacteristic.Name"/>
                            <span class="text-danger"></span>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <label class="col-sm-2 col-form-label">Antwoord Opties</label>
                        <div class="col-sm-10">
                            <button type="button" class="btn btn-outline-secondary mb-2 add-answer-btn" data-criteria-index="${criteriaIndex}">Voeg antwoord toe</button>
                            <span class="text-danger"></span>
                        <div id="answerOptionsList_${criteriaIndex}">

                        </div>
                    </div>
                </div>
            `;
    container.insertAdjacentHTML("beforeend", html);
    criteriaIndex++;
}

document.addEventListener("DOMContentLoaded", () => {
    var _a;
    // Add main criteria button event
    (_a = document.getElementById("addCriteriaBtn")) === null || _a === void 0 ? void 0 : _a.addEventListener("click", addCriteria);
    // Delegate answer option buttons since they're added dynamically
    document.addEventListener("click", (e) => {
        const target = e.target;
        if (target.classList.contains("add-answer-btn")) {
            const index = parseInt(target.getAttribute("data-criteria-index"));
            addAnswerOption(index);
        }
    });
});
