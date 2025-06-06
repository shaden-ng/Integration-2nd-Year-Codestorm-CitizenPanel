// import { formatCountdown } from '../utils/recommendationUtils';
// import { CountdownManager } from "./recommendationManager";
//
// export function setupStartCountdown(element: HTMLElement): void {
//     const badge = element.querySelector('.countdown-start-badge') as HTMLElement & { dataset: { startdate: string } };
//     if (!badge || !badge.dataset.startdate) return;
//
//     const startDate = new Date(badge.dataset.startdate);
//     if (isNaN(startDate.getTime())) return;
//
//     const updateFn = (timeLeft: number): void => {
//         badge.textContent = 'Opent over: ' + formatCountdown(timeLeft);
//     };
//
//     const manager = new CountdownManager(element, updateFn);
//     manager.start(startDate);
// }