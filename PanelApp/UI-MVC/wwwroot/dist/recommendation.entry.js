let n=1;document.addEventListener("DOMContentLoaded",()=>{var t;(t=document.getElementById("addRecommendationButton"))==null||t.addEventListener("click",s);const a=document.querySelector('select[name="Recommendations[0].SelectedVoteOptionType"]');a&&d(a,0),document.querySelectorAll(".delete-recommendation-btn").forEach(e=>{e.addEventListener("click",l)})});function s(){const a=document.getElementById("recommendations");if(!a)return;const t=document.createElement("div");t.className="recommendation-item card mb-3 p-3 bg-light bg-opacity-10",t.innerHTML=`
        <div class="form-floating mb-3">
            <input type="text" name="Recommendations[${n}].Title" class="form-control" placeholder="Vul je titel in" required />
            <label>Titel aanbeveling</label>
            <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${n}].Title" data-valmsg-replace="true"></span>
        </div>
        <div class="form-floating mb-3">
            <input type="text" name="Recommendations[${n}].Description" class="form-control" placeholder="Beschrijving" required />
            <label>Beschrijving</label>
            <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${n}].Description" data-valmsg-replace="true"></span>
        </div>
        <div class="form-floating mb-3">
            <select name="Recommendations[${n}].SelectedVoteOptionType" class="form-control">
                <option value="Majority">Meerderheid (Voor/Tegen)</option>
                <option value="Opinion">Mening (Eens/Oneens/Neutraal)</option>
            </select>
            <label class="form-label">Type stemoptie</label>
        </div>
        <div class="form-floating mb-3">
            <div class="col-md-6">
                <label class="form-label">Startdatum</label>
                <input type="datetime-local" name="Recommendations[${n}].Period.StartDate" class="form-control" />
                <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${n}].Period.StartDate" data-valmsg-replace="true"></span>
            </div>
            <div class="col-md-6">
                <label class="form-label">Einddatum</label>
                <input type="datetime-local" name="Recommendations[${n}].Period.EndDate" class="form-control" />
                <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${n}].Period.EndDate" data-valmsg-replace="true"></span>
            </div>
        </div>
        <div class="mb-4">
            <div class="form-check form-switch">
                <input type="checkbox" name="Recommendations[${n}].IsPublic" class="form-check-input" value="true" />
                <label class="form-check-label">Publiek zichtbaar</label>
                <input type="hidden" name="Recommendations[${n}].IsPublic" value="false" />
            </div>
            <small class="text-muted">Publieke posts zijn zichtbaar voor alle panelleden</small>
        </div>
        <button type="button" class="btn btn-danger delete-recommendation-btn mt-2 d-flex justify-content-center align-items-center custom-btn-width">
            <i class="bi bi-trash me-1"></i> Verwijderen
        </button>
    `,a.appendChild(t);const e=t.querySelector(".delete-recommendation-btn");e==null||e.addEventListener("click",l),n++}function d(a,t){const e=document.getElementById(`majorityVoteOptions_${t}`),o=document.getElementById(`opinionVoteOptions_${t}`);a.value==="Majority"?(e&&(e.style.display="block"),o&&(o.style.display="none")):a.value==="Opinion"?(e&&(e.style.display="none"),o&&(o.style.display="block")):(e&&(e.style.display="none"),o&&(o.style.display="none"))}async function l(a){const t=a.currentTarget,e=t.closest(".recommendation-item");if(!(!e||!confirm("Weet je zeker dat je deze aanbeveling wilt verwijderen?")))try{e.remove();const i=t.getAttribute("data-recommendation-id");i&&((await fetch(`/PanelPage/DeleteRecommendation/${i}`,{method:"DELETE"})).ok||alert("Verwijderen mislukt. Herlaad de pagina en probeer opnieuw."))}catch(i){console.error("Verwijderfout:",i),alert("Er is iets fout gegaan tijdens het verwijderen.")}}
//# sourceMappingURL=recommendation.entry.js.map
