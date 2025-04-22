document.addEventListener('DOMContentLoaded', () => {
    const voteButtons = document.querySelectorAll('.vote-btn');

    voteButtons.forEach(button => {
        button.addEventListener('click', () => {
            const voteOptionId = button.getAttribute('data-voteoptionid');
            const voteType = button.getAttribute('data-votetype');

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
                    const badge = document.getElementById(`${voteType?.toLowerCase()}-${voteOptionId}`);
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
