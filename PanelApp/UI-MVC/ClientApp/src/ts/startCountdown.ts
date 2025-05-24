import { RecommendationTimer } from './countdown';
import { initializeExplanationToggle } from './countdown';

type StartCountdownElement = HTMLElement & {
    dataset: {
        startdate: string;
    };
};

class StartCountdownTimer {
    private timerId?: number;

    constructor(private element: HTMLElement) {}

    public start(): void {
        const badge = this.element.querySelector('.countdown-start-badge') as StartCountdownElement;
        if (!badge || !badge.dataset.startdate) return;

        const startDate = new Date(badge.dataset.startdate);
        if (isNaN(startDate.getTime())) {
            console.error('Invalid start date format', badge.dataset.startdate);
            return;
        }

        this.update(badge, startDate);
        this.timerId = window.setInterval(() => this.update(badge, startDate), 1000);
    }

    private update(badge: HTMLElement, startDate: Date): void {
        const now = new Date();
        const timeLeft = startDate.getTime() - now.getTime();

        if (timeLeft <= 0) {
            this.stop();
            badge.remove(); // Verwijder de 'start' timer
            this.activateEndDateCountdown(this.element); // Activeer jouw bestaande einddatum-timer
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

    private activateEndDateCountdown(element: HTMLElement): void {
        const recommendation = this.element.closest<HTMLElement>('.list-group-item');
        if (!recommendation) return;

        const endDateBadge = recommendation.querySelector<HTMLElement>('.countdown-badge');
        if (!endDateBadge) return;

        const endDateStr = endDateBadge.dataset.enddate;
        if (!endDateStr) return;

        const endDate = new Date(endDateStr);
        if (isNaN(endDate.getTime())) return;

        // Hergebruik jouw originele RecommendationTimer
        const timer = new RecommendationTimer(recommendation);
        timer.start();
    }

    private updateCountdownText(element: HTMLElement, timeLeft: number): void {
        const days = Math.floor(timeLeft / (1000 * 60 * 60 * 24));
        const hours = Math.floor((timeLeft % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
        const minutes = Math.floor((timeLeft % (1000 * 60 * 60)) / (1000 * 60));
        const seconds = Math.floor((timeLeft % (1000 * 60)) / 1000);

        let text = 'Opent over: ';
        if (days > 0) text += `${days}d `;
        if (hours > 0 || days > 0) text += `${hours}u `;
        if (minutes > 0 || hours > 0 || days > 0) text += `${minutes}m `;
        text += `${seconds}s`;

        element.textContent = text;
    }
}

export function initializeStartCountdownTimers(): void {
    document.querySelectorAll<HTMLElement>('.list-group-item').forEach(element => {
        new StartCountdownTimer(element).start();
    });
}

document.addEventListener('DOMContentLoaded', () => {
    initializeExplanationToggle();
});
document.addEventListener('DOMContentLoaded', initializeStartCountdownTimers);