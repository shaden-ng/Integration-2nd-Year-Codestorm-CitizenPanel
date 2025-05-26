type CountdownElement = HTMLElement & {
    dataset: {
        enddate: string;
    };
};

export class RecommendationTimer {
    private timerId: number | undefined;

    constructor(private element: HTMLElement) {}

    public start(): void {
        const badge = this.element.querySelector('.countdown-badge') as CountdownElement;
        if (!badge || !badge.dataset.enddate) return;

        const endDate = new Date(badge.dataset.enddate);
        if (isNaN(endDate.getTime())) {
            console.error('Invalid date format', badge.dataset.enddate);
            return;
        }

        this.update(badge, endDate);
        this.timerId = window.setInterval(() => this.update(badge, endDate), 1000);
    }

    private update(badge: HTMLElement, endDate: Date): void {
        const now = new Date();
        const timeLeft = endDate.getTime() - now.getTime();

        // Check recommendation status from server
        const recommendationStatus = this.element.getAttribute('data-status');
        if (recommendationStatus === 'CLOSED') {
            this.stop();
            this.markAsClosed(badge);
            this.disableVoteButtons();
            return;
        }

        if (timeLeft <= 0) {
            this.stop();
            this.markAsClosed(badge);
            this.disableVoteButtons();
            this.sendCloseRequest();
            return;
        }

        this.updateCountdownText(badge, timeLeft);
    }

    private stop(): void {
        if (this.timerId) {
            clearInterval(this.timerId);
            this.timerId = undefined;
        }
    }

    private markAsClosed(badge: HTMLElement): void {
        badge.textContent = 'Afgesloten';
        badge.classList.remove('bg-success');
        badge.classList.add('bg-secondary');
    }

    private disableVoteButtons(): void {
        const buttons = this.element.querySelectorAll<HTMLButtonElement>('.vote-btn');
        buttons.forEach((button) => {
            button.disabled = true;
        });
    }

    private sendCloseRequest(): void {
        const recommendationIdElement = this.element.querySelector('[data-recommendation-id]');
        if (!recommendationIdElement) return;

        const recommendationId = parseInt(recommendationIdElement.getAttribute('data-recommendation-id') || '', 10);
        if (isNaN(recommendationId)) return;

        fetch('/PanelPage/EditRecommendation', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                Id: recommendationId,
                IsExecuted: true,
                Explanation: 'Aanbeveling is automatisch gesloten op basis van de einddatum.',
            }),
        }).catch((error) => {
            console.error('Error updating recommendation:', error);
        });
    }

    private updateCountdownText(element: HTMLElement, timeLeft: number): void {
        const days = Math.floor(timeLeft / (1000 * 60 * 60 * 24));
        const hours = Math.floor((timeLeft % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
        const minutes = Math.floor((timeLeft % (1000 * 60 * 60)) / (1000 * 60));
        const seconds = Math.floor((timeLeft % (1000 * 60)) / 1000);

        let text = 'Actief - ';
        if (days > 0) text += `${days}d `;
        if (hours > 0 || days > 0) text += `${hours}u `;
        text += `${minutes}m ${seconds}s`;

        element.textContent = text;
    }
}

export function initializeExplanationToggle(): void {
    document.addEventListener('DOMContentLoaded', () => {
        const executedCheckbox = document.getElementById('IsExecuted') as HTMLInputElement | null;
        const explanationGroup = document.getElementById('explanationGroup');

        if (!executedCheckbox || !explanationGroup) return;

        // Toggle visibility on change
        executedCheckbox.addEventListener('change', () => {
            explanationGroup.style.display = executedCheckbox.checked ? 'block' : 'none';
        });

        // Set initial visibility based on checkbox state
        explanationGroup.style.display = executedCheckbox.checked ? 'block' : 'none';
    });
}

export function initializeCountdownTimers(): void {
    document.querySelectorAll<HTMLElement>('.list-group-item').forEach((element) => {
        new RecommendationTimer(element).start();
    });
}

document.addEventListener('DOMContentLoaded', initializeCountdownTimers);
