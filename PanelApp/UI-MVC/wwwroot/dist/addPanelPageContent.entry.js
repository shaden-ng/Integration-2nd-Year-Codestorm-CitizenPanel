let n=0;document.addEventListener("DOMContentLoaded",()=>{const e=document.getElementById("contentContainer"),t=document.getElementById("addContentBtn");e.appendChild(a(n)),n++,t.addEventListener("click",()=>{e.appendChild(a(n)),n++})});function a(e){const t=document.createElement("div");return t.classList.add("mb-3","border","p-3","rounded","content-block"),t.innerHTML=`
        <label>Type</label>
        <select name="Contents[${e}].Type" class="form-select mb-2 content-type-select">
            <option value="TEXT">Tekst</option>
            <option value="IMAGE">Afbeelding</option>
            <option value="VIDEO">Video</option>
            <option value="DOCUMENT">Document</option>
        </select>

        <div class="text-section">
            <label>Tekst</label>
            <textarea name="Contents[${e}].Data" class="form-control"></textarea>
        </div>

        <div class="image-section d-none">
            <label>Afbeelding uploaden</label>
            <input type="file" name="Contents[${e}].File" accept="image/*" class="form-control" />
        </div>

        <div class="video-section d-none">
            <label>Video uploaden</label>
            <input type="file" name="Contents[${e}].File" accept="video/mp4" class="form-control" />
        </div>

        <div class="document-section d-none">
            <label>Document uploaden</label>
            <input type="file" name="Contents[${e}].File" accept=".pdf,.doc,.docx,.txt" class="form-control" />
        </div>
        
       <div class="mb-3">
            <label>Zichtbaarheid</label>
            <select name="Contents[${e}].Visibility" class="form-select">
                <option value="0">Alleen panelleden</option>
                <option value="1">Alleen planningsgroep</option>
                <option value="2">Iedereen (publiek)</option>
            </select>
        </div>

        <button type="button" class="btn btn-danger btn-sm mt-2 remove-content">Verwijder</button>
    `,d(t),t}function d(e){const t=e.querySelector(".content-type-select"),o=e.querySelector(".text-section"),l=e.querySelector(".image-section"),c=e.querySelector(".video-section"),s=e.querySelector(".document-section");t.addEventListener("change",()=>{o.classList.add("d-none"),l.classList.add("d-none"),c.classList.add("d-none"),s.classList.add("d-none"),t.value==="TEXT"?o.classList.remove("d-none"):t.value==="IMAGE"?l.classList.remove("d-none"):t.value==="VIDEO"?c.classList.remove("d-none"):t.value==="DOCUMENT"&&s.classList.remove("d-none")})}var i;(i=document.getElementById("contentContainer"))==null||i.addEventListener("click",e=>{if(e.target.classList.contains("remove-content")){const t=e.target.closest(".content-block");t&&t.remove()}});
//# sourceMappingURL=addPanelPageContent.entry.js.map
