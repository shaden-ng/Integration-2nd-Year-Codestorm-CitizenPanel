export interface AnswerOption {
    Description: string;
    Weight: number;
}

export interface Criteria {
    CriteriaDescription: string;
    AskCandidate: boolean;
    AnswerOptions: AnswerOption[];
}