function p(a){return!a||a.length===0?(console.warn("ambitionLevel.ts: processPhaseTypes is null, undefined, or empty."),'<option value="">No types loaded</option>'):a.map(s=>`<option value="${s.Value}">${s.Text}</option>`).join("")}function c(a){const s=a.closest("form");s&&typeof $<"u"&&$.validator&&$.validator.unobtrusive&&$.validator.unobtrusive.parse(s)}function u(a){const s=a.querySelectorAll(".phase-detail-item");return s.forEach((e,t)=>{e.querySelectorAll("input, select, textarea").forEach(l=>{const n=l.getAttribute("name"),m=l.getAttribute("id");if(n){const r=n.replace(/PhaseDetails\[\d+\]/,`PhaseDetails[${t}]`);l.setAttribute("name",r);const d=e.querySelector(`span[data-valmsg-for="${n}"]`);d&&d.setAttribute("data-valmsg-for",r)}if(m){const r=m.replace(/PhaseDetails_\d+__/,`PhaseDetails_${t}__`);l.setAttribute("id",r);const d=e.querySelector(`label[for="${m}"]`);d&&d.setAttribute("for",r)}});const i=e.querySelector(".card-title");i&&(i.textContent=`Fase ${t+1}`)}),s.length}function f(a,s){console.log("ambitionLevel.ts: _initializeCreateAmbitionLevelForm called with initialCount:",a,"processPhaseTypes count:",s.length);let e=a;const t=document.getElementById("phaseDetailsContainer"),o=document.getElementById("addPhaseDetail");!t||!o||(o.addEventListener("click",function(){const i=`
            <div class="phase-detail-item card mb-3">
                <div class="card-body">
                    <h5 class="card-title">Nieuwe Fase</h5>
                    <div class="form-group mb-2">
                        <label class="control-label" for="PhaseDetails_${e}__ProcessPhaseTypeId">Procesfase Type</label>
                        <select name="PhaseDetails[${e}].ProcessPhaseTypeId" id="PhaseDetails_${e}__ProcessPhaseTypeId" class="form-select">
                            <option value="">-- Selecteer Type --</option>
                            ${p(s)}
                        </select>
                        <span class="text-danger" data-valmsg-for="PhaseDetails[${e}].ProcessPhaseTypeId"></span>
                    </div>
                    <div class="form-group mb-2">
                        <label class="control-label" for="PhaseDetails_${e}__Description">Description</label>
                        <textarea name="PhaseDetails[${e}].Description" id="PhaseDetails_${e}__Description" class="form-control" rows="2"></textarea>
                        <span class="text-danger" data-valmsg-for="PhaseDetails[${e}].Description"></span>
                    </div>
                    <div class="form-group mb-2">
                        <label class="control-label" for="PhaseDetails_${e}__EstimatedBudget">EstimatedBudget</label>
                        <input name="PhaseDetails[${e}].EstimatedBudget" id="PhaseDetails_${e}__EstimatedBudget" class="form-control" type="number" step="0.01" />
                        <span class="text-danger" data-valmsg-for="PhaseDetails[${e}].EstimatedBudget"></span>
                    </div>
                    <div class="form-group mb-2">
                        <label class="control-label" for="PhaseDetails_${e}__PlatformFeatureLinks">Platform Feature Links (JSON)</label>
                        <textarea name="PhaseDetails[${e}].PlatformFeatureLinks" id="PhaseDetails_${e}__PlatformFeatureLinks" class="form-control" rows="2">[]</textarea>
                        <span class="text-danger" data-valmsg-for="PhaseDetails[${e}].PlatformFeatureLinks"></span>
                    </div>
                    <button type="button" class="btn btn-danger btn-sm remove-phase-detail mt-2">Verwijder Fase</button>
                </div>
            </div>`;t.insertAdjacentHTML("beforeend",i),e++,c(t)}),t.addEventListener("click",function(i){var n;const l=i.target;l&&l.classList.contains("remove-phase-detail")&&((n=l.closest(".phase-detail-item"))==null||n.remove(),e=u(t),c(t))}))}function h(a,s){let e=a;const t=document.getElementById("phaseDetailsContainer"),o=document.getElementById("addPhaseDetail");!t||!o||(o.addEventListener("click",function(){const i=`
            <div class="phase-detail-item card mb-3">
                <div class="card-body">
                    <h5 class="card-title">Nieuwe Fase</h5>
                    <input type="hidden" name="PhaseDetails[${e}].Id" value="0" /> 
                    <div class="form-group mb-2">
                        <label class="control-label" for="PhaseDetails_${e}__ProcessPhaseTypeId">Procesfase Type</label>
                        <select name="PhaseDetails[${e}].ProcessPhaseTypeId" id="PhaseDetails_${e}__ProcessPhaseTypeId" class="form-select">
                            <option value="">-- Selecteer Type --</option>
                            ${p(s)}
                        </select>
                        <span class="text-danger" data-valmsg-for="PhaseDetails[${e}].ProcessPhaseTypeId"></span>
                    </div>
                    <div class="form-group mb-2">
                        <label class="control-label" for="PhaseDetails_${e}__Description">Description</label>
                        <textarea name="PhaseDetails[${e}].Description" id="PhaseDetails_${e}__Description" class="form-control" rows="2"></textarea>
                        <span class="text-danger" data-valmsg-for="PhaseDetails[${e}].Description"></span>
                    </div>
                    <div class="form-group mb-2">
                        <label class="control-label" for="PhaseDetails_${e}__EstimatedBudget">EstimatedBudget</label>
                        <input name="PhaseDetails[${e}].EstimatedBudget" id="PhaseDetails_${e}__EstimatedBudget" class="form-control" type="number" step="0.01" />
                        <span class="text-danger" data-valmsg-for="PhaseDetails[${e}].EstimatedBudget"></span>
                    </div>
                    <div class="form-group mb-2">
                        <label class="control-label" for="PhaseDetails_${e}__PlatformFeatureLinks">Platform Feature Links (JSON)</label>
                        <textarea name="PhaseDetails[${e}].PlatformFeatureLinks" id="PhaseDetails_${e}__PlatformFeatureLinks" class="form-control" rows="2">[]</textarea>
                        <span class="text-danger" data-valmsg-for="PhaseDetails[${e}].PlatformFeatureLinks"></span>
                    </div>
                    <button type="button" class="btn btn-danger btn-sm remove-phase-detail mt-2">Verwijder Fase</button>
                </div>
            </div>`;t.insertAdjacentHTML("beforeend",i),e++,c(t)}),t.addEventListener("click",function(i){var n;const l=i.target;l&&l.classList.contains("remove-phase-detail")&&((n=l.closest(".phase-detail-item"))==null||n.remove(),e=u(t),c(t))}))}document.addEventListener("DOMContentLoaded",()=>{const a=document.getElementById("ambitionLevelData");if(!a){console.log("ambitionLevel.ts: #ambitionLevelData element not found. Assuming this page does not require ambition level form initialization. Skipping.");return}console.log("ambitionLevel.ts: dataElement (#ambitionLevelData) found on page:",window.location.pathname,a);const s=a.dataset.pageType,e=a.dataset.initialCount,t=a.dataset.processPhaseTypes,o=parseInt(e||"0",10);if(!isNaN(o)&&s&&t)try{const i=JSON.parse(t);s==="Create"?f(o,i):s==="Edit"?h(o,i):console.warn("ambitionLevel.ts: Unknown pageType:",s)}catch(i){console.error("ambitionLevel.ts: Failed to parse processPhaseTypes JSON from data attribute. JSON string (first 100 chars):",t==null?void 0:t.substring(0,100),"Error:",i)}});
//# sourceMappingURL=ambitionLevel.entry.js.map
