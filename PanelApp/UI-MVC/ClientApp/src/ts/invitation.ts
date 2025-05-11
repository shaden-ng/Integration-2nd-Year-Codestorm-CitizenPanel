document.addEventListener('DOMContentLoaded', async () => {
    const form = document.getElementById('invitationForm') as HTMLFormElement | null;
    const qrCodeImage = document.getElementById('qrCodeImage') as HTMLImageElement | null;
    const invitationUrlLink = document.getElementById('invitationUrl');
    const securityCodeText = document.getElementById('securityCode');
    const qrCodeWrapper = document.getElementById('qrCodeWrapper'); // For showing the QR code
    const urlAndSecurityCodeWrapper = document.getElementById('urlAndSecurityCodeWrapper'); // For showing the URL

    // Fetch and populate dropdowns
    const populateDropdown = async (url: string, dropdownId: string): Promise<void> => {
        const response = await fetch(url);
        const data = await response.json();
        const dropdown = document.getElementById(dropdownId) as HTMLSelectElement | null;

        if (dropdown) {
            data.forEach((item: any) => {
                const option = document.createElement('option');
                option.value = item.id.toString();
                
                if (item.name && item.name.firstName) {
                    option.textContent = `${item.name.firstName} ${item.name.lastName}`;
                }
                else {
                    option.textContent = item.name || `Item ${item.id}`;
                }

                dropdown.appendChild(option);
            });
        }
    };

    await Promise.all([
        populateDropdown('/api/candidates', 'candidateId'),
        populateDropdown('/api/panels', 'panelId'),
        populateDropdown('/api/lotteries', 'lotteryId')
    ]);

    if (form) {
        form.addEventListener('submit', async (event) => {
            if (!form.checkValidity()) {
                event.preventDefault();
                event.stopPropagation();
                form.classList.add('was-validated'); // Bootstrap validation feedback
                return;
            }

            event.preventDefault(); // Only prevent default if form is valid

            const candidateId = (document.getElementById('candidateId') as HTMLSelectElement | null)?.value;
            const panelId = (document.getElementById('panelId') as HTMLSelectElement | null)?.value;
            const lotteryId = (document.getElementById('lotteryId') as HTMLSelectElement | null)?.value;
            const startDate = (document.getElementById('startDate') as HTMLInputElement | null)?.value;
            const endDate = (document.getElementById('endDate') as HTMLInputElement | null)?.value;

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
                Status: "ACTIVE"  // Ensure this matches one of the valid enum values
            };

            console.log(invitation);

            try {
                const response = await fetch('/api/invitations', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json'
                    },
                    body: JSON.stringify(invitation)
                });

                if (response.ok) {
                    const data = await response.json();
                    console.log("API Response:", data);
                    if (data.qrCode && qrCodeImage && qrCodeWrapper) {
                        qrCodeImage.src = `data:image/png;base64,${data.qrCode}`;
                        qrCodeWrapper.style.display = 'block'; // Ensure it's visible
                    } else {
                        console.error('QR Code is undefined or elements are missing. Response:', data);
                        if (qrCodeImage) qrCodeImage.alt = 'Failed to generate QR Code';
                    }
                    if (invitationUrlLink) {
                        invitationUrlLink.setAttribute('href', data.url);
                        invitationUrlLink.textContent = data.url;
                    }
                    if (securityCodeText) securityCodeText.textContent = data.securityCode;
                    if (urlAndSecurityCodeWrapper) urlAndSecurityCodeWrapper.style.display = 'block';
                } else {
                    const errorText = await response.text();
                    console.error('Failed to generate QR code:', response.statusText, errorText);
                }
            } catch (error) {
                console.error('Error:', error);
            }
        });
    }
});