let a=0;document.addEventListener("DOMContentLoaded",()=>{var l;(l=document.getElementById("addStepButton"))==null||l.addEventListener("click",v),document.querySelectorAll(".delete-step-btn").forEach(n=>{n.addEventListener("click",function(){const s=n.closest(".step-item");s&&(s.remove(),c())})}),document.querySelectorAll(".deselect-all-btn").forEach(n=>{n.addEventListener("click",function(){const s=n.closest(".step-item"),e=s==null?void 0:s.querySelector('select.form-select[multiple][name^="Steps"]');e&&(Array.from(e.options).forEach(o=>o.selected=!1),c())})}),c()});document.addEventListener("change",function(l){l.target&&l.target.matches('select.form-select[multiple][name^="Steps"]')&&c()});function c(){const l=Array.from(document.querySelectorAll('select.form-select[multiple][name^="Steps"]')),n=document.getElementById("recommendation-options-template");if(!n)return;const s=new Set;l.forEach(e=>{Array.from(e.selectedOptions).forEach(o=>s.add(Number(o.value)))}),l.forEach(e=>{const o=Array.from(e.selectedOptions).map(t=>t.value),i=document.createElement("div");i.innerHTML=n.innerHTML;let r=Array.from(i.children);o.forEach(t=>{if(!r.some(d=>d.value===t)){let d=t;for(const f of l){const u=Array.from(f.options).find(b=>b.value===t);if(u){d=u.text;break}}const p=document.createElement("option");p.value=t,p.text=d,r.push(p)}});const m=r.filter(t=>!s.has(Number(t.value))||o.includes(t.value));e.innerHTML="",m.forEach(t=>{e.appendChild(t.cloneNode(!0))}),Array.from(e.options).forEach(t=>{o.includes(t.value)&&(t.selected=!0)})})}function v(){var o,i;const l=document.getElementById("steps");if(!l)return;const n=document.getElementById("recommendation-options-template"),s=n?n.innerHTML:"",e=document.createElement("div");e.className="step-item card mb-3 p-3 bg-light bg-opacity-10",e.innerHTML=`
        <div class="form-floating mb-3">
            <input type="text" name="Steps[${a}].Title" class="form-control" placeholder="Titel van de stap" required />
            <label>Titel van de stap</label>
        </div>
        <div class="form-floating mb-3">
            <textarea name="Steps[${a}].Description" class="form-control" placeholder="Beschrijving" required></textarea>
            <label>Beschrijving</label>
        </div>
        <div class="row g-2 mb-3">
            <div class="col">
                <div class="form-floating">
                    <input type="datetime-local" name="Steps[${a}].Period.StartDate" class="form-control" />
                    <label>Startdatum en tijd</label>
                </div>
            </div>
            <div class="col">
                <div class="form-floating">
                    <input type="datetime-local" name="Steps[${a}].Period.EndDate" class="form-control" />
                    <label>Einddatum en tijd</label>
                </div>
            </div>
        </div>
        <div class="mb-3">
            <label>Selecteer aanbevelingen</label>
            <button type="button" class="btn btn-secondary btn-sm deselect-all-btn mb-2 ms-2">Deselecteer alles</button>
            <select class="form-select" multiple name="Steps[${a}].Recommendations">
                ${s}
            </select>
        </div>
        <div class="mb-3">
            <label>Upload bestanden</label>
            <input type="file" name="Steps[${a}].UploadedFiles" multiple class="form-control" />
        </div>
        <button type="button" class="btn btn-danger btn-sm delete-step-btn mt-2">Verwijder stap</button>
    `,l.appendChild(e),(o=e.querySelector(".deselect-all-btn"))==null||o.addEventListener("click",function(){const r=e.querySelector('select.form-select[multiple][name^="Steps"]');r&&(Array.from(r.options).forEach(m=>m.selected=!1),c())}),(i=e.querySelector(".delete-step-btn"))==null||i.addEventListener("click",()=>{e.remove(),c()}),a++,c()}
//# sourceMappingURL=timeline.entry.js.map
