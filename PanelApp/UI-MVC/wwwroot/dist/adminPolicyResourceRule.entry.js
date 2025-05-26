let a=[],l=0;document.addEventListener("DOMContentLoaded",u);function u(){console.log("Initializing policy resource rule script..."),m(),f(),v()}function m(){const n=document.getElementById("all-questions-data");if(!n||!n.textContent){console.error("Questions data element not found or empty");return}try{const e=n.textContent.trim(),o=JSON.parse(e);Array.isArray(o)?(a=o,console.log(`Successfully loaded ${a.length} questions`)):console.error("Questions data is not an array")}catch(e){console.error("Failed to parse questions data:",e)}}function f(){document.addEventListener("change",o=>{const t=o.target;t&&t.matches('select[name*="QuestionId"]')&&c(t)});const n=document.getElementById("addConditionBtn");n==null||n.addEventListener("click",g);const e=document.getElementById("conditionsContainer");e==null||e.addEventListener("click",o=>{const t=o.target;t.matches("button.remove-condition")&&p(t)})}function c(n){const e=n.value,o=n.closest(".card-body");if(!o)return;const t=o.querySelector('select[name*="RequiredAnswerValue"]');if(!t){console.error("Answer select not found");return}t.innerHTML='<option value="">-- Selecteer een antwoord --</option>';const i=a.find(r=>r.id.toString()===e);if(!i||!i.options){console.warn(`No question or options found for ID: ${e}`);return}i.options.forEach(r=>{const s=document.createElement("option");s.value=r.value,s.textContent=`${r.description} (${r.value})`,t.appendChild(s)})}function v(){const n=document.querySelectorAll('select[name*="QuestionId"]');n.forEach(e=>{const o=e;if(o.value){c(o);const t=o.closest(".card-body"),i=t==null?void 0:t.querySelector('select[name*="RequiredAnswerValue"]');if(i){const r=i.getAttribute("data-original-value")||i.value;r&&(i.value=r)}}}),l=n.length}function g(){if(a.length===0){alert("Geen vragen beschikbaar. Probeer later opnieuw.");return}const n=a.map(i=>`<option value="${i.id}">${i.description}</option>`).join(""),e=l,o=`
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
                        ${n}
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
    `,t=document.getElementById("conditionsContainer");t&&(t.querySelectorAll(".alert-info").forEach(i=>i.remove()),t.insertAdjacentHTML("beforeend",o)),l++}function p(n){const e=n.closest(".condition-card");e==null||e.remove(),b()}function b(){const n=document.getElementById("conditionsContainer");if(!n)return;const e=Array.from(n.querySelectorAll(".condition-card"));if(e.length===0){n.innerHTML=`<div class="alert alert-info">Er zijn nog geen voorwaarden toegevoegd. Klik op 'Voorwaarde toevoegen' om te bepalen wanneer deze regel van toepassing moet zijn.</div>`,l=0;return}e.forEach((o,t)=>{const i=o.querySelector("h6");i&&(i.textContent=`Voorwaarde ${t+1}`),o.querySelectorAll('[name^="Conditions["]').forEach(r=>{const s=r,d=s.name.replace(/Conditions\[\d+]/,`Conditions[${t}]`);s.name=d})}),l=e.length}
//# sourceMappingURL=adminPolicyResourceRule.entry.js.map
