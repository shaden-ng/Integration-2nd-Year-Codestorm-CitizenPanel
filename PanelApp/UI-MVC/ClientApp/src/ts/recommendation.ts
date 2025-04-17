let recommendationIndex: number = 1;

document.getElementById('addRecommendationButton')?.addEventListener('click', addRecommendation);

export function addRecommendation(): void {
    const container = document.getElementById('recommendations');
    if (!container) return;

    const newItem = document.createElement('div');
    newItem.className = 'recommendation-item mt-2';
    newItem.innerHTML = `
        <label>Titel</label>
        <input type="text" name="Recommendations[${recommendationIndex}].Title" class="form-control" />
        <label>Beschrijving</label>
        <input type="text" name="Recommendations[${recommendationIndex}].Description" class="form-control" />
        <button type="submit" class="btn btn-primary">stemmen</button>
    `;
 
    container.appendChild(newItem);
    recommendationIndex++;
}
