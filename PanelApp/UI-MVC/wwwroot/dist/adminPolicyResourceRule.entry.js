function c(s,e){const t=s.value,n=s.closest(".card-body");if(!n)return;const i=n.querySelector('select[name*="RequiredAnswerValue"]');if(!i){console.error("Answer select not found");return}i.innerHTML='<option value="">-- Selecteer een antwoord --</option>';const o=e.find(r=>r.id.toString()===t);if(!o||!o.options){console.warn(`No question or options found for ID: ${t}`);return}o.options.forEach(r=>{const a=document.createElement("option");a.value=r.value,a.textContent=`${r.description} (${r.value})`,i.appendChild(a)})}function l(s){const e=Array.from(s.querySelectorAll(".condition-card"));if(e.length===0){s.innerHTML=`
            <div class="alert alert-info">
                Er zijn nog geen voorwaarden toegevoegd. Klik op 'Voorwaarde toevoegen' om te bepalen wanneer deze regel van toepassing moet zijn.
            </div>
        `;return}e.forEach((t,n)=>{const i=t.querySelector("h6");i&&(i.textContent=`Voorwaarde ${n+1}`),t.querySelectorAll('[name^="Conditions["]').forEach(o=>{const r=o,a=r.name.replace(/Conditions$$\d+$$/,`Conditions[${n}]`);r.name=a})})}function u(){const s=document.getElementById("all-questions-data");if(!s||!s.textContent)return console.error("Questions data element not found or empty"),[];try{const e=s.textContent.trim(),t=JSON.parse(e);if(Array.isArray(t))return console.log(`Successfully loaded ${t.length} questions`),t;console.error("Questions data is not an array")}catch(e){console.error("Failed to parse questions data:",e)}return[]}class d{constructor(e){this.containerId=e,this.questions=[],this.conditionIndex=0,this.questions=u(),this.init()}init(){this.setupEventListeners(),this.initializeExistingElements()}setupEventListeners(){document.addEventListener("change",t=>{const n=t.target;n&&n.matches('select[name*="QuestionId"]')&&c(n,this.questions)});const e=document.getElementById("addConditionBtn");e==null||e.addEventListener("click",()=>this.addCondition())}addCondition(){if(this.questions.length===0){alert("Geen vragen beschikbaar. Probeer later opnieuw.");return}const e=this.conditionIndex,t=this.questions.map(o=>`<option value="${o.id}">${o.description}</option>`).join(""),n=`
            <div class="card mb-3 condition-card">
                <div class="card-body">
                    <div class="d-flex justify-content-between align-items-center mb-2">
                        <h6 class="mb-0">Voorwaarde ${e+1}</h6>
                        <button type="button" class="btn btn-sm btn-danger remove-condition">Verwijderen</button>
                    </div>
                    <input type="hidden" name="Conditions[${e}].Id" value="0" />
                    <div class="form-group mb-2">
                        <label>Vraag</label>
                        <select class="form-control question-select" name="Conditions[${e}].QuestionId" required>
                            <option value="">-- Selecteer een vraag --</option>
                            ${t}
                        </select>
                    </div>
                    <div class="form-group">
                        <label>Vereiste antwoordwaarde</label>
                        <select class="form-control answer-select" name="Conditions[${e}].RequiredAnswerValue" required>
                            <option value="">-- Selecteer een antwoord --</option>
                        </select>
                        <small class="form-text text-muted">Selecteer het antwoord dat moet voldoen aan deze voorwaarde.</small>
                    </div>
                </div>
            </div>
        `,i=document.getElementById(this.containerId);i&&(i.querySelectorAll(".alert-info").forEach(o=>o.remove()),i.insertAdjacentHTML("beforeend",n)),this.conditionIndex++}removeCondition(e){const t=e.closest(".condition-card");t==null||t.remove(),this.renumberConditions()}renumberConditions(){const e=document.getElementById(this.containerId);e&&(l(e),this.conditionIndex=e.querySelectorAll(".condition-card").length)}initializeExistingElements(){const e=document.querySelectorAll('select[name*="QuestionId"]');e.forEach(t=>{const n=t;if(n.value){c(n,this.questions);const i=n.closest(".card-body"),o=i==null?void 0:i.querySelector('select[name*="RequiredAnswerValue"]');if(o){const r=o.getAttribute("data-original-value")||o.value;r&&(o.value=r)}}}),this.conditionIndex=e.length}}document.addEventListener("DOMContentLoaded",()=>{var s;console.log("Initializing policy resource rule script..."),new d("conditionsContainer"),(s=document.getElementById("conditionsContainer"))==null||s.addEventListener("click",e=>{const t=e.target;t.matches("button.remove-condition")&&new d("conditionsContainer").removeCondition(t)})});
//# sourceMappingURL=adminPolicyResourceRule.entry.js.map
