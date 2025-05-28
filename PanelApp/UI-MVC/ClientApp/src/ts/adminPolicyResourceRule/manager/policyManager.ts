import { Question } from '../types/questionTypes';
import { updateAnswerOptions, renumberConditions } from '../utils/questionUtils';
import { loadQuestionsFromDOM } from "../restclient/adminPolicyResourceRestclient";

export class PolicyManager {
    private questions: Question[] = [];
    private conditionIndex = 0;

    constructor(private readonly containerId: string) {
        this.questions = loadQuestionsFromDOM();
        this.init();
    }

    private init(): void {
        this.setupEventListeners();
        this.initializeExistingElements();
    }

    private setupEventListeners(): void {
        document.addEventListener('change', (event) => {
            const target = event.target as HTMLElement;
            if (target && target.matches('select[name*="QuestionId"]')) {
                updateAnswerOptions(target as HTMLSelectElement, this.questions);
            }
        });

        const addConditionBtn = document.getElementById('addConditionBtn');
        addConditionBtn?.addEventListener('click', () => this.addCondition());
    }

    public addCondition(): void {
        if (this.questions.length === 0) {
            alert("Geen vragen beschikbaar. Probeer later opnieuw.");
            return;
        }

        const newIndex = this.conditionIndex;
        const questionOptionsHtml = this.questions.map(q => `<option value="${q.id}">${q.description}</option>`).join('');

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

        const conditionsContainer = document.getElementById(this.containerId);
        if (conditionsContainer) {
            conditionsContainer.querySelectorAll('.alert-info').forEach(alert => alert.remove());
            conditionsContainer.insertAdjacentHTML('beforeend', conditionHtml);
        }

        this.conditionIndex++;
    }

    public removeCondition(button: HTMLElement): void {
        const card = button.closest('.condition-card');
        card?.remove();
        this.renumberConditions();
    }

    private renumberConditions(): void {
        const container = document.getElementById(this.containerId);
        if (!container) return;
        renumberConditions(container);
        this.conditionIndex = container.querySelectorAll('.condition-card').length;
    }

    private initializeExistingElements(): void {
        const questionSelects = document.querySelectorAll('select[name*="QuestionId"]');
        questionSelects.forEach(select => {
            const questionSelect = select as HTMLSelectElement;
            if (questionSelect.value) {
                updateAnswerOptions(questionSelect, this.questions);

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

        this.conditionIndex = questionSelects.length;
    }
}