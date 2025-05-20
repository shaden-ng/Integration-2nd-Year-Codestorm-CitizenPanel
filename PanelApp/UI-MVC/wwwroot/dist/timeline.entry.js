let r=0;document.addEventListener("DOMContentLoaded",()=>{var c;(c=document.getElementById("addStepButton"))==null||c.addEventListener("click",b);function s(){document.querySelectorAll(".step-item").forEach((e,l)=>{e.querySelectorAll("[name]").forEach(o=>{const t=o;t.name&&(t.name=t.name.replace(/Steps\[\d+\]/,`Steps[${l}]`))})})}document.querySelectorAll(".delete-step-btn").forEach(a=>{a.addEventListener("click",function(){var o;const e=a.closest(".step-item"),l=e==null?void 0:e.querySelector('input[name$=".Id"]');if(l&&l.value){let t=document.getElementById("DeletedStepIds");t||(t=document.createElement("input"),t.type="hidden",t.name="DeletedStepIds",t.id="DeletedStepIds",t.value="",(o=e==null?void 0:e.closest("form"))==null||o.appendChild(t)),t.value+=(t.value?",":"")+l.value}e==null||e.remove(),s(),i()})}),document.querySelectorAll(".deselect-all-btn").forEach(a=>{a.addEventListener("click",function(){const e=a.closest(".step-item"),l=e==null?void 0:e.querySelector('select.form-select[multiple][name^="Steps"]');l&&(Array.from(l.options).forEach(o=>o.selected=!1),i())})}),i()});document.addEventListener("change",function(s){s.target&&s.target.matches('select.form-select[multiple][name^="Steps"]')&&i()});function i(){const s=Array.from(document.querySelectorAll('select.form-select[multiple][name^="Steps"]')),c=document.getElementById("recommendation-options-template");if(!c)return;const a=new Set;s.forEach(e=>{Array.from(e.selectedOptions).forEach(l=>a.add(Number(l.value)))}),s.forEach(e=>{const l=Array.from(e.selectedOptions).map(n=>n.value),o=document.createElement("div");o.innerHTML=c.innerHTML;let t=Array.from(o.children);l.forEach(n=>{if(!t.some(d=>d.value===n)){let d=n;for(const f of s){const u=Array.from(f.options).find(v=>v.value===n);if(u){d=u.text;break}}const p=document.createElement("option");p.value=n,p.text=d,t.push(p)}});const m=t.filter(n=>!a.has(Number(n.value))||l.includes(n.value));e.innerHTML="",m.forEach(n=>{e.appendChild(n.cloneNode(!0))}),Array.from(e.options).forEach(n=>{l.includes(n.value)&&(n.selected=!0)})})}function b(){var l,o;const s=document.getElementById("steps");if(!s)return;const c=document.getElementById("recommendation-options-template"),a=c?c.innerHTML:"",e=document.createElement("div");e.className="step-item card mb-3 p-3 bg-light bg-opacity-10",e.innerHTML=`
        <div class="form-floating mb-3">
            <input type="text" name="Steps[${r}].Title" class="form-control" placeholder="Titel van de stap" required />
            <label>Titel van de stap</label>
        </div>
        <div class="form-floating mb-3">
            <textarea name="Steps[${r}].Description" class="form-control" placeholder="Beschrijving" required></textarea>
            <label>Beschrijving</label>
        </div>
        <div class="row g-2 mb-3">
            <div class="col">
                <div class="form-floating">
                    <input type="datetime-local" name="Steps[${r}].Period.StartDate" class="form-control" />
                    <label>Startdatum en tijd</label>
                </div>
            </div>
            <div class="col">
                <div class="form-floating">
                    <input type="datetime-local" name="Steps[${r}].Period.EndDate" class="form-control" />
                    <label>Einddatum en tijd</label>
                </div>
            </div>
        </div>
        <div class="mb-3">
            <label>Selecteer aanbevelingen</label>
            <button type="button" class="btn btn-secondary btn-sm deselect-all-btn mb-2 ms-2">Deselecteer alles</button>
            <select class="form-select" multiple name="Steps[${r}].Recommendations">
                ${a}
            </select>
        </div>
        <div class="mb-3">
            <label>Upload bestanden</label>
            <input type="file" name="Steps[${r}].UploadedFiles" multiple class="form-control" />
        </div>
        <button type="button" class="btn btn-danger btn-sm delete-step-btn mt-2">Verwijder stap</button>
    `,s.appendChild(e),(l=e.querySelector(".deselect-all-btn"))==null||l.addEventListener("click",function(){const t=e.querySelector('select.form-select[multiple][name^="Steps"]');t&&(Array.from(t.options).forEach(m=>m.selected=!1),i())}),(o=e.querySelector(".delete-step-btn"))==null||o.addEventListener("click",()=>{e.remove(),i()}),r++,i()}
//# sourceMappingURL=timeline.entry.js.map
