async function showAllCharacteristics(): void {
    const panelId = (document.getElementById('panelId') as HTMLInputElement)?.value;
    const container = document.getElementById("characteristicsList")!;

    const response = await fetch(`/api/invitations/${panelId}/CitizenCharacteristics`, {
        method: 'GET',
        headers: {
            Accept: 'application/json',
            'Content-Type': 'application/json',
        },
    });

    const characteristics = await response.json();

    const selectHtml = `
            <label for="KnownCharacteristic" class="form-label">Voor welke Bekende Criteria?</label>
            <div>
                <select name="KnownCharacteristic" id="KnownCharacteristic" class="form-select" required>
                    <option value="" disabled selected>Maak een keuze</option>
                    ${characteristics.map((char: any) =>
        `<option value="${char.characteristicValue}">${char.characteristicKey} : ${char.characteristicValue}</option>`
    ).join('')}
                </select>
                <span class="text-danger small"></span>
            </div>
        `;

    container.insertAdjacentHTML("beforeend", selectHtml);
}

document.addEventListener('DOMContentLoaded', showAllCharacteristics)
