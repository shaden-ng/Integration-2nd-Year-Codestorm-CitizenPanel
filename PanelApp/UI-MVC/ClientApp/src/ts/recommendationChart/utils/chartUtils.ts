import { ChartData, VoteType } from '../types/chartTypes';

export function getCanvasData(canvas: HTMLCanvasElement): ChartData {
    const dataset = canvas.dataset;

    return {
        voteType: dataset.votetype as VoteType,
        agree: parseInt(dataset.agree || '0', 10),
        neutral: parseInt(dataset.neutral || '0', 10),
        disagree: parseInt(dataset.disagree || '0', 10),
        supporter: parseInt(dataset.supporter || '0', 10),
        opposition: parseInt(dataset.opposition || '0', 10)
    };
}

export function isValidVoteType(data: ChartData): boolean {
    return data.voteType === 'OPINION' || data.voteType === 'MAJORITY';
}