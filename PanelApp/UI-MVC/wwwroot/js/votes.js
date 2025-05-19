"use strict";
document.addEventListener('DOMContentLoaded', () => {
    const voteButtons = document.querySelectorAll('.vote-btn');
    voteButtons.forEach(button => {
        button.addEventListener('click', () => {
            const voteOptionId = button.getAttribute('data-voteoptionid');
            const voteType = button.getAttribute('data-votetype');
            if (!voteOptionId || !voteType)
                return;
            const voteContainer = button.closest('.vote-buttons');
            if (voteContainer) {
                const allButtons = voteContainer.querySelectorAll('.vote-btn');
                allButtons.forEach(btn => btn.style.display = 'none');
            }
            const resultDiv = document.getElementById(`vote-result-${voteOptionId}`);
            if (resultDiv) {
                let message = '';
                switch (voteType) {
                    case 'AGREE':
                        message = 'Je hebt gestemd: Eens';
                        break;
                    case 'DISAGREE':
                        message = 'Je hebt gestemd: Oneens';
                        break;
                    case 'NEUTRAL':
                        message = 'Je hebt gestemd: Neutraal';
                        break;
                    case 'SUPPORTER':
                        message = 'Je bent een voorstander van deze aanbeveling';
                        break;
                    case 'OPPOSITION':
                        message = 'Je bent een tegenstander van deze aanbeveling';
                        break;
                }
                resultDiv.textContent = message;
                resultDiv.style.display = 'block';
            }
            fetch('/api/votes', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({
                    voteOptionId: voteOptionId,
                    voteType: voteType
                })
            })
                .then(response => response.json())
                .then(data => {
                    const badge = document.getElementById(`${voteType === null || voteType === void 0 ? void 0 : voteType.toLowerCase()}-${voteOptionId}`);
                    if (badge) {
                        badge.textContent = data.totalVotes;
                    }
                })
                .catch(error => {
                    console.error('Error:', error);
                });
        });
    });
});
