async function c(){const t=document.getElementById("panelId"),a=parseInt(t.value),n=document.getElementById("characteristicsList"),s=`
            <div class="mb-4">
                <label for="KnownCharacteristic" class="form-label fw-semibold text-primary">
                    Voor welke Bekende Criteria?
                </label>
                <select name="KnownCharacteristic" id="KnownCharacteristic" class="form-select" required>
                    <option value="" disabled selected>Maak een keuze</option>
                    ${(await(await fetch(`/api/invitations/${a}/CitizenCharacteristics`,{method:"GET",headers:{Accept:"application/json","Content-Type":"application/json"}})).json()).map(e=>`<option value="${e.characteristicValue}">
                            ${e.characteristicKey} : ${e.characteristicValue}
                         </option>`).join("")}
                </select>
                <span class="text-danger small"></span>
            </div>
        `;n.insertAdjacentHTML("beforeend",s)}document.addEventListener("DOMContentLoaded",c);
//# sourceMappingURL=invitation.entry.js.map
