async function i(n){const e=await fetch(`/api/invitations/${n}/UnknownCitizenCharacteristics`,{method:"GET",headers:{Accept:"application/json","Content-Type":"application/json"}});if(!e.ok)throw new Error(`Error fetching characteristics: ${e.statusText}`);return await e.json()}async function o(){const e=new URLSearchParams(window.location.search).get("panelId");if(!e){console.error("Missing panelId in query parameters");return}const t=document.getElementById("unknownCharacteristicsList");if(!t){console.error("Container element not found");return}try{const r=await i(e),c=s(r);l(c,t)}catch(r){console.error("Failed to load unknown characteristics:",r)}}function s(n){const e={};return n.forEach(t=>{e[t.characteristicKey]||(e[t.characteristicKey]=[]),e[t.characteristicKey].includes(t.characteristicValue)||e[t.characteristicKey].push(t.characteristicValue)}),e}function l(n,e){for(const[t,r]of Object.entries(n)){const c=`
      <div class="col-md-6 mb-3">
        <div class="border p-3 rounded bg-white shadow-sm">
          <label for="${t}" class="form-label fw-bold">${t}</label>
          <select name="UnknownCharacteristics[${t}]" id="${t}" class="form-select" required>
            <option value="" disabled selected>Maak een keuze</option>
            ${r.map(a=>`<option value="${a}">${a}</option>`).join("")}
          </select>
        </div>
      </div>
    `;e.insertAdjacentHTML("beforeend",c)}}document.addEventListener("DOMContentLoaded",o);
//# sourceMappingURL=acceptedByUser.entry.js.map
