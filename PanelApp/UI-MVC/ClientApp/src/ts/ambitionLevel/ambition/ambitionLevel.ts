import { generatePhaseTypeOptions, reindexPhaseDetails, reparseFormValidation,} from "../utils/ambitionLevelUtils";

import type { ProcessPhaseTypeSelectListItem } from "../types/ambitionLevelTypes";

let phaseDetailIndex = 0;

function createPhaseDetailItem(index: number, processPhaseTypes: ProcessPhaseTypeSelectListItem[], includeIdInput = false): string {
    const idInput = includeIdInput ? `<input type="hidden" name="PhaseDetails[${index}].Id" value="0" />` : '';
    return `
    <div class="phase-detail-item card mb-3">
      <div class="card-body">
        <h5 class="card-title">Nieuwe Fase</h5>
        ${idInput}
        <div class="form-group mb-2">
          <label class="control-label" for="PhaseDetails_${index}__ProcessPhaseTypeId">Procesfase Type</label>
          <select name="PhaseDetails[${index}].ProcessPhaseTypeId" id="PhaseDetails_${index}__ProcessPhaseTypeId" class="form-select">
            <option value="">-- Selecteer Type --</option>
            ${generatePhaseTypeOptions(processPhaseTypes)}
          </select>
          <span class="text-danger" data-valmsg-for="PhaseDetails[${index}].ProcessPhaseTypeId"></span>
        </div>
        <div class="form-group mb-2">
          <label class="control-label" for="PhaseDetails_${index}__Description">Omschrijving</label>
          <textarea name="PhaseDetails[${index}].Description" id="PhaseDetails_${index}__Description" class="form-control" rows="2"></textarea>
          <span class="text-danger" data-valmsg-for="PhaseDetails[${index}].Description"></span>
        </div>
        <div class="form-group mb-2">
          <label class="control-label" for="PhaseDetails_${index}__EstimatedBudget">Geschatte Begroting</label>
          <input name="PhaseDetails[${index}].EstimatedBudget" id="PhaseDetails_${index}__EstimatedBudget" class="form-control" type="number" step="0.01" />
          <span class="text-danger" data-valmsg-for="PhaseDetails[${index}].EstimatedBudget"></span>
        </div>
        <div class="form-group mb-2">
          <label class="control-label" for="PhaseDetails_${index}__PlatformFeatureLinks">Platformkenmerk Links (JSON)</label>
          <textarea name="PhaseDetails[${index}].PlatformFeatureLinks" id="PhaseDetails_${index}__PlatformFeatureLinks" class="form-control" rows="2">[]</textarea>
          <span class="text-danger" data-valmsg-for="PhaseDetails[${index}].PlatformFeatureLinks"></span>
        </div>
        <button type="button" class="btn btn-danger btn-sm remove-phase-detail mt-2">Verwijder Fase</button>
      </div>
    </div>`;
}

function initializeAmbitionLevelForm(
    container: HTMLElement,
    addPhaseDetailButton: HTMLElement,
    initialCount: number,
    processPhaseTypes: ProcessPhaseTypeSelectListItem[],
    includeIdInput = false
): void {
    phaseDetailIndex = initialCount;

    addPhaseDetailButton.addEventListener("click", function () {
        const newItemHtml = createPhaseDetailItem(phaseDetailIndex, processPhaseTypes, includeIdInput);
        container.insertAdjacentHTML("beforeend", newItemHtml);
        phaseDetailIndex++;
        reparseFormValidation(container);
    });

    container.addEventListener("click", function (e) {
        const target = e.target as HTMLElement;
        if (target.classList.contains("remove-phase-detail")) {
            target.closest(".phase-detail-item")?.remove();
            phaseDetailIndex = reindexPhaseDetails(container);
            reparseFormValidation(container);
        }
    });
}

document.addEventListener("DOMContentLoaded", () => {
    const dataElement = document.getElementById("ambitionLevelData");
    if (!dataElement) {
        console.log("ambitionLevel.ts: #ambitionLevelData niet gevonden. Geen initialisatie uitgevoerd.");
        return;
    }

    const pageType = dataElement.dataset.pageType as "Create" | "Edit";
    const initialCountStr = dataElement.dataset.initialCount ?? "0";
    const initialCount = parseInt(initialCountStr, 10);
    const processPhaseTypesJson = dataElement.dataset.processPhaseTypes;

    try {
        const processPhaseTypes: ProcessPhaseTypeSelectListItem[] = JSON.parse(processPhaseTypesJson!);

        const container = document.getElementById("phaseDetailsContainer");
        const addPhaseDetailButton = document.getElementById("addPhaseDetail");

        if (!container || !addPhaseDetailButton) {
            console.warn("ambitionLevel.ts: Container of knop niet gevonden.");
            return;
        }

        if (pageType === "Create") {
            initializeAmbitionLevelForm(container, addPhaseDetailButton, initialCount, processPhaseTypes, false);
        } else if (pageType === "Edit") {
            initializeAmbitionLevelForm(container, addPhaseDetailButton, initialCount, processPhaseTypes, true);
        } else {
            console.warn("Onbekende paginatype:", pageType);
        }
    } catch (e) {
        console.error("Kon fase typen niet parsen:", e);
    }
});