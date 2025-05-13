import { Chart, registerables } from 'chart.js';
Chart.register(...registerables);
document.addEventListener('DOMContentLoaded', () => {
    document.querySelectorAll('.chart-canvas').forEach(canvas => {
        const voteType = canvas.dataset.votetype;
        const data = JSON.parse(canvas.dataset.chartdata || '{}');
        const ctx = canvas.getContext('2d');
        if (!ctx)
            return;
        if (voteType === 'Opinion') {
            new Chart(ctx, {
                type: 'pie',
                data: {
                    labels: ['Neutraal', 'Eens', 'Oneens'],
                    datasets: [{
                            data: data.values,
                            backgroundColor: [
                                'rgba(169, 169, 169, 0.7)',
                                'rgba(75, 192, 192, 0.7)',
                                'rgba(255, 99, 132, 0.7)'
                            ],
                            borderWidth: 1
                        }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        title: {
                            display: true,
                            text: 'Opinie Stemverdeling'
                        }
                    }
                }
            });
        }
        else if (voteType === 'Majority') {
            new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: ['Voorstander', 'Tegenstander'],
                    datasets: [{
                            label: 'Aantal stemmen',
                            data: data.values,
                            backgroundColor: [
                                'rgba(54, 162, 235, 0.7)',
                                'rgba(255, 99, 132, 0.7)'
                            ],
                            borderWidth: 1
                        }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        y: {
                            beginAtZero: true
                        }
                    },
                    plugins: {
                        title: {
                            display: true,
                            text: 'Meerderheid Stemverdeling'
                        }
                    }
                }
            });
        }
    });
});
