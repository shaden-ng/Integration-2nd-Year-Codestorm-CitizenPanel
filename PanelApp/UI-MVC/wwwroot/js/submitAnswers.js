"use strict";

function handleFormSubmit(e) {
    e.preventDefault();
    const form = e.target;
    const answerIds = {};
    new FormData(form).forEach((value, key) => {
        if (key.startsWith('question-')) {
            answerIds[parseInt(key.split('-')[1])] = parseInt(value);
        }
    });
    fetch("/Quiz/SubmitAnswers", {
        method: "POST",
        headers: {"Content-Type": "application/json"},
        body: JSON.stringify({answerIds})
    })
        .then(response => response.ok ? window.location.href = "/Quiz/Result"
            : console.error("Submission error:", response.status))
        .catch(console.error);
}

document.addEventListener('DOMContentLoaded', () => {
    const form = document.getElementById('quiz-form-id');
    if (!form)
        return console.error('Quiz form not found');
    form.addEventListener('submit', handleFormSubmit);
    console.log('Quiz form initialized');
});
