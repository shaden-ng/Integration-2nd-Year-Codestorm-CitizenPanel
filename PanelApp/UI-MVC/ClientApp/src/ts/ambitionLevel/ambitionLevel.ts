declare var $: any;
interface ProcessPhaseTypeSelectListItem {
    Value: string;
    Text: string;  
}
function generatePhaseTypeOptions(processPhaseTypes: ProcessPhaseTypeSelectListItem[]): string {
    if (!processPhaseTypes || processPhaseTypes.length === 0) {
        console.warn("ambitionLevel.ts: processPhaseTypes is null, undefined, or empty.");
        return '<option value="">No types loaded</option>';
    }
    return processPhaseTypes.map(type => {
        return `<option value="${type.Value}">${type.Text}</option>`;
    }).join('');
}

function reparseFormValidation(container: HTMLElement): void {
    const form = container.closest('form');
    if (form && typeof $ !== 'undefined' && $.validator && $.validator.unobtrusive) {
        $.validator.unobtrusive.parse(form);
    }
}

function reindexPhaseDetails(container: HTMLElement): number {
    const items = container.querySelectorAll<HTMLElement>('.phase-detail-item');
    items.forEach((item, newIndex) => {
        const formElements = item.querySelectorAll<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>('input, select, textarea');
        formElements.forEach(element => {
            const oldName = element.getAttribute('name');
            const oldId = element.getAttribute('id');

            if (oldName) {
                const newElementName = oldName.replace(/PhaseDetails\[\d+\]/, `PhaseDetails[${newIndex}]`);
                element.setAttribute('name', newElementName);
                
                const validationSpan = item.querySelector<HTMLElement>(`span[data-valmsg-for="${oldName}"]`);
                if (validationSpan) {
                    validationSpan.setAttribute('data-valmsg-for', newElementName);
                }
            }

            if (oldId) {
                const newElementId = oldId.replace(/PhaseDetails_\d+__/, `PhaseDetails_${newIndex}__`);
                element.setAttribute('id', newElementId);
                
                const label = item.querySelector<HTMLLabelElement>(`label[for="${oldId}"]`);
                if (label) {
                    label.setAttribute('for', newElementId);
                }
            }
        });
        
        const titleElement = item.querySelector<HTMLElement>('.card-title');
        if (titleElement) {
            titleElement.textContent = `Fase ${newIndex + 1}`;
        }
    });
    return items.length;
}

function _initializeCreateAmbitionLevelForm(initialPhaseDetailCount: number, processPhaseTypes: ProcessPhaseTypeSelectListItem[]): void {
    console.log("ambitionLevel.ts: _initializeCreateAmbitionLevelForm called with initialCount:", initialPhaseDetailCount, "processPhaseTypes count:", processPhaseTypes.length); // Added log
    let phaseDetailIndex = initialPhaseDetailCount;
    const container = document.getElementById('phaseDetailsContainer');
    const addPhaseDetailButton = document.getElementById('addPhaseDetail');

    if (!container || !addPhaseDetailButton) {
        return;
    }

    addPhaseDetailButton.addEventListener('click', function () {
        const newItemHtml = `
            <div class="phase-detail-item card mb-3">
                <div class="card-body">
                    <h5 class="card-title">Nieuwe Fase</h5>
                    <div class="form-group mb-2">
                        <label class="control-label" for="PhaseDetails_${phaseDetailIndex}__ProcessPhaseTypeId">Procesfase Type</label>
                        <select name="PhaseDetails[${phaseDetailIndex}].ProcessPhaseTypeId" id="PhaseDetails_${phaseDetailIndex}__ProcessPhaseTypeId" class="form-select">
                            <option value="">-- Selecteer Type --</option>
                            ${generatePhaseTypeOptions(processPhaseTypes)}
                        </select>
                        <span class="text-danger" data-valmsg-for="PhaseDetails[${phaseDetailIndex}].ProcessPhaseTypeId"></span>
                    </div>
                    <div class="form-group mb-2">
                        <label class="control-label" for="PhaseDetails_${phaseDetailIndex}__Description">Description</label>
                        <textarea name="PhaseDetails[${phaseDetailIndex}].Description" id="PhaseDetails_${phaseDetailIndex}__Description" class="form-control" rows="2"></textarea>
                        <span class="text-danger" data-valmsg-for="PhaseDetails[${phaseDetailIndex}].Description"></span>
                    </div>
                    <div class="form-group mb-2">
                        <label class="control-label" for="PhaseDetails_${phaseDetailIndex}__EstimatedBudget">EstimatedBudget</label>
                        <input name="PhaseDetails[${phaseDetailIndex}].EstimatedBudget" id="PhaseDetails_${phaseDetailIndex}__EstimatedBudget" class="form-control" type="number" step="0.01" />
                        <span class="text-danger" data-valmsg-for="PhaseDetails[${phaseDetailIndex}].EstimatedBudget"></span>
                    </div>
                    <div class="form-group mb-2">
                        <label class="control-label" for="PhaseDetails_${phaseDetailIndex}__PlatformFeatureLinks">Platform Feature Links (JSON)</label>
                        <textarea name="PhaseDetails[${phaseDetailIndex}].PlatformFeatureLinks" id="PhaseDetails_${phaseDetailIndex}__PlatformFeatureLinks" class="form-control" rows="2">[]</textarea>
                        <span class="text-danger" data-valmsg-for="PhaseDetails[${phaseDetailIndex}].PlatformFeatureLinks"></span>
                    </div>
                    <button type="button" class="btn btn-danger btn-sm remove-phase-detail mt-2">Verwijder Fase</button>
                </div>
            </div>`;
        container.insertAdjacentHTML('beforeend', newItemHtml);
        phaseDetailIndex++;
        reparseFormValidation(container);
    });

    container.addEventListener('click', function (e) {
        const target = e.target as HTMLElement;
        if (target && target.classList.contains('remove-phase-detail')) {
            target.closest('.phase-detail-item')?.remove();
            phaseDetailIndex = reindexPhaseDetails(container);
            reparseFormValidation(container);
        }
    });
}

function _initializeEditAmbitionLevelForm(initialPhaseDetailCount: number, processPhaseTypes: ProcessPhaseTypeSelectListItem[]): void {
    let phaseDetailIndex = initialPhaseDetailCount;
    const container = document.getElementById('phaseDetailsContainer');
    const addPhaseDetailButton = document.getElementById('addPhaseDetail');

    if (!container || !addPhaseDetailButton) {
        return;
    }

    addPhaseDetailButton.addEventListener('click', function () {
        const newItemHtml = `
            <div class="phase-detail-item card mb-3">
                <div class="card-body">
                    <h5 class="card-title">Nieuwe Fase</h5>
                    <input type="hidden" name="PhaseDetails[${phaseDetailIndex}].Id" value="0" /> 
                    <div class="form-group mb-2">
                        <label class="control-label" for="PhaseDetails_${phaseDetailIndex}__ProcessPhaseTypeId">Procesfase Type</label>
                        <select name="PhaseDetails[${phaseDetailIndex}].ProcessPhaseTypeId" id="PhaseDetails_${phaseDetailIndex}__ProcessPhaseTypeId" class="form-select">
                            <option value="">-- Selecteer Type --</option>
                            ${generatePhaseTypeOptions(processPhaseTypes)}
                        </select>
                        <span class="text-danger" data-valmsg-for="PhaseDetails[${phaseDetailIndex}].ProcessPhaseTypeId"></span>
                    </div>
                    <div class="form-group mb-2">
                        <label class="control-label" for="PhaseDetails_${phaseDetailIndex}__Description">Description</label>
                        <textarea name="PhaseDetails[${phaseDetailIndex}].Description" id="PhaseDetails_${phaseDetailIndex}__Description" class="form-control" rows="2"></textarea>
                        <span class="text-danger" data-valmsg-for="PhaseDetails[${phaseDetailIndex}].Description"></span>
                    </div>
                    <div class="form-group mb-2">
                        <label class="control-label" for="PhaseDetails_${phaseDetailIndex}__EstimatedBudget">EstimatedBudget</label>
                        <input name="PhaseDetails[${phaseDetailIndex}].EstimatedBudget" id="PhaseDetails_${phaseDetailIndex}__EstimatedBudget" class="form-control" type="number" step="0.01" />
                        <span class="text-danger" data-valmsg-for="PhaseDetails[${phaseDetailIndex}].EstimatedBudget"></span>
                    </div>
                    <div class="form-group mb-2">
                        <label class="control-label" for="PhaseDetails_${phaseDetailIndex}__PlatformFeatureLinks">Platform Feature Links (JSON)</label>
                        <textarea name="PhaseDetails[${phaseDetailIndex}].PlatformFeatureLinks" id="PhaseDetails_${phaseDetailIndex}__PlatformFeatureLinks" class="form-control" rows="2">[]</textarea>
                        <span class="text-danger" data-valmsg-for="PhaseDetails[${phaseDetailIndex}].PlatformFeatureLinks"></span>
                    </div>
                    <button type="button" class="btn btn-danger btn-sm remove-phase-detail mt-2">Verwijder Fase</button>
                </div>
            </div>`;
        container.insertAdjacentHTML('beforeend', newItemHtml);
        phaseDetailIndex++;
        reparseFormValidation(container);
    });

    container.addEventListener('click', function (e) {
        const target = e.target as HTMLElement;
        if (target && target.classList.contains('remove-phase-detail')) {
            target.closest('.phase-detail-item')?.remove();
            phaseDetailIndex = reindexPhaseDetails(container);
            reparseFormValidation(container);
        }
    });
}
document.addEventListener('DOMContentLoaded', () => {
    const dataElement = document.getElementById('ambitionLevelData');
    
    if (!dataElement) {
        console.log('ambitionLevel.ts: #ambitionLevelData element not found. Assuming this page does not require ambition level form initialization. Skipping.');
        return; // Exit gracefully
    }
    
    console.log("ambitionLevel.ts: dataElement (#ambitionLevelData) found on page:", window.location.pathname, dataElement); 

    const pageType = dataElement.dataset.pageType as 'Create' | 'Edit';
    const initialCountStr = dataElement.dataset.initialCount;
    const processPhaseTypesJson = dataElement.dataset.processPhaseTypes;

    const initialCount = parseInt(initialCountStr || '0', 10);
    if (isNaN(initialCount)) {
        return;
    }

    if (pageType && processPhaseTypesJson) {
        try {
            const processPhaseTypes: ProcessPhaseTypeSelectListItem[] = JSON.parse(processPhaseTypesJson);

            if (pageType === 'Create') {
                _initializeCreateAmbitionLevelForm(initialCount, processPhaseTypes);
            } else if (pageType === 'Edit') {
                _initializeEditAmbitionLevelForm(initialCount, processPhaseTypes);
            } else {
                console.warn("ambitionLevel.ts: Unknown pageType:", pageType); // Added log
            }
        } catch (e) {
            console.error('ambitionLevel.ts: Failed to parse processPhaseTypes JSON from data attribute. JSON string (first 100 chars):', processPhaseTypesJson?.substring(0,100), 'Error:', e); // Enhanced log
        }
    }
});

export {};