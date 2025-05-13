let a=1;document.addEventListener("DOMContentLoaded",()=>{var t;(t=document.getElementById("addRecommendationButton"))==null||t.addEventListener("click",s);const n=document.querySelector('select[name="Recommendations[0].SelectedVoteOptionType"]');n&&d(n,0),document.querySelectorAll(".delete-recommendation-btn").forEach(e=>{e.addEventListener("click",l)})});function s(){const n=document.getElementById("recommendations");if(!n)return;const t=document.createElement("div");t.className="recommendation-item card mb-3 p-3 bg-light bg-opacity-10",t.innerHTML=`
        <div class="form-floating mb-3">
            <input type="text" name="Recommendations[${a}].Title" class="form-control"
                   placeholder="Vul je titel in" required />
            <label>Titel aanbeveling</label>
            <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${a}].Title" data-valmsg-replace="true"></span>
        </div>

        <div class="form-floating mb-3">
            <input type="text" name="Recommendations[${a}].Description" class="form-control"
                   placeholder="Beschrijving" required />
            <label>Beschrijving</label>
            <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${a}].Description" data-valmsg-replace="true"></span>
        </div>

        <div class="form-floating mb-3">
            <select name="Recommendations[${a}].SelectedVoteOptionType" class="form-control">
                <option value="Majority">Meerderheid (Voor/Tegen)</option>
                <option value="Opinion">Mening (Eens/Oneens/Neutraal)</option>
            </select>
            <label class="form-label">Type stemoptie</label>  
        </div>

        <div class="form-floating mb-3">
            <div class="col-md-6">
                <label class="form-label">Startdatum</label>
                <input type="date" name="Recommendations[${a}].Period.StartDate" class="form-control"/>
                <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${a}].Period.StartDate" data-valmsg-replace="true"></span>
            </div>
            <div class="col-md-6">
                <label class="form-label">Einddatum</label>
                <input type="date" name="Recommendations[${a}].Period.EndDate" class="form-control"/>
                <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${a}].Period.EndDate" data-valmsg-replace="true"></span>
            </div>
        </div>
        
    <div class="mb-4">
        <div class="form-check form-switch">
        <input id="isPublic" class="form-check-input" type="checkbox"/>
        <label for="isPublic" class="form-check-label">Publiek zichtbaar</label>
    </div>
        <small class="text-muted">Publieke posts zijn zichtbaar voor alle panelleden</small>
    </div>

    <button type="button" class="btn btn-danger delete-recommendation-btn mt-2 d-flex justify-content-center align-items-center custom-btn-width">
        <i class="bi bi-trash me-1"></i> Verwijderen
    </button>
    `,n.appendChild(t);const e=t.querySelector(".delete-recommendation-btn");e==null||e.addEventListener("click",l),a++}function d(n,t){const e=document.getElementById(`majorityVoteOptions_${t}`),i=document.getElementById(`opinionVoteOptions_${t}`);n.value==="Majority"?(e&&(e.style.display="block"),i&&(i.style.display="none")):n.value==="Opinion"?(e&&(e.style.display="none"),i&&(i.style.display="block")):(e&&(e.style.display="none"),i&&(i.style.display="none"))}async function l(n){const t=n.currentTarget,e=t.closest(".recommendation-item");if(!(!e||!confirm("Weet je zeker dat je deze aanbeveling wilt verwijderen?")))try{e.remove();const o=t.getAttribute("data-recommendation-id");o&&((await fetch(`/PanelPage/DeleteRecommendation/${o}`,{method:"DELETE"})).ok||alert("Verwijderen mislukt. Herlaad de pagina en probeer opnieuw."))}catch(o){console.error("Verwijderfout:",o),alert("Er is iets fout gegaan tijdens het verwijderen.")}}
//# sourceMappingURL=recommendation.entry.js.map
