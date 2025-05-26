document.addEventListener("DOMContentLoaded", () => {
    const container = document.getElementById("contentContainer") as HTMLDivElement;

    // Toggle juiste sectie bij paginabericht
    container.querySelectorAll(".content-type-select").forEach((selectElement) => {
        const block = selectElement.closest(".content-block") as HTMLDivElement;
        const textSection = block.querySelector(".text-section")!;
        const imageSection = block.querySelector(".image-section")!;
        const videoSection = block.querySelector(".video-section")!;
        const documentSection = block.querySelector(".document-section")!;

        const selectedType = (selectElement as HTMLSelectElement).value;

        toggleSections(selectedType, textSection, imageSection, videoSection, documentSection);
    });

    // Wijzig secties als type verandert
    container.addEventListener("change", (e) => {
        const target = e.target as HTMLElement;

        if (!target.classList.contains("content-type-select")) return;

        const selectElement = target as HTMLSelectElement;
        const selectedType = selectElement.value;

        const block = target.closest(".content-block") as HTMLDivElement;
        const textSection = block.querySelector(".text-section")!;
        const imageSection = block.querySelector(".image-section")!;
        const videoSection = block.querySelector(".video-section")!;
        const documentSection = block.querySelector(".document-section")!;

        toggleSections(selectedType, textSection, imageSection, videoSection, documentSection);
    });

    container.addEventListener("click", (e) => {
        const target = e.target as HTMLElement;

        if (target.classList.contains("remove-content")) {
            const block = target.closest(".content-block") as HTMLDivElement;
            if (!block) return;

            // Vraag om bevestiging
            if (confirm("Weet je zeker dat je dit item wilt verwijderen?")) {
                const isDeletedInput = block.querySelector(".is-deleted") as HTMLInputElement;
                if (isDeletedInput) {
                    isDeletedInput.value = "true"; // Markeer als verwijderd
                }

                // Verberg het blok
                block.style.display = "none";
            }
        }
    });
});

function toggleSections(
    type: string,
    text: Element,
    image: Element,
    video: Element,
    documentEl: Element
) {
    text.classList.add("d-none");
    image.classList.add("d-none");
    video.classList.add("d-none");
    documentEl.classList.add("d-none");

    if (type === "TEXT") {
        text.classList.remove("d-none");
    } else if (type === "IMAGE") {
        image.classList.remove("d-none");
    } else if (type === "VIDEO") {
        video.classList.remove("d-none");
    } else if (type === "DOCUMENT") {
        documentEl.classList.remove("d-none");
    }
}