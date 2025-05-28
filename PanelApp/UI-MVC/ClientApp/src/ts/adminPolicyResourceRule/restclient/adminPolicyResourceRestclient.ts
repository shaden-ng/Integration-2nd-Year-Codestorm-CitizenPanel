import { Question } from '../types/questionTypes';

export function loadQuestionsFromDOM(): Question[] {
    const questionsDataElement = document.getElementById('all-questions-data');
    if (!questionsDataElement || !questionsDataElement.textContent) {
        console.error("Questions data element not found or empty");
        return [];
    }

    try {
        const content = questionsDataElement.textContent.trim();
        const parsedData = JSON.parse(content);
        if (Array.isArray(parsedData)) {
            console.log(`Successfully loaded ${parsedData.length} questions`);
            return parsedData;
        } else {
            console.error("Questions data is not an array");
        }
    } catch (error) {
        console.error("Failed to parse questions data:", error);
    }

    return [];
}