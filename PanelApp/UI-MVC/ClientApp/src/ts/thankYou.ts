"use strict";
document.addEventListener('DOMContentLoaded', function () {
    const closeButton = document.getElementById('closeButton');
    if (closeButton) {
        closeButton.addEventListener('click', function () {
            window.location.href = '/';
        });
    }
});
