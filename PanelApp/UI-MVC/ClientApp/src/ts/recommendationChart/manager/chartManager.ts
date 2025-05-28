import { Chart, registerables } from 'chart.js';
import { ChartData } from '../types/chartTypes';

Chart.register(...registerables);

export function initBarChart(ctx: CanvasRenderingContext2D, data: ChartData): void {
    const labels: string[] = [];
    const values: number[] = [];
    const backgroundColors: string[] = [];

    if (data.voteType === 'OPINION') {
        labels.push('Eens', 'Neutraal', 'Oneens');
        values.push(data.agree ?? 0, data.neutral ?? 0, data.disagree ?? 0);
        backgroundColors.push(
            'rgba(40, 167, 69, 0.7)',
            'rgba(108, 117, 125, 0.7)',
            'rgba(220, 53, 69, 0.7)'
        );
    } else if (data.voteType === 'MAJORITY') {
        labels.push('Voor', 'Tegen');
        values.push(data.supporter ?? 0, data.opposition ?? 0);
        backgroundColors.push(
            'rgba(23, 162, 184, 0.7)',
            'rgba(255, 193, 7, 0.7)'
        );
    }

    new Chart(ctx, {
        type: 'bar',
        data: {
            labels,
            datasets: [{
                label: 'Stemmen',
                data: values,
                backgroundColor: backgroundColors,
                borderColor: backgroundColors.map(color => color.replace('0.7', '1')),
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
}

export function initPieChart(ctx: CanvasRenderingContext2D, data: ChartData): void {
    const labels = ['Eens', 'Neutraal', 'Oneens'];
    const values = [data.agree ?? 0, data.neutral ?? 0, data.disagree ?? 0];
    const backgroundColors = [
        'rgba(75, 192, 192, 0.7)',
        'rgba(169, 169, 169, 0.7)',
        'rgba(255, 99, 132, 0.7)'
    ];

    new Chart(ctx, {
        type: 'pie',
        data: {
            labels,
            datasets: [{
                data: values,
                backgroundColor: backgroundColors,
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
}

export function initMajorityBarChart(ctx: CanvasRenderingContext2D, data: ChartData): void {
    const labels = ['Voorstander', 'Tegenstander'];
    const values = [data.supporter ?? 0, data.opposition ?? 0];
    const backgroundColors = [
        'rgba(54, 162, 235, 0.7)',
        'rgba(255, 99, 132, 0.7)'
    ];

    new Chart(ctx, {
        type: 'bar',
        data: {
            labels,
            datasets: [{
                label: 'Aantal stemmen',
                data: values,
                backgroundColor: backgroundColors,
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