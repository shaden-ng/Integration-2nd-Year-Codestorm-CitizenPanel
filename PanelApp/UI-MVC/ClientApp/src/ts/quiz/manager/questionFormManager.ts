import { getRequiredElement } from '../utils/quizUtils';

export type QuestionFormManager = {
    addAnswerOption: () => void;
    removeAnswerOption: (button: HTMLElement) => void;
};

export function createQuestionFormManager(containerId: string = 'answerOptionsContainer'): QuestionFormManager {
    const container = document.getElementById(containerId);
    const answerContainer = getRequiredElement(container);

    function addAnswerOption(): void {
        const index = answerContainer.children.length;
        answerContainer.insertAdjacentHTML('beforeend', createAnswerOptionTemplate(index));
    }

    function removeAnswerOption(button: HTMLElement): void {
        const optionElement = button.closest('.answer-option');
        if (optionElement) {
            optionElement.remove();
            renumberOptions();
        }
    }

    function renumberOptions(): void {
        const options = answerContainer.getElementsByClassName('answer-option');
        Array.from(options).forEach((option, index) => {
            const inputs = option.getElementsByTagName('input');
            Array.from(inputs).forEach(input => {
                const name = input.getAttribute('name') || '';
                input.setAttribute('name', name.replace(/\[\d+]/, `[${index}]`));
            });
        });
    }

    function createAnswerOptionTemplate(index: number): string {
        return `
            <div class="answer-option border rounded p-3 mb-3">
                <div class="d-flex justify-content-end mb-2">
                    <button type="button" class="btn btn-sm btn-outline-danger" onclick="window.questionForm.removeAnswerOption(this)">
                        <i class="fas fa-times"></i>
                    </button>
                </div>
                <input type="hidden" name="Options[${index}].Id" value="0" />
                <div class="form-group mb-2">
                    <label class="form-label">Optiebeschrijving</label>
                    <input name="Options[${index}].Description" class="form-control" required />
                </div>
                <div class="form-group">
                    <label class="form-label">Gewicht (0-100)</label>
                    <input name="Options[${index}].Weight" class="form-control" type="number" min="0" max="100" value="0" required />
                </div>
            </div>`;
    }

    return { addAnswerOption, removeAnswerOption };
}