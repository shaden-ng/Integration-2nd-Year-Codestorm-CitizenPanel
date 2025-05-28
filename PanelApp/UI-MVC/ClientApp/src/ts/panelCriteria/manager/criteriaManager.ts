import {appendHTML, getElementOrThrow} from "../utils/criteriaUtils";

export class CriteriaManager {
    private criteriaIndex = 0;
    private optionIndexes: Record<number, number> = {};
    
    public addCriteria(): void {
        const container = getElementOrThrow("criteriaList");
        const html = this.generateCriteriaHTML(this.criteriaIndex);
        appendHTML(container, html);
        this.criteriaIndex++;
    }

    public addAnswerOption(index: number): void {
        if (!(index in this.optionIndexes)) {
            this.optionIndexes[index] = 0;
        }

        const answerContainer = getElementOrThrow(`answerOptionsList_${index}`);
        const optionIdx = this.optionIndexes[index];
        const html = this.generateAnswerOptionHTML(index, optionIdx);
        appendHTML(answerContainer, html);

        this.optionIndexes[index]++;
    }
    
    private generateCriteriaHTML(index: number): string {
        return `
            <div class="card p-3 mb-2 border rounded" id="criteria_${index}">
                <div class="row mb-2">
                    <label class="col-sm-2 col-form-label">Criteria Beschrijving</label>
                    <div class="col-sm-10">
                        <input class="form-control" name="Criterias[${index}].CriteriaDescription"/>
                        <span class="text-danger"></span>
                    </div>
                </div>
                <div class="row mb-2">
                    <label class="col-sm-2 col-form-label">Antwoord Opties</label>
                    <div class="col-sm-10">
                        <button type="button" class="btn btn-outline-secondary mb-2 add-answer-btn" data-criteria-index="${index}">Voeg antwoord toe</button>
                        <span class="text-danger"></span>                    
                        <div id="answerOptionsList_${index}"></div>
                    </div>
                </div>
                <div class="row mb-2">
                    <label class="col-sm-2 col-form-label">Is deze Criteria Bekend</label>
                    <div class="col-sm-10">
                        <input type="checkbox" class="form-check-input" name="Criterias[${index}].AskCandidate" value="true">
                    </div>
                </div>
                <div class="row mb-2">
                    <label class="col-sm-2 col-form-label">Moet deze Criteria gekruisd zijn</label>
                    <div class="col-sm-10">
                        <input type="checkbox" class="form-check-input" name="Criterias[${index}].Crossed" value="true">
                    </div>
                </div>
                <p class="text-primary fw-semibold fst-italic">Opgelet! De som van deze criteria moet gelijk zijn aan 100!</p>
            </div>
        `;
    }
    
    private generateAnswerOptionHTML(criteriaIndex: number, optionIndex: number): string {
        return `
            <div class="row mb-2">
                <label class="col-sm-2 col-form-label">Antwoord Beschrijving</label>
                <div class="col-sm-4">
                    <input name="Criterias[${criteriaIndex}].AnswerOptions[${optionIndex}].Description" class="form-control" required/>
                    <input class="form-control" name="Criterias[${criteriaIndex}].CitizenCharacteristic.CharacteristicValue" hidden>
                    <span class="text-danger"></span>
                </div>
                <label class="col-sm-2 col-form-label">Percentage</label>
                <div class="col-sm-4">
                    <input required type="number" name="Criterias[${criteriaIndex}].AnswerOptions[${optionIndex}].Weight" class="form-control"/>
                    <span class="text-danger"></span>
                </div>
            </div>
        `;
    }
}