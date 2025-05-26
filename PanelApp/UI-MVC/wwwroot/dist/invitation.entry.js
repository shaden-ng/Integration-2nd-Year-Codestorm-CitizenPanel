async function i(){var t;const a=(t=document.getElementById("panelId"))==null?void 0:t.value,n=document.getElementById("characteristicsList"),c=`
            <label for="KnownCharacteristic" class="form-label">Voor welke Bekende Criteria?</label>
            <div>
                <select name="KnownCharacteristic" id="KnownCharacteristic" class="form-select" required>
                    <option value="" disabled selected>Maak een keuze</option>
                    ${(await(await fetch(`/api/invitations/${a}/CitizenCharacteristics`,{method:"GET",headers:{Accept:"application/json","Content-Type":"application/json"}})).json()).map(e=>`<option value="${e.characteristicValue}">${e.characteristicKey} : ${e.characteristicValue}</option>`).join("")}
                </select>
                <span class="text-danger small"></span>
            </div>
        `;n.insertAdjacentHTML("beforeend",c)}document.addEventListener("DOMContentLoaded",i);
//# sourceMappingURL=invitation.entry.js.map
