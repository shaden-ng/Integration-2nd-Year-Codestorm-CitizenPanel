import { VoteRequest, VoteResponse } from '../types/voteTypes';

export const submitVote = async (voteData: VoteRequest): Promise<VoteResponse> => {
    const response = await fetch('/api/votes', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(voteData),
    });

    if (response.status === 500) {
        alert('Je hebt al gestemd op deze aanbeveling.');
        throw new Error('Already voted');
    }

    if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
    }

    return await response.json();
};