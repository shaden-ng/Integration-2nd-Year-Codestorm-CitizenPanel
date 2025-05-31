import { SubmunicipalityManager } from "../manager/panelManager";

document.addEventListener("DOMContentLoaded", () => {
    const manager = new SubmunicipalityManager(
        "municipalities",
        "submunicipalitiesListContainer",
        "ideal",
        "submunicipalitiesLabel"
    );
    manager.init();
});