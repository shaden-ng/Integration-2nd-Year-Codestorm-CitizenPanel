type SubmitAnswersDto = {
    answerIds: Record<number, number>;
};

function handleFormSubmit(e: Event) {
    e.preventDefault();
    const form = e.target as HTMLFormElement;

    const answerIds: SubmitAnswersDto['answerIds'] = {};
    new FormData(form).forEach((value, key) => {
        if (key.startsWith('question-')) {
            answerIds[parseInt(key.split('-')[1])] = parseInt(value as string);
        }
    });

    fetch("/Quiz/SubmitAnswers", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ answerIds })
    })
        .then(response => response.ok ? window.location.href = "/Quiz/Result"
            : console.error("Submission error:", response.status))
        .catch(console.error);
}

document.addEventListener('DOMContentLoaded', () => {
    const form = document.getElementById('quiz-form-id');
    if (!form) return console.error('Quiz form not found');
    form.addEventListener('submit', handleFormSubmit);
    console.log('Quiz form initialized');
});
