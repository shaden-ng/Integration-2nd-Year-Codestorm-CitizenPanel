interface Characteristic {
    characteristicKey: string;
    characteristicValue: string;
}

async function showAllCharacteristics(): void {
    const panelIdInput = document.getElementById('panelId') as HTMLInputElement | null;
    const panelId: number = parseInt(panelIdInput.value);
    const container: HTMLElement = document.getElementById("characteristicsList");

    const response: Response = await fetch(`/api/invitations/${panelId}/CitizenCharacteristics`, {
        method: 'GET',
        headers: {
            Accept: 'application/json',
            'Content-Type': 'application/json',
        },
    });

    const characteristics: Characteristic[] = await response.json();

    if (characteristics.length>0){

        const selectHtml = `
            <div class="mb-4">
                <label for="KnownCharacteristic" class="form-label fw-semibold text-primary">
                    Voor welke Bekende Criteria?
                </label>
                <select name="KnownCharacteristic" id="KnownCharacteristic" class="form-select" required>
                    <option value="" disabled selected>Maak een keuze</option>
                    ${characteristics.map((char) =>
            `<option value="${char.characteristicValue}">
                            ${char.characteristicKey} : ${char.characteristicValue}
                         </option>`
        ).join('')}
                </select>
                <span class="text-danger small"></span>
            </div>
        `;

        container.insertAdjacentHTML("beforeend", selectHtml);
    }
}

document.addEventListener('DOMContentLoaded', showAllCharacteristics)
