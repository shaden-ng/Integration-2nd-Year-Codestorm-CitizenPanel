// import { setupStartCountdown } from '../manager/uiManager';
import { setupEndCountdown } from './secondCountdown';

export function initializeAllCountdowns(): void {
    document.querySelectorAll<HTMLElement>('.list-group-item').forEach(item => {
        // setupStartCountdown(item);
        setupEndCountdown(item);
    });
}

document.addEventListener('DOMContentLoaded', initializeAllCountdowns);

window.addEventListener('load', () => {
    setTimeout(initializeAllCountdowns, 1000);
});