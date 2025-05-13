"use strict";
document.addEventListener('DOMContentLoaded', function () {
    const btnJa = document.getElementById('btnJa');
    const btnNee = document.getElementById('btnNee');
    const detailsForm = document.getElementById('detailsForm');
    const submitBtn = document.getElementById('submitBtn');
    const thankYouModal = document.getElementById('thankYouModal');
    if (btnJa && btnNee && detailsForm && submitBtn) { // Ensure elements exist
        btnJa.addEventListener('click', function () {
            detailsForm.style.display = 'block';
            submitBtn.style.display = 'block';
        });
        btnNee.addEventListener('click', function () {
            // @ts-ignore
            const thankYouModal = new bootstrap.Modal(document.getElementById('thankYouModal'));
            thankYouModal.show();
        });
    }
});
