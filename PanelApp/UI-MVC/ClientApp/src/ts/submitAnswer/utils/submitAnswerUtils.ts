export function collectAnswersFromForm(form: HTMLFormElement): Record<number, number> {
    const answerIds: Record<number, number> = {};
    new FormData(form).forEach((value, key) => {
        if (key.startsWith('question-')) {
            const questionId = parseInt(key.split('-')[1]);
            const answerId = parseInt(value as string);
            answerIds[questionId] = answerId;
        }
    });
    return answerIds;
}