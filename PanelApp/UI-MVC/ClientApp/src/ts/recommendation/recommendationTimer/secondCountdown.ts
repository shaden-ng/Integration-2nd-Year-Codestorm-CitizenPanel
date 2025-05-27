import { formatCountdown } from '../utils/recommendationUtils';
import { closeRecommendation } from '../restclient/recommendationRestclient';

export function setupEndCountdown(element: HTMLElement): void {
    const badge = element.querySelector('.countdown-badge') as HTMLElement & { dataset: { enddate: string } };
    if (!badge || !badge.dataset.enddate) return;

    const endDate = new Date(badge.dataset.enddate);
    if (isNaN(endDate.getTime())) return;

    const timerId = window.setInterval(() => {
        const now = new Date();
        const timeLeft = endDate.getTime() - now.getTime();

        if (timeLeft <= 0) {
            clearInterval(timerId);
            badge.textContent = 'Afgesloten';
            badge.classList.replace('bg-success', 'bg-secondary');

            const buttons = element.querySelectorAll<HTMLButtonElement>('.vote-btn');
            buttons.forEach(btn => btn.disabled = true);

            const recIdEl = element.querySelector('[data-recommendation-id]');
            if (recIdEl) {
                const recId = parseInt(recIdEl.getAttribute('data-recommendation-id') || '', 10);
                if (!isNaN(recId)) closeRecommendation(recId);
            }
        } else {
            badge.textContent = 'Actief - ' + formatCountdown(timeLeft);
        }
    }, 1000);
}