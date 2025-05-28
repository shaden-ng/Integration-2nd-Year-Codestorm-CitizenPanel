import { UnknownCharacteristic } from "../types/participateTypes";

export async function fetchUnknownCharacteristics(panelId: string): Promise<UnknownCharacteristic[]> {
    const response = await fetch(`/api/invitations/${panelId}/UnknownCitizenCharacteristics`, {
        method: 'GET',
        headers: {
            Accept: 'application/json',
            'Content-Type': 'application/json',
        },
    });

    if (!response.ok) {
        throw new Error(`Error fetching characteristics: ${response.statusText}`);
    }

    return await response.json();
}