import { VoteType } from "../types/voteTypes";

export const hideVoteButtons = (container: HTMLElement): void => {
    const buttons = container.querySelectorAll<HTMLButtonElement>('.vote-btn');
    buttons.forEach((btn) => btn.style.display = 'none');
};

export const showVoteResultMessage = (resultDiv: HTMLElement | null, voteType: VoteType): void => {
    if (!resultDiv) return;

    const messages: Record<VoteType, string> = {
        [VoteType.AGREE]: 'Je hebt gestemd: Eens',
        [VoteType.DISAGREE]: 'Je hebt gestemd: Oneens',
        [VoteType.NEUTRAL]: 'Je hebt gestemd: Neutraal',
        [VoteType.SUPPORTER]: 'Je bent een voorstander van deze aanbeveling',
        [VoteType.OPPOSITION]: 'Je bent een tegenstander van deze aanbeveling',
    };

    resultDiv.textContent = messages[voteType] || '';
    resultDiv.style.display = 'block';
};