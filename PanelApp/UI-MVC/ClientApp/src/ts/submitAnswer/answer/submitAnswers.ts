import { collectAnswersFromForm } from '../utils/submitAnswerUtils';
import { submitAnswers } from '../restclient/submitAnswerRestclient';
import type { SubmitAnswersDto } from '../types/submitAnswerTypes';

document.addEventListener('DOMContentLoaded', () => {
    const form = document.getElementById('quiz-form-id');

    if (!form) {
        console.error('Quiz form not found');
        return;
    }

    form.addEventListener('submit', handleFormSubmit);

    console.log('Quiz form initialized');
});

function handleFormSubmit(e: Event): void {
    e.preventDefault();
    const form = e.target as HTMLFormElement;

    const answerData: SubmitAnswersDto = {
        answerIds: collectAnswersFromForm(form)
    };

    submitAnswers(answerData).catch(console.error);
}