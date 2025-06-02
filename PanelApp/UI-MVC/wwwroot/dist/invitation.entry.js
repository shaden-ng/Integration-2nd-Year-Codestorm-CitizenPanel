async function r(e){const t=await fetch(`/api/invitations/${e}/CitizenCharacteristics`,{method:"GET",headers:{Accept:"application/json","Content-Type":"application/json"}});if(!t.ok)throw new Error("Failed to fetch characteristics");return await t.json()}const o={getCharacteristics:r};async function s(){const e=document.getElementById("panelId");if(!e){console.error("Panel ID input not found");return}const t=e.value,c=document.getElementById("characteristicsList");if(!c){console.error("Container for characteristics not found");return}try{const n=await o.getCharacteristics(t);if(n.length>0){const i=`
            <label for="KnownCharacteristic" class="form-label">Voor welke Bekende Criteria?</label>
            <div>
                <select name="KnownCharacteristic" id="KnownCharacteristic" class="form-select" required>
                    <option value="" disabled selected>Maak een keuze</option>
                    ${n.map(a=>`<option value="${a.characteristicValue}">${a.characteristicKey}: ${a.characteristicValue}</option>`).join("")}
                </select>
                <span class="text-danger small"></span>
            </div>
        `;c.insertAdjacentHTML("beforeend",i)}}catch(n){console.error("Error fetching characteristics:",n)}}document.addEventListener("DOMContentLoaded",()=>{s()});
//# sourceMappingURL=invitation.entry.js.map
