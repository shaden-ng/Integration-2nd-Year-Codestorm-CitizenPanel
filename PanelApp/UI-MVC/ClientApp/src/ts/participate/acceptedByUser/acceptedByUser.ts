import { fetchUnknownCharacteristics } from '../restclient/participateRestclient';
import { UnknownCharacteristic } from '../types/participateTypes';

async function showAllUnknownCharacteristics(): Promise<void> {
    const urlParams = new URLSearchParams(window.location.search);
    const panelId = urlParams.get("panelId");

    if (!panelId) {
        console.error("Missing panelId in query parameters");
        return;
    }

    const container = document.getElementById("unknownCharacteristicsList");

    if (!container) {
        console.error("Container element not found");
        return;
    }

    try {
        const characteristics = await fetchUnknownCharacteristics(panelId);
        
        const grouped = groupCharacteristicsByKey(characteristics);
        
        buildAndAppendSelectElements(grouped, container);
    } catch (error) {
        console.error("Failed to load unknown characteristics:", error);
    }
}

function groupCharacteristicsByKey(
    characteristics: UnknownCharacteristic[]
): Record<string, string[]> {
    const grouped: Record<string, string[]> = {};

    characteristics.forEach((char) => {
        if (!grouped[char.characteristicKey]) {
            grouped[char.characteristicKey] = [];
        }
        if (!grouped[char.characteristicKey].includes(char.characteristicValue)) {
            grouped[char.characteristicKey].push(char.characteristicValue);
        }
    });

    return grouped;
}

function buildAndAppendSelectElements(
    grouped: Record<string, string[]>,
    container: HTMLElement
): void {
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
        container.insertAdjacentHTML("beforeend", selectHtml);
    }
}

document.addEventListener('DOMContentLoaded', showAllUnknownCharacteristics);