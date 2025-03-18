document.addEventListener('DOMContentLoaded', function () {
    // @ts-ignore
    const submitParticipation = new bootstrap.Modal(document.getElementById('submitParticipation'));

    // Show the modal immediately when the page loads
    submitParticipation.show();

    // Button to navigate to the panel
    const navigateButton = document.getElementById('navigateToPanelButton');
    if (navigateButton) {
        navigateButton.addEventListener('click', function () {
            window.location.href = '/Panel/Participate';
        });
    }
});