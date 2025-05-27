import { SubmunicipalityManager } from "../manager/submuncipality";

document.addEventListener("DOMContentLoaded", () => {
    const manager = new SubmunicipalityManager(
        "municipalities",
        "submunicipalitiesListContainer",
        "ideal",
        "submunicipalitiesLabel"
    );
    manager.init();
});