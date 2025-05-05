export interface SubmitAnswersDto {
    answerIds: { [questionId: number]: number }; // Dictionary of QuestionId -> Selected AnswerId
}