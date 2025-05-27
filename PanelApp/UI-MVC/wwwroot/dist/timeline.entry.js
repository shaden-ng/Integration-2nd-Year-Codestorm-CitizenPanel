function f(s){var l;const e=s.closest(".step-item"),n=e==null?void 0:e.querySelector('input[name$=".Id"]');if(n&&n.value){let t=document.getElementById("DeletedStepIds");t||(t=document.createElement("input"),t.type="hidden",t.name="DeletedStepIds",t.id="DeletedStepIds",t.value="",(l=e==null?void 0:e.closest("form"))==null||l.appendChild(t)),t.value+=(t.value?",":"")+n.value}e==null||e.remove(),S()}function S(){document.querySelectorAll(".step-item").forEach((e,n)=>{e.querySelectorAll("[name]").forEach(l=>{const t=l;t.name&&(t.name=t.name.replace(/Steps\[\d+\]/g,`Steps[${n}]`))})})}function c(){const s=Array.from(document.querySelectorAll('select.form-select[multiple][name^="Steps"]')),e=document.getElementById("recommendation-options-template");if(!e)return;const n=new Set;s.forEach(l=>{Array.from(l.selectedOptions).forEach(t=>n.add(Number(t.value)))}),s.forEach(l=>{const t=Array.from(l.selectedOptions).map(a=>a.value),i=document.createElement("div");i.innerHTML=e.innerHTML;let r=Array.from(i.children);t.forEach(a=>{if(!r.some(d=>d.value===a)){let d=a;for(const v of s){const u=Array.from(v.options).find(b=>b.value===a);if(u){d=u.text;break}}const p=document.createElement("option");p.value=a,p.text=d,r.push(p)}});const m=r.filter(a=>!n.has(Number(a.value))||t.includes(a.value));l.innerHTML="",m.forEach(a=>{l.appendChild(a.cloneNode(!0))}),Array.from(l.options).forEach(a=>{t.includes(a.value)&&(a.selected=!0)})})}let o=0;document.addEventListener("DOMContentLoaded",()=>{const s=document.getElementById("addStepButton");s&&s.addEventListener("click",g),document.querySelectorAll(".delete-step-btn").forEach(e=>{e.addEventListener("click",()=>{f(e),c()})}),document.querySelectorAll(".deselect-all-btn").forEach(e=>{e.addEventListener("click",function(){const n=e.closest(".step-item"),l=n==null?void 0:n.querySelector('select.form-select[multiple][name^="Steps"]');l&&(Array.from(l.options).forEach(t=>t.selected=!1),c())})}),document.addEventListener("change",function(e){e.target.matches('select.form-select[multiple][name^="Steps"]')&&c()}),c()});function g(){const s=document.getElementById("steps");if(!s)return;const e=document.getElementById("recommendation-options-template"),n=e?e.innerHTML:"",l=document.createElement("div");l.className="step-item card mb-3 p-3 bg-light bg-opacity-10",l.innerHTML=`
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
                ${n}
            </select>
        </div>
        <div class="mb-3">
            <label>Upload bestanden</label>
            <input type="file" name="Steps[${o}].UploadedFiles" multiple class="form-control" />
        </div>
        <button type="button" class="btn btn-danger btn-sm delete-step-btn mt-2">Verwijder stap</button>
    `,s.appendChild(l);const t=l.querySelector(".delete-step-btn");t.addEventListener("click",()=>{f(t),c()}),l.querySelector(".deselect-all-btn").addEventListener("click",()=>{const r=l.querySelector('select.form-select[multiple][name^="Steps"]');r&&(Array.from(r.options).forEach(m=>m.selected=!1),c())}),o++,c()}
//# sourceMappingURL=timeline.entry.js.map
