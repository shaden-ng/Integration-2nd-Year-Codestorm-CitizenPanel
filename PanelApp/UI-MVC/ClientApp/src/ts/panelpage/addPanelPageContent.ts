let contentIndex: number = 0;

document.addEventListener("DOMContentLoaded", () => {
    const container = document.getElementById("contentContainer") as HTMLDivElement;
    const addBtn = document.getElementById("addContentBtn") as HTMLButtonElement;

    // Voeg standaard 1 leeg blok toe
    container.appendChild(createContentBlock(contentIndex));
    contentIndex++;

    addBtn.addEventListener("click", () => {
        container.appendChild(createContentBlock(contentIndex));
        contentIndex++;
    });
});

function createContentBlock(index: number): HTMLDivElement {
    const block = document.createElement("div");
    block.classList.add("mb-3", "border", "p-3", "rounded", "content-block");

    block.innerHTML = `
        <label>Type</label>
        <select name="Contents[${index}].Type" class="form-select mb-2 content-type-select">
            <option value="TEXT">Tekst</option>
            <option value="IMAGE">Afbeelding</option>
            <option value="VIDEO">Video</option>
            <option value="DOCUMENT">Document</option>
        </select>

        <div class="text-section">
            <label>Tekst</label>
            <textarea name="Contents[${index}].Data" class="form-control"></textarea>
        </div>

        <div class="image-section d-none">
            <label>Afbeelding uploaden</label>
            <input type="file" name="Contents[${index}].File" accept="image/*" class="form-control" />
        </div>

        <div class="video-section d-none">
            <label>Video uploaden</label>
            <input type="file" name="Contents[${index}].File" accept="video/mp4" class="form-control" />
        </div>

        <div class="document-section d-none">
            <label>Document uploaden</label>
            <input type="file" name="Contents[${index}].File" accept=".pdf,.doc,.docx,.txt" class="form-control" />
        </div>
        
       <div class="mb-3">
            <label>Zichtbaarheid</label>
            <select name="Contents[${index}].Visibility" class="form-select">
                <option value="0">Alleen panelleden</option>
                <option value="1">Alleen planningsgroep</option>
                <option value="2">Iedereen (publiek)</option>
            </select>
        </div>

        <button type="button" class="btn btn-danger btn-sm mt-2 remove-content">Verwijder</button>
    `;

    setupChangeEvent(block);
    return block;
}

function setupChangeEvent(block: HTMLDivElement): void {
    const select = block.querySelector(".content-type-select") as HTMLSelectElement;
    const textSection = block.querySelector(".text-section")!;
    const imageSection = block.querySelector(".image-section")!;
    const videoSection = block.querySelector(".video-section")!;
    const documentSection = block.querySelector(".document-section")!;

    select.addEventListener("change", () => {
        textSection.classList.add("d-none");
        imageSection.classList.add("d-none");
        videoSection.classList.add("d-none");
        documentSection.classList.add("d-none");

        if (select.value === "TEXT") {
            textSection.classList.remove("d-none");
        } else if (select.value === "IMAGE") {
            imageSection.classList.remove("d-none");
        } else if (select.value === "VIDEO") {
            videoSection.classList.remove("d-none");
        } else if (select.value === "DOCUMENT") {
            documentSection.classList.remove("d-none");
        }
    });
}

// Verwijderfunctie
document.getElementById("contentContainer")?.addEventListener("click", (e) => {
    if ((e.target as HTMLElement).classList.contains("remove-content")) {
        const block = (e.target as HTMLElement).closest(".content-block");
        if (block) block.remove();
    }
});