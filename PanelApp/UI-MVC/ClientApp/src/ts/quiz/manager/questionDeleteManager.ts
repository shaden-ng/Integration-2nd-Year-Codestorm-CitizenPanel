import { getRequiredElement } from '../utils/quizUtils';
import { deleteQuestion } from '../restclient/quizRestclient';

export function createDeleteQuestionManager(modalId: string = 'deleteQuestionModal'): void {
    const modalElement = document.getElementById(modalId);
    const modalRoot = getRequiredElement(modalElement);

    const form = getRequiredElement(modalRoot.querySelector('#deleteQuestionForm') as HTMLFormElement);
    const idInput = getRequiredElement(modalRoot.querySelector('#questionIdToDelete') as HTMLInputElement);
    const descriptionElement = getRequiredElement(modalRoot.querySelector('#questionToDelete') as HTMLElement);

    const bootstrap = (window as any).bootstrap;
    const modal = new bootstrap.Modal(modalRoot);

    document.addEventListener('click', (e: Event) => {
        const target = e.target as HTMLElement;
        const deleteButton = target.closest('.delete-question-btn');

        if (deleteButton instanceof HTMLElement) {
            const questionId = deleteButton.dataset.questionId;
            const description = deleteButton.dataset.questionDescription;

            if (questionId && description) {
                show(parseInt(questionId, 10), description, modal, idInput, descriptionElement);
            }
        }
    });

    form.addEventListener('submit', async (e: Event) => {
        e.preventDefault();
        const questionId = parseInt(idInput.value, 10);
        try {
            await deleteQuestion(questionId);
            location.reload(); // Of beter: refresh specifieke lijst
        } catch (error) {
            alert('Error deleting question.');
            console.error(error);
        }
    });
}

function show(
    questionId: number,
    description: string,
    modal: any,
    idInput: HTMLInputElement,
    descriptionElement: HTMLElement
): void {
    idInput.value = questionId.toString();
    descriptionElement.textContent = description;
    modal.show();
}