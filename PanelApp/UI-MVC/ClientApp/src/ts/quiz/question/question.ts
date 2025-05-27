import { createQuestionFormManager } from '../manager/questionFormManager';
import { createDeleteQuestionManager } from '../manager/questionDeleteManager';

(window as any).questionForm = createQuestionFormManager();

createDeleteQuestionManager();