document.addEventListener('DOMContentLoaded', () => {
    const form = document.getElementById('invitationForm') as HTMLFormElement;
    const qrCodeImage = document.getElementById('qrCodeImage') as HTMLImageElement;
    const invitationUrlLink = document.getElementById('invitationUrl');
    const securityCodeText = document.getElementById('securityCode');
    const qrCodeWrapper = document.getElementById('qrCodeWrapper'); // For showing the QR code
    const urlAndSecurityCodeWrapper = document.getElementById('urlAndSecurityCodeWrapper'); // For showing the URL


    form.addEventListener('submit', async (event) => {
        if (!form.checkValidity()) {
            event.preventDefault();
            event.stopPropagation();
            form.classList.add('was-validated'); // Bootstrap validation feedback
            return;
        }

        event.preventDefault(); // Only prevent default if form is valid

        const candidateId = (document.getElementById('candidateId') as HTMLInputElement).value;
        const panelId = (document.getElementById('panelId') as HTMLInputElement).value;
        const lotteryId = (document.getElementById('lotteryId') as HTMLInputElement).value;
        const startDate = (document.getElementById('startDate') as HTMLInputElement).value;
        const endDate = (document.getElementById('endDate') as HTMLInputElement).value;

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
                if (data.qrCode) {
                    qrCodeImage.src = `data:image/png;base64,${data.qrCode}`;
                    qrCodeWrapper!.style.display = 'block'; // Ensure it's visible
                } else {
                    console.error('QR Code is undefined. Response:', data);
                    qrCodeImage.alt = 'Failed to generate QR Code';
                }
                invitationUrlLink!.setAttribute('href', data.url);
                invitationUrlLink!.textContent = data.url;
                securityCodeText!.textContent = data.securityCode;
                urlAndSecurityCodeWrapper!.style.display = 'block';
            } else {
                const errorText = await response.text();
                console.error('Failed to generate QR code:', response.statusText, errorText);
            }
        } catch (error) {
            console.error('Error:', error);
        }
    });
});