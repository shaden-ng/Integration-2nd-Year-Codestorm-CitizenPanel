import{d as i}from"./assets/recommendationRestclient-PylB8YpZ.js";let a=1;document.addEventListener("DOMContentLoaded",()=>{var n;(n=document.getElementById("addRecommendationButton"))==null||n.addEventListener("click",d),document.querySelectorAll(".delete-recommendation-btn").forEach(e=>{e.addEventListener("click",l)}),document.querySelectorAll('select[name*="SelectedVoteOptionType"]').forEach((e,t)=>{s(e,t)})});function d(){const n=document.getElementById("recommendations");if(!n)return;const e=document.createElement("div");e.className="recommendation-item card mb-3 p-3 bg-light bg-opacity-10",e.innerHTML=`
        <div class="form-floating mb-3">
            <input type="text" name="Recommendations[${a}].Title" class="form-control" placeholder="Vul je titel in" required />
            <label>Titel aanbeveling</label>
            <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${a}].Title" data-valmsg-replace="true"></span>
        </div>
        <div class="form-floating mb-3">
            <input type="text" name="Recommendations[${a}].Description" class="form-control" placeholder="Beschrijving" required />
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
                <input type="datetime-local" name="Recommendations[${a}].Period.StartDate" class="form-control" />
                <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${a}].Period.StartDate" data-valmsg-replace="true"></span>
            </div>
            <div class="col-md-6">
                <label class="form-label">Einddatum</label>
                <input type="datetime-local" name="Recommendations[${a}].Period.EndDate" class="form-control" />
                <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${a}].Period.EndDate" data-valmsg-replace="true"></span>
            </div>
        </div>
        <div class="mb-4">
            <div class="form-check form-switch">
                <input type="checkbox" name="Recommendations[${a}].IsPublic" class="form-check-input" value="true" />
                <label class="form-check-label">Publiek zichtbaar</label>
                <input type="hidden" name="Recommendations[${a}].IsPublic" value="false" />
            </div>
            <small class="text-muted">Publieke posts zijn zichtbaar voor alle panelleden</small>
        </div>
        <button type="button" class="btn btn-danger delete-recommendation-btn mt-2 d-flex justify-content-center align-items-center custom-btn-width">
            <i class="bi bi-trash me-1"></i> Verwijderen
        </button>
    `,n.appendChild(e);const t=e.querySelector(".delete-recommendation-btn");t==null||t.addEventListener("click",l),a++}function s(n,e){const t=document.getElementById(`majorityVoteOptions_${e}`),o=document.getElementById(`opinionVoteOptions_${e}`);n.value==="Majority"?(t.style.display="block",o.style.display="none"):n.value==="Opinion"?(t.style.display="none",o.style.display="block"):(t.style.display="none",o.style.display="none")}async function l(n){const e=n.currentTarget,t=e.closest(".recommendation-item");if(!t||!confirm("Weet je zeker dat je deze aanbeveling wilt verwijderen?"))return;t.remove();const o=e.getAttribute("data-recommendation-id");if(o)try{await i(parseInt(o,10))}catch{alert("Er is iets fout gegaan tijdens het verwijderen.")}}
//# sourceMappingURL=recommendation.entry.js.map
