function f(a){const t=a.closest(".step-item");if(document.querySelectorAll(".step-item").length<=1){alert("Je kunt niet alle stappen verwijderen. Er moet minstens één stap overblijven.");return}if(t){const e=t.querySelector('input[name$=".Id"]'),l=document.getElementById("DeletedStepIds");if(e&&e.value){const r=l.value.split(",").filter(Boolean);r.push(e.value),l.value=r.join(",")}t.remove(),S(),c()}}function S(){document.querySelectorAll(".step-item").forEach((t,s)=>{t.querySelectorAll("[name]").forEach(e=>{const l=e;l.name&&(l.name=l.name.replace(/Steps\[\d+\]/g,`Steps[${s}]`))})})}function c(){const a=Array.from(document.querySelectorAll('select.form-select[multiple][name^="Steps"]')),t=document.getElementById("recommendation-options-template");if(!t)return;const s=new Set;a.forEach(e=>{Array.from(e.selectedOptions).forEach(l=>s.add(Number(l.value)))}),a.forEach(e=>{const l=Array.from(e.selectedOptions).map(n=>n.value),r=document.createElement("div");r.innerHTML=t.innerHTML;let i=Array.from(r.children);l.forEach(n=>{if(!i.some(d=>d.value===n)){let d=n;for(const v of a){const u=Array.from(v.options).find(b=>b.value===n);if(u){d=u.text;break}}const p=document.createElement("option");p.value=n,p.text=d,i.push(p)}});const m=i.filter(n=>!s.has(Number(n.value))||l.includes(n.value));e.innerHTML="",m.forEach(n=>{e.appendChild(n.cloneNode(!0))}),Array.from(e.options).forEach(n=>{l.includes(n.value)&&(n.selected=!0)})})}let o=0;document.addEventListener("DOMContentLoaded",()=>{const a=document.getElementById("addStepButton");a&&a.addEventListener("click",g),document.querySelectorAll(".delete-step-btn").forEach(t=>{t.addEventListener("click",()=>{f(t),c()})}),document.querySelectorAll(".deselect-all-btn").forEach(t=>{t.addEventListener("click",function(){const s=t.closest(".step-item"),e=s==null?void 0:s.querySelector('select.form-select[multiple][name^="Steps"]');e&&(Array.from(e.options).forEach(l=>l.selected=!1),c())})}),document.addEventListener("change",function(t){t.target.matches('select.form-select[multiple][name^="Steps"]')&&c()}),c()});function g(){const a=document.getElementById("steps");if(!a)return;const t=document.getElementById("recommendation-options-template"),s=t?t.innerHTML:"",e=document.createElement("div");e.className="step-item card mb-3 p-3 bg-light bg-opacity-10",e.innerHTML=`
        <div class="form-floating mb-3">
            <input type="text" name="Steps[${o}].Title" class="form-control" 
                   data-val="true" data-val-required="Titel is verplicht." 
                   placeholder="Titel van de stap"/>
            <label>Titel van de stap</label>
            <span class="text-danger field-validation-valid" 
                  data-valmsg-for="Steps[${o}].Title" 
                  data-valmsg-replace="true"></span>
        </div>
        <div class="form-floating mb-3">
            <textarea name="Steps[${o}].Description" class="form-control"
                      data-val="true" data-val-required="Beschrijving is verplicht."
                      placeholder="Beschrijving"></textarea>
            <label>Beschrijving</label>
            <span class="text-danger field-validation-valid" 
                  data-valmsg-for="Steps[${o}].Description" 
                  data-valmsg-replace="true"></span>
        </div>
        <div class="row g-2 mb-3">
            <div class="col">
                <div class="form-floating">
                    <input type="datetime-local" name="Steps[${o}].Period.StartDate" class="form-control" />
                    <label>Startdatum en tijd</label>
                </div>
            </div>
            <div class="col">
                <div class="form-floating">
                    <input type="datetime-local" name="Steps[${o}].Period.EndDate" class="form-control" />
                    <label>Einddatum en tijd</label>
                </div>
            </div>
        </div>
        <div class="mb-3">
            <label>Selecteer aanbevelingen</label>
            <button type="button" class="btn btn-secondary btn-sm deselect-all-btn mb-2 ms-2">Deselecteer alles</button>
            <select class="form-select" multiple name="Steps[${o}].Recommendations">
                ${s}
            </select>
        </div>
        <div class="mb-3">
            <label>Upload bestanden</label>
            <input type="file" name="Steps[${o}].UploadedFiles" multiple class="form-control" />
        </div>
        <button type="button" class="btn btn-danger btn-sm delete-step-btn mt-2">Verwijder stap</button>
    `,a.appendChild(e);const l=e.querySelector(".delete-step-btn");l.addEventListener("click",()=>{f(l),c()}),e.querySelector(".deselect-all-btn").addEventListener("click",()=>{const i=e.querySelector('select.form-select[multiple][name^="Steps"]');i&&(Array.from(i.options).forEach(m=>m.selected=!1),c())}),o++,c()}
//# sourceMappingURL=timeline.entry.js.map
