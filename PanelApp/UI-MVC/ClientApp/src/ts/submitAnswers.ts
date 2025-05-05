import { SubmitAnswersDto } from "../restClient/SubmitAnswersInterface";

document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById("quiz-form") as HTMLFormElement;

    form.addEventListener("submit", async (e: Event) => {
        e.preventDefault();

        const formData = new FormData(form);
        const answerIds: SubmitAnswersDto["answerIds"] = {};

        for (const [key, value] of formData.entries()) {
            if (key.startsWith("question-")) {
                const questionId = parseInt(key.split("-")[1]);
                const answerId = parseInt(value as string);
                answerIds[questionId] = answerId;
            }
        }

        const data: SubmitAnswersDto = { answerIds };

        try {
            const response = await fetch("/Quiz/SubmitAnswers", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(data)
            });

            if (!response.ok) {
                const errorText = await response.text();
                console.error("Server error:", errorText);
                alert("Error: " + errorText);
                return;
            }

            const responseData = await response.json();
            window.location.href = responseData.redirectUrl || "/Quiz/Result";
        } catch (error) {
            console.error("Network or processing error:", error);
            alert("An error occurred while submitting your quiz.");
        }
    });
});
