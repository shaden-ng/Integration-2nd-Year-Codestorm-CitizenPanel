document.addEventListener('DOMContentLoaded', function () {
    const deletePanelModalElement = document.getElementById('deletePanelModal');
    if (deletePanelModalElement) {
        deletePanelModalElement.addEventListener('show.bs.modal', function (event: Event) {
            // Cast event to a type that includes relatedTarget and ensure it exists
            const modalEvent = event as Event & { relatedTarget?: HTMLElement };
            const button = modalEvent.relatedTarget;

            if (button) { // Check if relatedTarget (the button) exists
                const panelId = button.getAttribute('data-panel-id');
                const panelName = button.getAttribute('data-panel-name');

                const modalTitle = deletePanelModalElement.querySelector('.modal-title') as HTMLElement | null;
                const panelNameSpan = deletePanelModalElement.querySelector('#panelNameToDelete') as HTMLElement | null;
                const panelIdInput = deletePanelModalElement.querySelector('#panelIdToDelete') as HTMLInputElement | null;

                if (modalTitle) {
                    modalTitle.textContent = 'Bevestig Verwijdering van Panel: ' + (panelName || '');
                }
                if (panelNameSpan) {
                    panelNameSpan.textContent = panelName || '';
                }
                if (panelIdInput) {
                    panelIdInput.value = panelId || '';
                }
            }
        });
    }
});
