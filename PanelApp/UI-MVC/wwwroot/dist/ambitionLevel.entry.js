function f(e){return!e||e.length===0?(console.warn("Geen procesfase typen beschikbaar."),'<option value="">Geen typen geladen</option>'):e.map(t=>`<option value="${t.Value}">${t.Text}</option>`).join("")}function h(e){const t=e.querySelectorAll(".phase-detail-item");return t.forEach((o,n)=>{o.querySelectorAll("input, select, textarea").forEach(s=>{const l=s.getAttribute("name"),m=s.getAttribute("id");if(l){const i=l.replace(/PhaseDetails\[\d+\]/,`PhaseDetails[${n}]`);s.setAttribute("name",i);const r=o.querySelector(`span[data-valmsg-for="${l}"]`);r&&r.setAttribute("data-valmsg-for",i)}if(m){const i=m.replace(/PhaseDetails_\d+__/,`PhaseDetails_${n}__`);s.setAttribute("id",i);const r=o.querySelector(`label[for="${m}"]`);r&&r.setAttribute("for",i)}});const a=o.querySelector(".card-title");a&&(a.textContent=`Fase ${n+1}`)}),t.length}function p(e){const t=e.closest("form");t&&typeof $<"u"&&$.validator&&$.validator.unobtrusive&&$.validator.unobtrusive.parse(t)}let d=0;function b(e,t,o=!1){return`
    <div class="phase-detail-item card mb-3">
      <div class="card-body">
        <h5 class="card-title">Nieuwe Fase</h5>
        ${o?`<input type="hidden" name="PhaseDetails[${e}].Id" value="0" />`:""}
        <div class="form-group mb-2">
          <label class="control-label" for="PhaseDetails_${e}__ProcessPhaseTypeId">Procesfase Type</label>
          <select name="PhaseDetails[${e}].ProcessPhaseTypeId" id="PhaseDetails_${e}__ProcessPhaseTypeId" class="form-select">
            <option value="">-- Selecteer Type --</option>
            ${f(t)}
          </select>
          <span class="text-danger" data-valmsg-for="PhaseDetails[${e}].ProcessPhaseTypeId"></span>
        </div>
        <div class="form-group mb-2">
          <label class="control-label" for="PhaseDetails_${e}__Description">Omschrijving</label>
          <textarea name="PhaseDetails[${e}].Description" id="PhaseDetails_${e}__Description" class="form-control" rows="2"></textarea>
          <span class="text-danger" data-valmsg-for="PhaseDetails[${e}].Description"></span>
        </div>
        <div class="form-group mb-2">
          <label class="control-label" for="PhaseDetails_${e}__EstimatedBudget">Geschatte Begroting</label>
          <input name="PhaseDetails[${e}].EstimatedBudget" id="PhaseDetails_${e}__EstimatedBudget" class="form-control" type="number" step="0.01" />
          <span class="text-danger" data-valmsg-for="PhaseDetails[${e}].EstimatedBudget"></span>
        </div>
        <div class="form-group mb-2">
          <label class="control-label" for="PhaseDetails_${e}__PlatformFeatureLinks">Platformkenmerk Links (JSON)</label>
          <textarea name="PhaseDetails[${e}].PlatformFeatureLinks" id="PhaseDetails_${e}__PlatformFeatureLinks" class="form-control" rows="2">[]</textarea>
          <span class="text-danger" data-valmsg-for="PhaseDetails[${e}].PlatformFeatureLinks"></span>
        </div>
        <button type="button" class="btn btn-danger btn-sm remove-phase-detail mt-2">Verwijder Fase</button>
      </div>
    </div>`}function u(e,t,o,n,c=!1){d=o,t.addEventListener("click",function(){const a=b(d,n,c);e.insertAdjacentHTML("beforeend",a),d++,p(e)}),e.addEventListener("click",function(a){var l;const s=a.target;s.classList.contains("remove-phase-detail")&&((l=s.closest(".phase-detail-item"))==null||l.remove(),d=h(e),p(e))})}document.addEventListener("DOMContentLoaded",()=>{const e=document.getElementById("ambitionLevelData");if(!e){console.log("ambitionLevel.ts: #ambitionLevelData niet gevonden. Geen initialisatie uitgevoerd.");return}const t=e.dataset.pageType,o=e.dataset.initialCount??"0",n=parseInt(o,10),c=e.dataset.processPhaseTypes;try{const a=JSON.parse(c),s=document.getElementById("phaseDetailsContainer"),l=document.getElementById("addPhaseDetail");if(!s||!l){console.warn("ambitionLevel.ts: Container of knop niet gevonden.");return}t==="Create"?u(s,l,n,a,!1):t==="Edit"?u(s,l,n,a,!0):console.warn("Onbekende paginatype:",t)}catch(a){console.error("Kon fase typen niet parsen:",a)}});
//# sourceMappingURL=ambitionLevel.entry.js.map
