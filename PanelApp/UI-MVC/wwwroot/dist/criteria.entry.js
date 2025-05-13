let n=0,a={};function r(e){e in a||(a[e]=0);const t=document.getElementById(`answerOptionsList_${e}`),s=a[e],i=`
                <div class="row mb-2">
                    <label class="col-sm-2 col-form-label">Beschrijving</label>
                    <div class="col-sm-4">
                        <input required name="Criterias[${e}].AnswerOptions[${s}].Description" class="form-control"/>
                        <span class="text-danger"></span>
                    </div>
                    <label class="col-sm-2 col-form-label">Percentage</label>
                    <div class="col-sm-4">
                        <input required type="number" name="Criterias[${e}].AnswerOptions[${s}].Weight" class="form-control"/>
                        <span class="text-danger"></span>
                    </div>
                </div>
            `;t.insertAdjacentHTML("beforeend",i),a[e]++}function o(){const e=document.getElementById("criteriaList"),t=`
                <div class="card p-3 mb-2 border rounded" id="criteria_${n}">
                    <div class="row mb-2">
                        <label class="col-sm-2 col-form-label">Criteria Genre</label>
                        <div class="col-sm-10">
                            <input class="form-control" name="Criterias[${n}].CitizenCharacteristic.Name"/>
                            <span class="text-danger"></span>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <label class="col-sm-2 col-form-label">Antwoord Opties</label>
                        <div class="col-sm-10">
                            <button type="button" class="btn btn-outline-secondary mb-2 add-answer-btn" data-criteria-index="${n}">Voeg antwoord toe</button>
                            <span class="text-danger"></span>
                        <div id="answerOptionsList_${n}">

                        </div>
                    </div>
                </div>
            `;e.insertAdjacentHTML("beforeend",t),n++}document.addEventListener("DOMContentLoaded",()=>{var e;(e=document.getElementById("addCriteriaBtn"))==null||e.addEventListener("click",o),document.addEventListener("click",t=>{const s=t.target;if(s.classList.contains("add-answer-btn")){const i=parseInt(s.getAttribute("data-criteria-index"));r(i)}})});
//# sourceMappingURL=criteria.entry.js.map
