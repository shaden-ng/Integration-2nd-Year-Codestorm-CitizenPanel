let s=0,n={},c={};function l(e){e in n||(n[e]=0);const t=document.querySelector(`input[name="Criterias[${e}].CitizenCharacteristic.CharacteristicKey"]`).value,a=document.getElementById(`answerOptionsList_${e}`),i=n[e],o=`
                <div class="row mb-2">
                    <label class="col-sm-2 col-form-label">Beschrijving</label>
                    <div class="col-sm-4">
                        <input name="Criterias[${e}].AnswerOptions[${i}].Description" class="form-control" required/>
                        <input class="form-control" name="Criterias[${e}].CitizenCharacteristic.CharacteristicKey" hidden>
                        <span class="text-danger"></span>
                    </div>
                    <label class="col-sm-2 col-form-label">Percentage</label>
                    <div class="col-sm-4">
                        <input required type="number" name="Criterias[${e}].AnswerOptions[${i}].Weight" class="form-control"/>
                        <span class="text-danger"></span>
                    </div>
                </div>
            `;a.insertAdjacentHTML("beforeend",o),n[e]++,document.querySelector(`input[name="Criterias[${e}].AnswerOptions[${i}].Description"]`).addEventListener("input",function(){const r=this.value;t&&r&&(c[t]=r,console.log(c))})}function d(){const e=document.getElementById("criteriaList"),t=`
                <div class="card p-3 mb-2 border rounded" id="criteria_${s}">
                    <div class="row mb-2">
                        <label class="col-sm-2 col-form-label">Criteria Genre</label>
                        <div class="col-sm-10">
                            <input class="form-control" name="Criterias[${s}].CitizenCharacteristic.CharacteristicKey"/>
                            <span class="text-danger"></span>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <label class="col-sm-2 col-form-label">Antwoord Opties</label>
                        <div class="col-sm-10">
                            <button type="button" class="btn btn-outline-secondary mb-2 add-answer-btn" data-criteria-index="${s}">Voeg antwoord toe</button>
                            <span class="text-danger"></span>                    
                            <div id="answerOptionsList_${s}">

                            </div>
                        </div>
                    </div>
                    <div class="row mb-2">
                    <label class="col-sm-2 col-form-label">Is deze Criteria Bekend</label>
                        <div class="col-sm-10">
                            <input type="checkbox" class="form-check-input" name="Criterias[${s}].AskCandidate" value="true">
                        </div>
                    </div>
                </div>
            `;e.insertAdjacentHTML("beforeend",t),s++}document.addEventListener("DOMContentLoaded",()=>{var e;(e=document.getElementById("addCriteriaBtn"))==null||e.addEventListener("click",d),document.addEventListener("click",t=>{const a=t.target;if(a.classList.contains("add-answer-btn")){const i=parseInt(a.getAttribute("data-criteria-index"));l(i)}})});
//# sourceMappingURL=criteria.entry.js.map
