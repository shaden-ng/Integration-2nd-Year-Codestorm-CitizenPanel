import { ContentSectionClasses, ContentType } from "../types/contentTypes";

export function toggleSections(
    selectedType: ContentType,
    sections: ContentSectionClasses
): void {
    const { textSection, imageSection, videoSection, documentSection } = sections;

    [textSection, imageSection, videoSection, documentSection].forEach((section) =>
        section.classList.add("d-none")
    );

    switch (selectedType) {
        case "TEXT":
            textSection.classList.remove("d-none");
            break;
        case "IMAGE":
            imageSection.classList.remove("d-none");
            break;
        case "VIDEO":
            videoSection.classList.remove("d-none");
            break;
        case "DOCUMENT":
            documentSection.classList.remove("d-none");
            break;
    }
}

export function setupTypeChangeEvent(
    selectElement: HTMLSelectElement,
    sections: ContentSectionClasses
): void {
    selectElement.addEventListener("change", () => {
        const selectedType = selectElement.value as ContentType;
        toggleSections(selectedType, sections);
    });
}