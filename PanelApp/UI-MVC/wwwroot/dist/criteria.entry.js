function a(t,e){t.insertAdjacentHTML("beforeend",e)}function r(t){const e=document.getElementById(t);if(!e)throw new Error(`Element with id "${t}" not found`);return e}class l{constructor(){this.criteriaIndex=0,this.optionIndexes={}}addCriteria(){const e=r("criteriaList"),s=this.generateCriteriaHTML(this.criteriaIndex);a(e,s),this.criteriaIndex++}addAnswerOption(e){e in this.optionIndexes||(this.optionIndexes[e]=0);const s=r(`answerOptionsList_${e}`),i=this.optionIndexes[e],o=this.generateAnswerOptionHTML(e,i);a(s,o),this.optionIndexes[e]++}generateCriteriaHTML(e){return`
            <div class="card p-3 mb-2 border rounded" id="criteria_${e}">
                <div class="row mb-2">
                    <label class="col-sm-2 col-form-label">Criteria Beschrijving</label>
                    <div class="col-sm-10">
                        <input class="form-control" name="Criterias[${e}].CriteriaDescription"/>
                        <span class="text-danger"></span>
                    </div>
                </div>
                <div class="row mb-2">
                    <label class="col-sm-2 col-form-label">Antwoord Opties</label>
                    <div class="col-sm-10">
                        <button type="button" class="btn btn-outline-secondary mb-2 add-answer-btn" data-criteria-index="${e}">Voeg antwoord toe</button>
                        <span class="text-danger"></span>                    
                        <div id="answerOptionsList_${e}"></div>
                    </div>
                </div>
                <div class="row mb-2">
                    <label class="col-sm-2 col-form-label">Is deze Criteria Bekend</label>
                    <div class="col-sm-10">
                        <input type="checkbox" class="form-check-input" name="Criterias[${e}].AskCandidate" value="true">
                    </div>
                </div>
                <div class="row mb-2">
                    <label class="col-sm-2 col-form-label">Moet deze Criteria gekruisd zijn</label>
                    <div class="col-sm-10">
                        <input type="checkbox" class="form-check-input" name="Criterias[${e}].Crossed" value="true">
                    </div>
                </div>
                <p class="text-primary fw-semibold fst-italic">Opgelet! De som van deze criteria moet gelijk zijn aan 100!</p>
            </div>
        `}generateAnswerOptionHTML(e,s){return`
            <div class="row mb-2">
                <label class="col-sm-2 col-form-label">Antwoord Beschrijving</label>
                <div class="col-sm-4">
                    <input name="Criterias[${e}].AnswerOptions[${s}].Description" class="form-control" required/>
                    <input class="form-control" name="Criterias[${e}].CitizenCharacteristic.CharacteristicValue" hidden>
                    <span class="text-danger"></span>
                </div>
                <label class="col-sm-2 col-form-label">Percentage</label>
                <div class="col-sm-4">
                    <input required type="number" name="Criterias[${e}].AnswerOptions[${s}].Weight" class="form-control"/>
                    <span class="text-danger"></span>
                </div>
            </div>
        `}}const n=new l;document.addEventListener("DOMContentLoaded",()=>{const t=document.getElementById("addCriteriaBtn");t==null||t.addEventListener("click",()=>n.addCriteria()),document.addEventListener("click",e=>{const s=e.target;if(s.classList.contains("add-answer-btn")){const i=parseInt(s.getAttribute("data-criteria-index"));n.addAnswerOption(i)}})});
//# sourceMappingURL=criteria.entry.js.map
