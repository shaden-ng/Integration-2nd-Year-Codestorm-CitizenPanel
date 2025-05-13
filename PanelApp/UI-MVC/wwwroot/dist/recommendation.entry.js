let e=1;document.addEventListener("DOMContentLoaded",()=>{var t;(t=document.getElementById("addRecommendationButton"))==null||t.addEventListener("click",i);const a=document.querySelector('select[name="Recommendations[0].SelectedVoteOptionType"]');a&&l(a,0)});function i(){const a=document.getElementById("recommendations");if(!a)return;const t=document.createElement("div");t.className="recommendation-item card mb-3 p-3 bg-light bg-opacity-10",t.innerHTML=`
<div id="recommendations">
    <div class="form-floating mb-3">
        <input type="text" name="Recommendations[${e}].Title" class="form-control"
               placeholder="Vul je titel in" required />
        <label>Titel aanbeveling</label>
            <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${e}].Title" data-valmsg-replace="true"></span>
    </div>

    <div class="form-floating mb-3">
        <input type="text" name="Recommendations[${e}].Description" class="form-control"
               placeholder="Beschrijving" required />
        <label>Beschrijving</label>
            <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${e}].Description" data-valmsg-replace="true"></span>
    </div>

    <div class="form-floating mb-3">
        <select name="Recommendations[${e}].SelectedVoteOptionType" class="form-control">
            <option value="Majority">Meerderheid (Voor/Tegen)</option>
            <option value="Opinion">Mening (Eens/Oneens/Neutraal)</option>
        </select>
        <label>Type stemoptie</label>
    </div>
   <div class="form-floating mb-3">
            <div class="col-md-6">
                <label class="form-label">Startdatum</label>
                <input type="date" name="Recommendations[${e}].Period.StartDate" class="form-control"/>
                    <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${e}].Period.StartDate" data-valmsg-replace="true"></span>
            </div>
            <div class="col-md-6">
                <label class="form-label">Einddatum</label>
                <input type="date" name="Recommendations[${e}].Period.EndDate" class="form-control"/>
                    <span class="text-danger field-validation-valid" data-valmsg-for="Recommendations[${e}].Period.EndDate" data-valmsg-replace="true"></span>
            </div>
        </div>
   </div>
    `,a.appendChild(t),e++}function l(a,t){const n=document.getElementById(`majorityVoteOptions_${t}`),o=document.getElementById(`opinionVoteOptions_${t}`);a.value==="Majority"?(n&&(n.style.display="block"),o&&(o.style.display="none")):a.value==="Opinion"?(n&&(n.style.display="none"),o&&(o.style.display="block")):(n&&(n.style.display="none"),o&&(o.style.display="none"))}
//# sourceMappingURL=recommendation.entry.js.map
