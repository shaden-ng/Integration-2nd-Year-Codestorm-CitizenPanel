import { DrawnPanelResponse } from '../types/panelmemberTypes';

export async function drawPanelMembers(panelId: string): Promise<DrawnPanelResponse> {
    try {
        const response = await fetch(`/api/Panels/Draw?panelId=${encodeURIComponent(panelId)}`, {
            method: 'POST'
        });

        if (!response.ok) {
            return { success: false, error: `HTTP error! status: ${response.status}` };
        }

        const data = await response.json();
        return { success: true, data };
    } catch (error) {
        console.error('Error during fetch', error);
        return { success: false, error: 'Failed to fetch panel members' };
    }
}