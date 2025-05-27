"use strict";
var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) {
        return value instanceof P ? value : new P(function (resolve) {
            resolve(value);
        });
    }

    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) {
            try {
                step(generator.next(value));
            } catch (e) {
                reject(e);
            }
        }

        function rejected(value) {
            try {
                step(generator["throw"](value));
            } catch (e) {
                reject(e);
            }
        }

        function step(result) {
            result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected);
        }

        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
document.addEventListener('DOMContentLoaded', () => __awaiter(void 0, void 0, void 0, function* () {
    const form = document.getElementById('invitationForm');
    const qrCodeImage = document.getElementById('qrCodeImage');
    const invitationUrlLink = document.getElementById('invitationUrl');
    const securityCodeText = document.getElementById('securityCode');
    const qrCodeWrapper = document.getElementById('qrCodeWrapper'); // For showing the QR code
    const urlAndSecurityCodeWrapper = document.getElementById('urlAndSecurityCodeWrapper'); // For showing the URL
    // Fetch and populate dropdowns
    const populateDropdown = (url, dropdownId) => __awaiter(void 0, void 0, void 0, function* () {
        const response = yield fetch(url);
        const data = yield response.json();
        console.log(`Data for ${dropdownId}:`, data); // Add logging to verify data
        const dropdown = document.getElementById(dropdownId);
        if (dropdown) {
            data.forEach((item) => {
                const option = document.createElement('option');
                option.value = item.id.toString();
                option.textContent = item.name;
                dropdown.appendChild(option);
            });
        }
    });
    yield Promise.all([
        populateDropdown('/api/candidates', 'candidateId'),
        populateDropdown('/api/panels', 'panelId'),
        populateDropdown('/api/lotteries', 'lotteryId')
    ]);
    if (form) {
        form.addEventListener('submit', (event) => __awaiter(void 0, void 0, void 0, function* () {
            var _a, _b, _c, _d, _e;
            if (!form.checkValidity()) {
                event.preventDefault();
                event.stopPropagation();
                form.classList.add('was-validated'); // Bootstrap validation feedback
                return;
            }
            event.preventDefault(); // Only prevent default if form is valid
            const candidateId = (_a = document.getElementById('candidateId')) === null || _a === void 0 ? void 0 : _a.value;
            const panelId = (_b = document.getElementById('panelId')) === null || _b === void 0 ? void 0 : _b.value;
            const lotteryId = (_c = document.getElementById('lotteryId')) === null || _c === void 0 ? void 0 : _c.value;
            const startDate = (_d = document.getElementById('startDate')) === null || _d === void 0 ? void 0 : _d.value;
            const endDate = (_e = document.getElementById('endDate')) === null || _e === void 0 ? void 0 : _e.value;
            if (!candidateId || !panelId || !lotteryId || !startDate || !endDate) {
                console.error('One or more form fields are missing.');
                return;
            }
            const invitation = {
                CandidateId: parseInt(candidateId),
                PanelId: parseInt(panelId),
                LotteryId: parseInt(lotteryId),
                Period: {
                    StartDate: new Date(startDate).toISOString(),
                    EndDate: new Date(endDate).toISOString()
                },
                Status: "ACTIVE" // Ensure this matches one of the valid enum values
            };
            console.log(invitation);
            try {
                const response = yield fetch('/api/invitations', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json'
                    },
                    body: JSON.stringify(invitation)
                });
                if (response.ok) {
                    const data = yield response.json();
                    console.log("API Response:", data);
                    if (data.qrCode && qrCodeImage && qrCodeWrapper) {
                        qrCodeImage.src = `data:image/png;base64,${data.qrCode}`;
                        qrCodeWrapper.style.display = 'block'; // Ensure it's visible
                    } else {
                        console.error('QR Code is undefined or elements are missing. Response:', data);
                        if (qrCodeImage)
                            qrCodeImage.alt = 'Failed to generate QR Code';
                    }
                    if (invitationUrlLink) {
                        invitationUrlLink.setAttribute('href', data.url);
                        invitationUrlLink.textContent = data.url;
                    }
                    if (securityCodeText)
                        securityCodeText.textContent = data.securityCode;
                    if (urlAndSecurityCodeWrapper)
                        urlAndSecurityCodeWrapper.style.display = 'block';
                } else {
                    const errorText = yield response.text();
                    console.error('Failed to generate QR code:', response.statusText, errorText);
                }
            } catch (error) {
                console.error('Error:', error);
            }
        }));
    }
}));
