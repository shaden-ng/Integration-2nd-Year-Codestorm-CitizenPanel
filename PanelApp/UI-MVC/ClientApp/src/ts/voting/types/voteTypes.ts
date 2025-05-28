export interface VoteRequest {
    id: string;
    voteType: VoteType;
    amount: number;
}

export interface VoteResponse {
    amount: number;
}

export enum VoteType {
    AGREE = 'AGREE',
    DISAGREE = 'DISAGREE',
    NEUTRAL = 'NEUTRAL',
    SUPPORTER = 'SUPPORTER',
    OPPOSITION = 'OPPOSITION'
}