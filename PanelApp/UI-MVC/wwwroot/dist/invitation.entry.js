async function r(e){const t=await fetch(`/api/invitations/${e}/CitizenCharacteristics`,{method:"GET",headers:{Accept:"application/json","Content-Type":"application/json"}});if(!t.ok)throw new Error("Failed to fetch characteristics");return await t.json()}const o={getCharacteristics:r};async function s(){const e=document.getElementById("panelId");if(!e){console.error("Panel ID input not found");return}const t=e.value,a=document.getElementById("characteristicsList");if(!a){console.error("Container for characteristics not found");return}try{const i=`
            <label for="KnownCharacteristic" class="form-label">Voor welke Bekende Criteria?</label>
            <div>
                <select name="KnownCharacteristic" id="KnownCharacteristic" class="form-select" required>
                    <option value="" disabled selected>Maak een keuze</option>
                    ${(await o.getCharacteristics(t)).map(n=>`<option value="${n.characteristicValue}">${n.characteristicKey}: ${n.characteristicValue}</option>`).join("")}
                </select>
                <span class="text-danger small"></span>
            </div>
        `;a.insertAdjacentHTML("beforeend",i)}catch(c){console.error("Error fetching characteristics:",c)}}document.addEventListener("DOMContentLoaded",()=>{s()});
//# sourceMappingURL=invitation.entry.js.map
