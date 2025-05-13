type QuestionFormManager = {
    addAnswerOption: () => void;
    removeAnswerOption: (button: HTMLElement) => void;
};

function createQuestionFormManager(containerId: string = 'answerOptionsContainer'): QuestionFormManager {
    const container = document.getElementById(containerId);
    if (!container) throw new Error(`Container with id ${containerId} not found`);

    function addAnswerOption(): void {
        const index = container.children.length;
        container.insertAdjacentHTML('beforeend', createAnswerOptionTemplate(index));
    }

    function removeAnswerOption(button: HTMLElement): void {
        const optionElement = button.closest('.answer-option');
        if (optionElement) {
            optionElement.remove();
            renumberOptions();
        }
    }

    function renumberOptions(): void {
        const options = container.getElementsByClassName('answer-option');
        Array.from(options).forEach((option, index) => {
            const inputs = option.getElementsByTagName('input');
            Array.from(inputs).forEach(input => {
                const name = input.getAttribute('name');
                if (name) {
                    input.setAttribute('name', name.replace(/\[\d+]/, `[${index}]`));
                }
            });
        });
    }

    function createAnswerOptionTemplate(index: number): string {
        return `
            <div class="answer-option border rounded p-3 mb-3">
                <div class="d-flex justify-content-end mb-2">
                    <button type="button" class="btn btn-sm btn-outline-danger" onclick="questionForm.removeAnswerOption(this)">
                        <i class="fas fa-times"></i>
                    </button>
                </div>
                <input type="hidden" name="Options[${index}].Id" value="0" />
                <div class="form-group mb-2">
                    <label class="form-label">Option Description</label>
                    <input name="Options[${index}].Description" class="form-control" required />
                </div>
                <div class="form-group">
                    <label class="form-label">Weight (0-100)</label>
                    <input name="Options[${index}].Weight" class="form-control" type="number" min="0" max="100" value="0" required />
                </div>
            </div>`;
    }

    return { addAnswerOption, removeAnswerOption };
}

type DeleteQuestionManager = {};

function createDeleteQuestionManager(modalId: string = 'deleteQuestionModal'): DeleteQuestionManager {
    const modalElement = document.getElementById(modalId);
    if (!modalElement) throw new Error(`Modal with id ${modalId} not found`);

    const form = modalElement.querySelector('#deleteQuestionForm') as HTMLFormElement;
    const idInput = modalElement.querySelector('#questionIdToDelete') as HTMLInputElement;
    const descriptionElement = modalElement.querySelector('#questionToDelete') as HTMLElement;

    const bootstrap = (window as any).bootstrap;
    if (!bootstrap?.Modal) throw new Error('Bootstrap.Modal not found on window');
    const modal = new bootstrap.Modal(modalElement);

    if (!form || !descriptionElement) throw new Error('Required modal elements not found');

    document.addEventListener('click', (e: Event) => {
        const target = e.target as HTMLElement;
        const deleteButton = target.closest('.delete-question-btn');

        if (deleteButton instanceof HTMLElement) {
            const questionId = deleteButton.dataset.questionId;
            const description = deleteButton.dataset.questionDescription;

            if (questionId && description) {
                show(parseInt(questionId, 10), description);
            }
        }
    });

    function show(questionId: number, description: string): void {
        idInput.value = questionId.toString();
        descriptionElement.textContent = description;
        modal.show();
    }

    return {};
}

// Attach to window for global access in HTML
(window as any).questionForm = createQuestionFormManager();
(window as any).deleteQuestion = createDeleteQuestionManager();