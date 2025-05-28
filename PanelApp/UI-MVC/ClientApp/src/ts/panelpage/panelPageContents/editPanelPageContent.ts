import { toggleSections, setupTypeChangeEvent } from "../utils/contentUtils";
import { ContentType } from "../types/contentTypes";

document.addEventListener("DOMContentLoaded", () => {
    const container = document.getElementById("contentContainer") as HTMLDivElement;
    
    container.querySelectorAll(".content-type-select").forEach((selectElement) => {
        const block = selectElement.closest(".content-block") as HTMLDivElement;
        const sections = getSectionsFromBlock(block);
        const selectedType = (selectElement as HTMLSelectElement).value as ContentType;

        toggleSections(selectedType, sections);

        setupTypeChangeEvent(selectElement as HTMLSelectElement, sections);
    });
    
    container.addEventListener("click", (e) => {
        const target = e.target as HTMLElement;

        if (target.classList.contains("remove-content")) {
            const block = target.closest(".content-block") as HTMLDivElement;

            if (confirm("Weet je zeker dat je dit item wilt verwijderen?")) {
                const isDeletedInput = block.querySelector(".is-deleted") as HTMLInputElement;
                if (isDeletedInput) {
                    isDeletedInput.value = "true";
                }

                block.style.display = "none";
            }
        }
    });
});

function getSectionsFromBlock(block: HTMLDivElement): any {
    return {
        textSection: block.querySelector(".text-section")!,
        imageSection: block.querySelector(".image-section")!,
        videoSection: block.querySelector(".video-section")!,
        documentSection: block.querySelector(".document-section")!,
    };
}