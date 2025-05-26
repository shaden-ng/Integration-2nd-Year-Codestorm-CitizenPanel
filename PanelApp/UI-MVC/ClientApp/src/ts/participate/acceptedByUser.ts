async function showAllUnknownCharacteristics() {
    const urlParams = new URLSearchParams(window.location.search);
    const panelId = urlParams.get("panelId");
    //
    // const urlPath = window.location.pathname;
    // const segments = urlPath.split('/');
    // const invitationId = segments[segments.length - 1];  // "13"    

    const unknownCharacteristicsContainer = document.getElementById("unknownCharacteristicsList")!

    const response = await fetch(`/api/invitations/${panelId}/UnknownCitizenCharacteristics`, {
        method: 'GET',
        headers: {
            Accept: 'application/json',
            'Content-Type': 'application/json',
        },
    });

    const characteristics = await response.json();
    const grouped: Record<string, string[]> = {};

    characteristics.forEach((char: any) => {
        if (!grouped[char.characteristicKey]) {
            grouped[char.characteristicKey] = [];
        }
        if (!grouped[char.characteristicKey].includes(char.characteristicValue)) {
            grouped[char.characteristicKey].push(char.characteristicValue);
        }
    });

    // Build the form fields
    for (const [key, values] of Object.entries(grouped)) {
        const selectHtml = `
    <div class="col-md-6 mb-3">
        <div class="border p-3 rounded bg-white shadow-sm">
            <label for="${key}" class="form-label fw-bold">${key}</label>
            <select name="UnknownCharacteristics[${key}]" id="${key}" class="form-select" required>
                <option value="" disabled selected>Maak een keuze</option>
                ${values.map(val => `<option value="${val}">${val}</option>`).join('')}
            </select>
        </div>
    </div>
`;
        unknownCharacteristicsContainer.insertAdjacentHTML("beforeend", selectHtml);
    }
}


document.addEventListener('DOMContentLoaded', showAllUnknownCharacteristics)