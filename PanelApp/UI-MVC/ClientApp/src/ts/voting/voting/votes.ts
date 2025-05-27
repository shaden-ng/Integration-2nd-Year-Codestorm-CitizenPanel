import { VoteType } from "../types/voteTypes";
import { hideVoteButtons, showVoteResultMessage } from "../utils/voteUtils";
import { submitVote } from "../restclient/votingRestclient";

document.addEventListener('DOMContentLoaded', () => {
    const voteButtons = document.querySelectorAll<HTMLButtonElement>('.vote-btn');

    voteButtons.forEach((button) => {
        button.addEventListener('click', () => {
            const recommendationItem = button.closest('.list-group-item');
            const isActive = !!recommendationItem?.querySelector('.badge.bg-success');

            if (!isActive) {
                alert('Deze aanbeveling is niet meer actief. Stemmen is gesloten.');
                return;
            }

            const voteOptionId = button.getAttribute('data-voteoptionid');
            const voteType = button.getAttribute('data-votetype') as VoteType;

            if (!voteOptionId || !Object.values(VoteType).includes(voteType)) {
                console.error('Missing or invalid vote option ID or vote type');
                return;
            }

            const voteContainer = button.closest('.vote-buttons');
            if (voteContainer instanceof HTMLElement) {
                hideVoteButtons(voteContainer);
            }

            const resultDiv = document.getElementById(`vote-result-${voteOptionId}`);
            showVoteResultMessage(resultDiv, voteType);
            
            submitVote({
                id: voteOptionId,
                voteType: voteType,
                amount: 1
            })
                .then((data) => {
                    const badge = document.getElementById(`${voteType.toLowerCase()}-${voteOptionId}`);
                    if (badge) {
                        badge.textContent = data.amount.toString();
                    }
                })
                .catch((error) => {
                    console.error('Error:', error);

                    if (voteContainer) {
                        const allButtons = voteContainer.querySelectorAll<HTMLButtonElement>('.vote-btn');
                        allButtons.forEach((btn) => btn.style.display = '');
                    }

                    if (resultDiv) {
                        resultDiv.style.display = 'none';
                    }
                });
        });
    });
});