async function r(){const a=new URLSearchParams(window.location.search).get("panelId"),s=document.getElementById("unknownCharacteristicsList"),c=await(await fetch(`/api/invitations/${a}/UnknownCitizenCharacteristics`,{method:"GET",headers:{Accept:"application/json","Content-Type":"application/json"}})).json(),t={};c.forEach(e=>{t[e.characteristicKey]||(t[e.characteristicKey]=[]),t[e.characteristicKey].includes(e.characteristicValue)||t[e.characteristicKey].push(e.characteristicValue)});for(const[e,i]of Object.entries(t)){const o=`
    <div class="col-md-6 mb-3">
        <div class="border p-3 rounded bg-white shadow-sm">
            <label for="${e}" class="form-label fw-bold">${e}</label>
            <select name="UnknownCharacteristics[${e}]" id="${e}" class="form-select" required>
                <option value="" disabled selected>Maak een keuze</option>
                ${i.map(n=>`<option value="${n}">${n}</option>`).join("")}
            </select>
        </div>
    </div>
`;s.insertAdjacentHTML("beforeend",o)}}document.addEventListener("DOMContentLoaded",r);
//# sourceMappingURL=acceptedByUser.entry.js.map
