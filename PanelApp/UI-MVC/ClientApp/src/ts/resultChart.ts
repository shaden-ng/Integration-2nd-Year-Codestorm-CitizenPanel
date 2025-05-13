import { Chart, registerables } from 'chart.js';
Chart.register(...registerables);

document.addEventListener('DOMContentLoaded', () => {
    document.querySelectorAll<HTMLCanvasElement>('.chart-canvas').forEach(canvas => {
        const voteType = canvas.dataset.votetype;

        const ctx = canvas.getContext('2d');
        if (!ctx || !voteType) return;

        if (voteType === 'OPINION') {
            const agree = parseInt(canvas.dataset.agree || '0');
            const neutral = parseInt(canvas.dataset.neutral || '0');
            const disagree = parseInt(canvas.dataset.disagree || '0');

            new Chart(ctx, {
                type: 'pie',
                data: {
                    labels: ['Eens', 'Neutraal', 'Oneens'],
                    datasets: [{
                        data: [agree, neutral, disagree],
                        backgroundColor: [
                            'rgba(75, 192, 192, 0.7)',    // Eens - groen
                            'rgba(169, 169, 169, 0.7)',   // Neutraal - grijs
                            'rgba(255, 99, 132, 0.7)'     // Oneens - rood
                        ],
                        borderWidth: 1
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            position: 'bottom'
                        },
                        title: {
                            display: true,
                            text: 'Opinie Stemverdeling',
                            font: { size: 16 }
                        }
                    }
                }
            });

        } else if (voteType === 'MAJORITY') {
            const supporter = parseInt(canvas.dataset.supporter || '0');
            const opposition = parseInt(canvas.dataset.opposition || '0');

            new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: ['Voorstander', 'Tegenstander'],
                    datasets: [{
                        label: 'Aantal stemmen',
                        data: [supporter, opposition],
                        backgroundColor: [
                            'rgba(54, 162, 235, 0.7)',  // Voorstander - blauw
                            'rgba(255, 99, 132, 0.7)'   // Tegenstander - rood
                        ],
                        borderWidth: 1
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        y: {
                            beginAtZero: true,
                            ticks: {
                                stepSize: 1
                            }
                        }
                    },
                    plugins: {
                        legend: {
                            display: false
                        },
                        title: {
                            display: true,
                            text: 'Meerderheid Stemverdeling',
                            font: { size: 16 }
                        }
                    }
                }
            });
        }
    });
});
