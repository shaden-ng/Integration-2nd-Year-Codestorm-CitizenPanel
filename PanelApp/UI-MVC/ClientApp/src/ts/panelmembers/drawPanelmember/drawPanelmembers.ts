import { drawPanelMembers } from '../restclient/drawPanelmemberRestclient';
import { fillMembersList } from '../utils/drawPanelmemberUtils';

document.addEventListener("DOMContentLoaded", () => {
    const button = document.getElementById("drawButton");

    if (!button) {
        console.error("Draw button not found");
        return;
    }

    button.addEventListener("click", async () => {
        const panelId = button.getAttribute("value");

        if (!panelId) {
            console.error("Panel ID is missing");
            return;
        }

        console.log("Button clicked, fetching panel members...");

        const result = await drawPanelMembers(panelId);

        if (result.success && result.data) {
            fillMembersList(result.data);
            console.log("Panel members drawn successfully");
        } else {
            console.error("Failed to draw panel members:", result.error || "Unknown error");
        }
    });
});