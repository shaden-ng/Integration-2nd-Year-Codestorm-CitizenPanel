export async function closeRecommendation(recommendationId: number): Promise<void> {
    try {
        await fetch('/PanelPage/EditRecommendation', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                Id: recommendationId,
                IsExecuted: true,
                Explanation: 'Aanbeveling is automatisch gesloten op basis van de einddatum.',
            }),
        });
    } catch (error) {
        console.error('Error updating recommendation:', error);
    }
}

export async function deleteRecommendation(recommendationId: number): Promise<void> {
    const response = await fetch(`/PanelPage/DeleteRecommendation/${recommendationId}`, {
        method: 'DELETE'
    });

    if (!response.ok) throw new Error('Verwijderen mislukt');
}