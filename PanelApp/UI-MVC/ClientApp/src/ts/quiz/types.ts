export interface AnswerOption {
    id: number;
    description: string;
    weight: number;
}

export interface Question {
    id: number;
    description: string;
    options: AnswerOption[];
}
