import { Question } from '../types/questionTypes';

export function updateAnswerOptions(questionSelect: HTMLSelectElement, questions: Question[]): void {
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

export function renumberConditions(container: HTMLElement): void {
    const cards = Array.from(container.querySelectorAll('.condition-card'));

    if (cards.length === 0) {
        container.innerHTML = `
            <div class="alert alert-info">
                Er zijn nog geen voorwaarden toegevoegd. Klik op 'Voorwaarde toevoegen' om te bepalen wanneer deze regel van toepassing moet zijn.
            </div>
        `;
        return;
    }

    cards.forEach((card, index) => {
        const header = card.querySelector('h6');
        if (header) header.textContent = `Voorwaarde ${index + 1}`;

        card.querySelectorAll('[name^="Conditions["]').forEach(el => {
            const element = el as HTMLInputElement | HTMLSelectElement;
            const newName = element.name.replace(/Conditions$$\d+$$/, `Conditions[${index}]`);
            element.name = newName;
        });
    });
}