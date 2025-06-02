import { Characteristic } from '../types/characteristicTypes';

async function getCharacteristics(panelId: string): Promise<Characteristic[]> {
    const response = await fetch(`/api/invitations/${panelId}/CitizenCharacteristics`, {
        method: 'GET',
        headers: {
            Accept: 'application/json',
            'Content-Type': 'application/json',
        },
    });

    if (!response.ok) {
        throw new Error('Failed to fetch characteristics');
    }

    return await response.json();
}

export default  {
    getCharacteristics,
};