import restClient from '../restclient/panelInvitationRestclient';
import { Characteristic } from '../types/characteristicTypes';

async function showAllCharacteristics(): Promise<void> {
    const panelInput = document.getElementById('panelId') as HTMLInputElement | null;

    if (!panelInput) {
        console.error("Panel ID input not found");
        return;
    }

    const panelId = panelInput.value;
    const container = document.getElementById('characteristicsList');

    if (!container) {
        console.error("Container for characteristics not found");
        return;
    }

    try {
        const characteristics = await restClient.getCharacteristics(panelId);
        if (characteristics.length>0){
            const optionsHtml = characteristics
                .map(
                    (char: Characteristic) =>
                        `<option value="${char.characteristicValue}">${char.characteristicKey}: ${char.characteristicValue}</option>`
                )
                .join('');

            const selectHtml = `
            <label for="KnownCharacteristic" class="form-label">Voor welke Bekende Criteria?</label>
            <div>
                <select name="KnownCharacteristic" id="KnownCharacteristic" class="form-select" required>
                    <option value="" disabled selected>Maak een keuze</option>
                    ${optionsHtml}
                </select>
                <span class="text-danger small"></span>
            </div>
        `;

            container.insertAdjacentHTML('beforeend', selectHtml);
        }
        }
         catch (error) {
        console.error('Error fetching characteristics:', error);
    }
}

document.addEventListener('DOMContentLoaded', () => {
    void showAllCharacteristics(); 
});