import { CriteriaManager } from "../manager/criteriaManager";

const manager = new CriteriaManager();

document.addEventListener("DOMContentLoaded", () => {
    const addButton = document.getElementById("addCriteriaBtn");
    addButton?.addEventListener("click", () => manager.addCriteria());
    
    document.addEventListener("click", (e) => {
        const target = e.target as HTMLElement;
        if (target.classList.contains("add-answer-btn")) {
            const index = parseInt(target.getAttribute("data-criteria-index")!);
            manager.addAnswerOption(index);
        }
    });
});