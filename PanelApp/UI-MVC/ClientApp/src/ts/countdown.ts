// countdown.ts
type CountdownElement = HTMLElement & {
    dataset: {
        enddate: string;
    };
};

class RecommendationTimer {
    private timerId?: number;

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

        if (timeLeft <= 0) {
            this.stop();
            this.markAsClosed(badge);
            this.disableVoteButtons();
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
        buttons.forEach(button => {
            button.disabled = true;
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

export function initializeCountdownTimers(): void {
    document.querySelectorAll<HTMLElement>('.list-group-item').forEach(element => {
        new RecommendationTimer(element).start();
    });
}

// Initialize when DOM is loaded
document.addEventListener('DOMContentLoaded', initializeCountdownTimers);

// Export for unit tests
if (typeof module !== 'undefined' && module.exports) {
    module.exports = {
        initializeCountdownTimers,
        RecommendationTimer
    };
}