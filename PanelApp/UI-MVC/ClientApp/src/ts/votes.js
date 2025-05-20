"use strict";
document.addEventListener('DOMContentLoaded', () => {
    const voteButtons = document.querySelectorAll('.vote-btn');
    voteButtons.forEach((button) => {
        button.addEventListener('click', () => {
            const recommendationItem = button.closest('.list-group-item');
            const isActive = (recommendationItem === null || recommendationItem === void 0 ? void 0 : recommendationItem.querySelector('.badge.bg-success')) !== null;
            if (!isActive) {
                alert('Deze aanbeveling is niet meer actief. Stemmen is gesloten.');
                return;
            }
            const voteOptionId = button.getAttribute('data-voteoptionid');
            const voteType = button.getAttribute('data-votetype');
            if (!voteOptionId || !voteType) {
                console.error('Missing vote option ID or vote type');
                return;
            }
            // Hide all buttons in the same container
            const voteContainer = button.closest('.vote-buttons');
            if (voteContainer) {
                const allButtons = voteContainer.querySelectorAll('.vote-btn');
                allButtons.forEach((btn) => {
                    btn.style.display = 'none';
                });
            }
            // Show vote result message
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
                    default:
                        console.warn(`Unknown vote type: ${voteType}`);
                        return;
                }
                resultDiv.textContent = message;
                resultDiv.style.display = 'block';
            }
            // Send vote to server
            fetch('/api/votes', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({
                    id: voteOptionId,
                    voteType: voteType,
                    amount: 1
                })
            })
                .then((response) => {
                    if (!response.ok) {
                        throw new Error(`HTTP error! status: ${response.status}`);
                    }
                    return response.json();
                })
                .then((data) => {
                    const badge = document.getElementById(`${voteType.toLowerCase()}-${voteOptionId}`);
                    if (badge) {
                        badge.textContent = data.amount.toString();
                    }
                })
                .catch((error) => {
                    console.error('Error:', error);
                    // Re-enable buttons if the request failed
                    if (voteContainer) {
                        const allButtons = voteContainer.querySelectorAll('.vote-btn');
                        allButtons.forEach((btn) => {
                            btn.style.display = '';
                        });
                    }
                    if (resultDiv) {
                        resultDiv.style.display = 'none';
                    }
                });
        });
    });
});
