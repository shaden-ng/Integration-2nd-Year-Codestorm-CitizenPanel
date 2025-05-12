import { AnswerOption } from './types';

export class QuestionFormManager {
    private readonly container: HTMLElement;

    constructor(containerId: string = 'answerOptionsContainer') {
        const container = document.getElementById(containerId);
        if (!container) {
            throw new Error(`Container with id ${containerId} not found`);
        }
        this.container = container;
    }

    public addAnswerOption(): void {
        const index = this.container.children.length;
        const template = this.createAnswerOptionTemplate(index);
        this.container.insertAdjacentHTML('beforeend', template);
    }

    public removeAnswerOption(button: HTMLElement): void {
        const optionElement = button.closest('.answer-option');
        if (optionElement) {
            optionElement.remove();
            this.renumberOptions();
        }
    }

    private renumberOptions(): void {
        const options = this.container.getElementsByClassName('answer-option');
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

    private createAnswerOptionTemplate(index: number): string {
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
}
