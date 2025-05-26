// wwwroot/js/progressChart.ts
import { Chart, registerables } from 'chart.js';

Chart.register(...registerables);

document.addEventListener('DOMContentLoaded', () => {
    document.querySelectorAll('.chart-canvas').forEach((canvasElement) => {
        const canvas = canvasElement as HTMLCanvasElement;
        const ctx = canvas.getContext('2d');

        if (!ctx) {
            console.error('Canvas context niet gevonden');
            return;
        }

        const voteType = canvas.dataset.votetype;

        let labels: string[] = [];
        let data: number[] = [];
        let backgroundColor: string[] = [];

        if (voteType === 'OPINION') {
            labels = ['Eens', 'Neutraal', 'Oneens'];
            data = [
                parseInt(canvas.dataset.agree || '0', 10),
                parseInt(canvas.dataset.neutral || '0', 10),
                parseInt(canvas.dataset.disagree || '0', 10)
            ];
            backgroundColor = [
                'rgba(40, 167, 69, 0.7)',     // Eens
                'rgba(108, 117, 125, 0.7)',   // Neutraal
                'rgba(220, 53, 69, 0.7)'      // Oneens
            ];
        } else if (voteType === 'MAJORITY') {
            labels = ['Voor', 'Tegen'];
            data = [
                parseInt(canvas.dataset.supporter || '0', 10),
                parseInt(canvas.dataset.opposition || '0', 10)
            ];
            backgroundColor = [
                'rgba(23, 162, 184, 0.7)',   // Voor
                'rgba(255, 193, 7, 0.7)'     // Tegen
            ];
        } else {
            console.warn(`Onbekend votetype: ${voteType}`);
            return;
        }

        new Chart(ctx, {
            type: 'bar',
            data: {
                labels,
                datasets: [{
                    label: 'Stemmen',
                    data,
                    backgroundColor,
                    borderColor: backgroundColor.map(color => color.replace('0.7', '1')),
                    borderWidth: 1
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: {
                        display: false
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        ticks: {
                            precision: 0
                        }
                    }
                }
            }
        });
    });
});