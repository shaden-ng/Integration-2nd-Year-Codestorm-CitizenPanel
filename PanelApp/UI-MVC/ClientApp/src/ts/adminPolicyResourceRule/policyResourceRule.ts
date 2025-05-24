// interface AnswerOption {
//     value: string;
//     description: string;
// }
//
// interface Question {
//     id: number;
//     description: string;
//     options: AnswerOption[];
// }
//
// // Global variables
// let questions: Question[] = [];
// let conditionIndex: number = 0;
//
// function initialize(): void {
//     console.log("Initializing policy resource rule script...");
//     loadQuestions();
//     setupEventHandlers();
//     initializeExistingElements();
// }
//
// // Also update the loadQuestions function to log the actual structure
// function loadQuestions(): void {
//     const questionsDataElement = document.getElementById('all-questions-data');
//
//     if (!questionsDataElement || !questionsDataElement.textContent) {
//         console.error("Questions data element not found or empty");
//
//         // Create element if it doesn't exist - this helps with debugging
//         if (!questionsDataElement) {
//             const scriptEl = document.createElement('script');
//             scriptEl.id = 'all-questions-data';
//             scriptEl.type = 'application/json';
//             scriptEl.textContent = '[]';
//             document.body.appendChild(scriptEl);
//         }
//
//         return;
//     }
//
//     try {
//         const content = questionsDataElement.textContent.trim();
//         const parsedData = JSON.parse(content);
//
//         if (Array.isArray(parsedData)) {
//             questions = parsedData;
//             console.log(`Successfully loaded ${questions.length} questions`);
//         } else {
//             console.error("Questions data is not an array");
//         }
//     } catch (error) {
//         console.error("Failed to parse questions data:", error);
//     }
// }
//
// function setupEventHandlers(): void {
//     document.addEventListener('change', (event: Event) => {
//         const target = event.target as HTMLElement;
//         if (target.matches('select[name*="QuestionId"]')) {
//             target.classList.add('question-select'); // Ensure class is added
//             updateAnswerOptions(target as HTMLSelectElement);
//         }
//     });
//
//     const addConditionBtn = document.getElementById('addConditionBtn');
//     if (addConditionBtn) {
//         addConditionBtn.addEventListener('click', addCondition);
//     }
//
//     const conditionsContainer = document.getElementById('conditionsContainer');
//     if (conditionsContainer) {
//         conditionsContainer.addEventListener('click', (event: Event) => {
//             const target = event.target as HTMLElement;
//             if (target.matches('button.remove-condition')) {
//                 removeCondition(target);
//             }
//         });
//     }
// }
//
// // Update this function to be more resilient against property access issues
// function updateAnswerOptions(questionSelect: HTMLSelectElement): void {
//     const questionId = questionSelect.value;
//     const cardBody = questionSelect.closest('.card-body');
//     if (!cardBody) return;
//
//     const answerSelect = cardBody.querySelector('select[name*="RequiredAnswerValue"]') as HTMLSelectElement;
//     if (!answerSelect) {
//         console.error('Answer select not found');
//         return;
//     }
//
//     // Clear current options
//     answerSelect.innerHTML = '<option value="">-- Selecteer een antwoord --</option>';
//
//     if (!questionId) return;
//
//     // Find the selected question - using lowercase property names
//     const selectedQuestion = questions.find(q =>
//         q && q.id && q.id.toString() === questionId
//     );
//
//     if (selectedQuestion && selectedQuestion.options) {
//         console.log(`Found question: ${selectedQuestion.description}`);
//         console.log(`Options count: ${selectedQuestion.options.length}`);
//
//         // Add options to the select
//         selectedQuestion.options.forEach(option => {
//             if (option && option.value !== undefined) {
//                 const optionElement = document.createElement('option');
//                 optionElement.value = option.value;
//                 optionElement.textContent = `${option.description || ''} (${option.value})`;
//                 answerSelect.appendChild(optionElement);
//             }
//         });
//     } else {
//         console.warn(`Question not found or has no options for ID: ${questionId}`);
//     }
// }
//
//
// function initializeExistingElements(): void {
//     // Find all existing question selects
//     const questionSelects = document.querySelectorAll('select[name*="QuestionId"]');
//     console.log(`Found ${questionSelects.length} existing question selects`);
//
//     questionSelects.forEach(select => {
//         select.classList.add('question-select');
//
//         // Get the question ID and populate the answer dropdown
//         const questionSelect = select as HTMLSelectElement;
//         if (questionSelect.value) {
//             console.log(`Initializing answers for question ID: ${questionSelect.value}`);
//
//             // First update answer options
//             updateAnswerOptions(questionSelect);
//
//             // Then restore the selected answer value from the HTML
//             const cardBody = questionSelect.closest('.card-body');
//             if (cardBody) {
//                 const answerSelect = cardBody.querySelector('select[name*="RequiredAnswerValue"]') as HTMLSelectElement;
//                 if (answerSelect) {
//                     const currentValue = answerSelect.getAttribute('data-original-value');
//
//                     // Try to find and select the option with this value
//                     if (currentValue) {
//                         const option = Array.from(answerSelect.options).find(opt => opt.value === currentValue);
//                         if (option) {
//                             answerSelect.value = currentValue;
//                         }
//                     }
//                 }
//             }
//         }
//     });
// }
//
// function addCondition(): void {
//     if (questions.length === 0) {
//         console.error('No questions available to create a condition');
//         alert("Geen vragen gevonden. Vernieuw de pagina en probeer opnieuw.");
//         return;
//     }
//
//     const currentNumberOfConditions = document.querySelectorAll('#conditionsContainer .condition-card').length;
//
//     try {
//         // Create options HTML with lowercase property names
//         const questionOptionsHtml = questions.map(q =>
//             `<option value="${q.id}">${q.description}</option>`
//         ).join('');
//
//         const conditionHtml = `
//             <div class="card mb-3 condition-card">
//                 <div class="card-body">
//                     <div class="d-flex justify-content-between align-items-center mb-2">
//                         <h6 class="mb-0">Voorwaarde ${currentNumberOfConditions + 1}</h6>
//                         <button type="button" class="btn btn-sm btn-danger remove-condition">Verwijderen</button>
//                     </div>
//                     <input type="hidden" name="Conditions[${currentNumberOfConditions}].Id" value="0" />
//                     <div class="form-group mb-2">
//                         <label>Vraag</label>
//                         <select class="form-control question-select" name="Conditions[${currentNumberOfConditions}].QuestionId" required>
//                             <option value="">-- Selecteer een vraag --</option>
//                             ${questionOptionsHtml}
//                         </select>
//                     </div>
//                     <div class="form-group">
//                         <label>Vereiste antwoordwaarde</label>
//                         <select class="form-control answer-select" name="Conditions[${currentNumberOfConditions}].RequiredAnswerValue" required>
//                             <option value="">-- Selecteer een antwoord --</option>
//                         </select>
//                         <small class="form-text text-muted">Selecteer het antwoord dat moet voldoen aan deze voorwaarde.</small>
//                     </div>
//                 </div>
//             </div>
//         `;
//
//         const conditionsContainer = document.getElementById('conditionsContainer');
//         if (conditionsContainer) {
//             const alertInfo = conditionsContainer.querySelector('.alert-info');
//             if (alertInfo) {
//                 alertInfo.remove();
//             }
//
//             conditionsContainer.insertAdjacentHTML('beforeend', conditionHtml);
//             console.log(`Added new condition (#${currentNumberOfConditions + 1})`);
//         }
//
//         renumberConditions();
//     } catch (error) {
//         console.error('Error adding condition:', error);
//         alert("Er is een fout opgetreden bij het toevoegen van een voorwaarde.");
//     }
// }
//
//
// function removeCondition(button: HTMLElement): void {
//     const card = button.closest('.condition-card');
//     if (card) {
//         card.remove();
//         renumberConditions();
//     }
// }
//
// function renumberConditions(): void {
//     const conditionsContainer = document.getElementById('conditionsContainer');
//     if (!conditionsContainer) return;
//
//     const allConditionCards = conditionsContainer.querySelectorAll('.condition-card');
//     if (allConditionCards.length === 0) {
//         // If no conditions are left, show the info message
//         if (!conditionsContainer.querySelector('.alert-info')) {
//             conditionsContainer.innerHTML = '<div class="alert alert-info">Er zijn nog geen voorwaarden toegevoegd. Klik op \'Voorwaarde toevoegen\' om te bepalen wanneer deze regel van toepassing moet zijn.</div>';
//         }
//     } else {
//         // Remove the info message if it exists and there are conditions
//         const alertInfo = conditionsContainer.querySelector('.alert-info');
//         if (alertInfo) {
//             alertInfo.remove();
//         }
//
//         // Update numbering and name attributes
//         allConditionCards.forEach((card, index) => {
//             const header = card.querySelector('h6');
//             if (header) {
//                 header.textContent = `Voorwaarde ${index + 1}`;
//             }
//
//             // Update name attributes for model binding
//             card.querySelectorAll('[name^="Conditions["]').forEach(inputElement => {
//                 const el = inputElement as HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement;
//                 const oldName = el.name;
//                 const newName = oldName.replace(/Conditions\[\d+]/, `Conditions[${index}]`);
//                 el.name = newName;
//             });
//         });
//     }
//
//     // Update the global conditionIndex
//     conditionIndex = allConditionCards.length;
// }
//
// // Initialize when document is ready
// document.addEventListener('DOMContentLoaded', initialize);

interface AnswerOption {
    value: string;
    description: string;
}

interface Question {
    id: number;
    description: string;
    options: AnswerOption[];
}

let questions: Question[] = [];
let conditionIndex = 0;

document.addEventListener('DOMContentLoaded', initialize);

function initialize(): void {
    console.log("Initializing policy resource rule script...");
    loadQuestions();
    setupEventHandlers();
    initializeExistingElements();
}

function loadQuestions(): void {
    const questionsDataElement = document.getElementById('all-questions-data');
    if (!questionsDataElement || !questionsDataElement.textContent) {
        console.error("Questions data element not found or empty");
        return;
    }

    try {
        const content = questionsDataElement.textContent.trim();
        const parsedData = JSON.parse(content);
        if (Array.isArray(parsedData)) {
            questions = parsedData;
            console.log(`Successfully loaded ${questions.length} questions`);
        } else {
            console.error("Questions data is not an array");
        }
    } catch (error) {
        console.error("Failed to parse questions data:", error);
    }
}

function setupEventHandlers(): void {
    document.addEventListener('change', (event) => {
        const target = event.target as HTMLElement;
        if (target && target.matches('select[name*="QuestionId"]')) {
            updateAnswerOptions(target as HTMLSelectElement);
        }
    });

    const addConditionBtn = document.getElementById('addConditionBtn');
    addConditionBtn?.addEventListener('click', addCondition);

    const conditionsContainer = document.getElementById('conditionsContainer');
    conditionsContainer?.addEventListener('click', (event) => {
        const target = event.target as HTMLElement;
        if (target.matches('button.remove-condition')) {
            removeCondition(target);
        }
    });
}

function updateAnswerOptions(questionSelect: HTMLSelectElement): void {
    const questionId = questionSelect.value;
    const cardBody = questionSelect.closest('.card-body');
    if (!cardBody) return;

    const answerSelect = cardBody.querySelector('select[name*="RequiredAnswerValue"]') as HTMLSelectElement;
    if (!answerSelect) {
        console.error('Answer select not found');
        return;
    }

    answerSelect.innerHTML = '<option value="">-- Selecteer een antwoord --</option>';

    const selectedQuestion = questions.find(q => q.id.toString() === questionId);
    if (!selectedQuestion || !selectedQuestion.options) {
        console.warn(`No question or options found for ID: ${questionId}`);
        return;
    }

    selectedQuestion.options.forEach(option => {
        const optionElement = document.createElement('option');
        optionElement.value = option.value;
        optionElement.textContent = `${option.description} (${option.value})`;
        answerSelect.appendChild(optionElement);
    });
}

function initializeExistingElements(): void {
    const questionSelects = document.querySelectorAll('select[name*="QuestionId"]');
    questionSelects.forEach(select => {
        const questionSelect = select as HTMLSelectElement;
        if (questionSelect.value) {
            updateAnswerOptions(questionSelect);

            const cardBody = questionSelect.closest('.card-body');
            const answerSelect = cardBody?.querySelector('select[name*="RequiredAnswerValue"]') as HTMLSelectElement;

            if (answerSelect) {
                const originalValue = answerSelect.getAttribute('data-original-value') || answerSelect.value;
                if (originalValue) {
                    answerSelect.value = originalValue;
                }
            }
        }
    });

    conditionIndex = questionSelects.length;
}

function addCondition(): void {
    if (questions.length === 0) {
        alert("Geen vragen beschikbaar. Probeer later opnieuw.");
        return;
    }

    const questionOptionsHtml = questions.map(q => `<option value="${q.id}">${q.description}</option>`).join('');
    const newIndex = conditionIndex;

    const conditionHtml = `
        <div class="card mb-3 condition-card">
            <div class="card-body">
                <div class="d-flex justify-content-between align-items-center mb-2">
                    <h6 class="mb-0">Voorwaarde ${newIndex + 1}</h6>
                    <button type="button" class="btn btn-sm btn-danger remove-condition">Verwijderen</button>
                </div>
                <input type="hidden" name="Conditions[${newIndex}].Id" value="0" />
                <div class="form-group mb-2">
                    <label>Vraag</label>
                    <select class="form-control question-select" name="Conditions[${newIndex}].QuestionId" required>
                        <option value="">-- Selecteer een vraag --</option>
                        ${questionOptionsHtml}
                    </select>
                </div>
                <div class="form-group">
                    <label>Vereiste antwoordwaarde</label>
                    <select class="form-control answer-select" name="Conditions[${newIndex}].RequiredAnswerValue" required>
                        <option value="">-- Selecteer een antwoord --</option>
                    </select>
                    <small class="form-text text-muted">Selecteer het antwoord dat moet voldoen aan deze voorwaarde.</small>
                </div>
            </div>
        </div>
    `;

    const conditionsContainer = document.getElementById('conditionsContainer');
    if (conditionsContainer) {
        conditionsContainer.querySelectorAll('.alert-info').forEach(alert => alert.remove());
        conditionsContainer.insertAdjacentHTML('beforeend', conditionHtml);
    }
    conditionIndex++;
}

function removeCondition(button: HTMLElement): void {
    const card = button.closest('.condition-card');
    card?.remove();
    renumberConditions();
}

function renumberConditions(): void {
    const conditionsContainer = document.getElementById('conditionsContainer');
    if (!conditionsContainer) return;

    const cards = Array.from(conditionsContainer.querySelectorAll('.condition-card'));
    if (cards.length === 0) {
        conditionsContainer.innerHTML = '<div class="alert alert-info">Er zijn nog geen voorwaarden toegevoegd. Klik op \'Voorwaarde toevoegen\' om te bepalen wanneer deze regel van toepassing moet zijn.</div>';
        conditionIndex = 0;
        return;
    }

    cards.forEach((card, index) => {
        const header = card.querySelector('h6');
        if (header) header.textContent = `Voorwaarde ${index + 1}`;

        card.querySelectorAll('[name^="Conditions["]').forEach(el => {
            const element = el as HTMLInputElement | HTMLSelectElement;
            const newName = element.name.replace(/Conditions\[\d+]/, `Conditions[${index}]`);
            element.name = newName;
        });
    });

    conditionIndex = cards.length;
}
