export interface AnswerOption {
    value: string;
    description: string;
}

export interface Question {
    id: number;
    description: string;
    options: AnswerOption[];
}