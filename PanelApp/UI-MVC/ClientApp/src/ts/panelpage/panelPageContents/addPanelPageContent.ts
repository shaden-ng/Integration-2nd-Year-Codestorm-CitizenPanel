import { toggleSections, setupTypeChangeEvent } from "../utils/contentUtils"

let contentIndex: number = 0;

document.addEventListener("DOMContentLoaded", () => {
    const container = document.getElementById("contentContainer") as HTMLDivElement;
    const addBtn = document.getElementById("addContentBtn") as HTMLButtonElement;
    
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

    setupEventListeners(block);

    return block;
}

function setupEventListeners(block: HTMLDivElement): void {
    const select = block.querySelector(".content-type-select") as HTMLSelectElement;
    const sections: any = {
        textSection: block.querySelector(".text-section")!,
        imageSection: block.querySelector(".image-section")!,
        videoSection: block.querySelector(".video-section")!,
        documentSection: block.querySelector(".document-section")!,
    };
    
    toggleSections("TEXT", sections);
    
    setupTypeChangeEvent(select, sections);
}

document.getElementById("contentContainer")?.addEventListener("click", (e) => {
    const target = e.target as HTMLElement;

    if (target.classList.contains("remove-content")) {
        const block = target.closest(".content-block") as HTMLDivElement;
        block?.remove();
    }
});