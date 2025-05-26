let t=0,i={};function r(e){e in i||(i[e]=0);const s=document.getElementById(`answerOptionsList_${e}`),a=i[e],n=`
                <div class="row mb-2">
                    <label class="col-sm-2 col-form-label">Antwoord Beschrijving</label>
                    <div class="col-sm-4">
                        <input name="Criterias[${e}].AnswerOptions[${a}].Description" class="form-control" required/>
                        <input class="form-control" name="Criterias[${e}].CitizenCharacteristic.CharacteristicValue" hidden>
                        <span class="text-danger"></span>
                    </div>
                    <label class="col-sm-2 col-form-label">Percentage</label>
                    <div class="col-sm-4">
                        <input required type="number" name="Criterias[${e}].AnswerOptions[${a}].Weight" class="form-control"/>
                        <span class="text-danger"></span>
                    </div>
                </div>
            `;s.insertAdjacentHTML("beforeend",n),i[e]++}function l(){const e=document.getElementById("criteriaList"),s=`x
                <div class="card p-3 mb-2 border rounded" id="criteria_${t}">
                    <div class="row mb-2">
                        <label class="col-sm-2 col-form-label">Criteria Beschrijving</label>
                        <div class="col-sm-10">
                            <input class="form-control" name="Criterias[${t}].CriteriaDescription"/>
                            <span class="text-danger"></span>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <label class="col-sm-2 col-form-label">Antwoord Opties</label>
                        <div class="col-sm-10">
                            <button type="button" class="btn btn-outline-secondary mb-2 add-answer-btn" data-criteria-index="${t}">Voeg antwoord toe</button>
                            <span class="text-danger"></span>                    
                            <div id="answerOptionsList_${t}">

                            </div>
                        </div>
                    </div>
                    <div class="row mb-2">
                    <label class="col-sm-2 col-form-label">Is deze Criteria Bekend</label>
                        <div class="col-sm-10">
                            <input type="checkbox" class="form-check-input" name="Criterias[${t}].AskCandidate" value="true">
                        </div>
                    </div>
                    <p class="text-primary fw-semibold fst-italic">Opgelet! De som van deze criteria moet gelijk zijn aan 100!</p>
                </div>
            `;e.insertAdjacentHTML("beforeend",s),t++}document.addEventListener("DOMContentLoaded",()=>{var e;(e=document.getElementById("addCriteriaBtn"))==null||e.addEventListener("click",l),document.addEventListener("click",s=>{const a=s.target;if(a.classList.contains("add-answer-btn")){const n=parseInt(a.getAttribute("data-criteria-index"));r(n)}})});
//# sourceMappingURL=criteria.entry.js.map
