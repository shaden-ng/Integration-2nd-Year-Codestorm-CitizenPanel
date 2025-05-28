import { SubmitAnswersDto } from '../types/submitAnswerTypes';

export async function submitAnswers(data: SubmitAnswersDto): Promise<void> {
    const response = await fetch("/Quiz/SubmitAnswers", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(data)
    });

    if (!response.ok) {
        throw new Error(`Submission error: ${response.status}`);
    }

    window.location.href = "/Quiz/Result";
}