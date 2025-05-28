export type VoteType = 'OPINION' | 'MAJORITY';

export interface ChartData {
    voteType: VoteType;
    agree?: number;
    neutral?: number;
    disagree?: number;
    supporter?: number;
    opposition?: number;
}