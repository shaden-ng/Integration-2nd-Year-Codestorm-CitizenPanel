import{t as i,s}from"./assets/contentUtils-D6nJF0AQ.js";let o=0;document.addEventListener("DOMContentLoaded",()=>{const e=document.getElementById("contentContainer"),t=document.getElementById("addContentBtn");e.appendChild(l(o)),o++,t.addEventListener("click",()=>{e.appendChild(l(o)),o++})});function l(e){const t=document.createElement("div");return t.classList.add("mb-3","border","p-3","rounded","content-block"),t.innerHTML=`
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
    `,a(t),t}function a(e){const t=e.querySelector(".content-type-select"),n={textSection:e.querySelector(".text-section"),imageSection:e.querySelector(".image-section"),videoSection:e.querySelector(".video-section"),documentSection:e.querySelector(".document-section")};i("TEXT",n),s(t,n)}var c;(c=document.getElementById("contentContainer"))==null||c.addEventListener("click",e=>{const t=e.target;if(t.classList.contains("remove-content")){const n=t.closest(".content-block");n==null||n.remove()}});
//# sourceMappingURL=addPanelPageContent.entry.js.map
