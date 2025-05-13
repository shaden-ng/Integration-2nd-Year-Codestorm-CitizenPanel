let criteriaIndex = 0;
let optionIndexes: Record<number, number> = {};
let answerOptionsDict = {};

function addAnswerOption(index: number): void {
    if (!(index in optionIndexes)) {
        optionIndexes[index] = 0;
    }

    const characteristicKey = document.querySelector(`input[name="Criterias[${index}].CitizenCharacteristic.CharacteristicKey"]`).value;

    const answerContainer = document.getElementById(`answerOptionsList_${index}`)!;
    const optionIdx = optionIndexes[index];

    const html = `
                <div class="row mb-2">
                    <label class="col-sm-2 col-form-label">Beschrijving</label>
                    <div class="col-sm-4">
                        <input name="Criterias[${index}].AnswerOptions[${optionIdx}].Description" class="form-control" required/>
                        <input class="form-control" name="Criterias[${index}].CitizenCharacteristic.CharacteristicKey" hidden>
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

    // Attach event listener to dynamically added fields
    document.querySelector(`input[name="Criterias[${index}].AnswerOptions[${optionIdx}].Description"]`)
        .addEventListener('input', function () {
            // Update dictionary when Description is entered
            const description = this.value;
            if (characteristicKey && description) {
                answerOptionsDict[characteristicKey] = description;
                console.log(answerOptionsDict); // You can see the dictionary in the console
            }
        });
}

function addCriteria(): void {
    const container = document.getElementById("criteriaList")!;

    const html = `
                <div class="card p-3 mb-2 border rounded" id="criteria_${criteriaIndex}">
                    <div class="row mb-2">
                        <label class="col-sm-2 col-form-label">Criteria Genre</label>
                        <div class="col-sm-10">
                            <input class="form-control" name="Criterias[${criteriaIndex}].CitizenCharacteristic.CharacteristicKey"/>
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
                    <div class="row mb-2">
                    <label class="col-sm-2 col-form-label">Is deze Criteria Bekend</label>
                        <div class="col-sm-10">
                            <input type="checkbox" class="form-check-input" name="Criterias[${criteriaIndex}].AskCandidate" value="true">
                        </div>
                    </div>
                </div>
            `;
    container.insertAdjacentHTML("beforeend", html);
    criteriaIndex++;
}

document.addEventListener("DOMContentLoaded", () => {
    // Add main criteria button event
    document.getElementById("addCriteriaBtn")?.addEventListener("click", addCriteria);

    // Delegate answer option buttons since they're added dynamically
    document.addEventListener("click", (e) => {
        const target = e.target as HTMLElement;
        if (target.classList.contains("add-answer-btn")) {
            const index = parseInt(target.getAttribute("data-criteria-index")!);
            addAnswerOption(index);
        }
    });
});