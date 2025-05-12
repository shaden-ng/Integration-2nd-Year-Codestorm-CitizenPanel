// quiz/index.ts - Entry point for quiz-related functionality
import { QuestionFormManager } from './questionForm';

// Add type definition for window object
declare global {
    interface Window {
        questionForm: QuestionFormManager;
    }
}

// Initialize immediately and on DOMContentLoaded
function initQuestionForm() {
    const container = document.getElementById('answerOptionsContainer');
    if (container && !window.questionForm) {
        window.questionForm = new QuestionFormManager('answerOptionsContainer');
        console.log('QuestionForm initialized');
    }
}

// Try to initialize immediately if DOM is ready
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', initQuestionForm);
} else {
    initQuestionForm();
}

export * from './questionForm';
export * from './types';
