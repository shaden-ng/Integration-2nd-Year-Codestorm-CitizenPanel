import {
    SubmunicipalityBasic,
    IdealModelApiResponse,
    GroupedSubmunicipalityData
} from "../types/myPanelTypes";

import * as Utils from "../utils/myPanelUtils";
import * as RestClient from "../restclient/myPanelRestclient";

const defaultSubsPlaceholder = "Selecteer een gemeente hierboven om deelgemeentes te tonen.";
const defaultIdealPlaceholder = "Selecteer deelgemeenten en klik 'Selecteer' om het ideaalmodel te genereren.";

export class SubmunicipalityManager {
    private readonly dropdownList: HTMLSelectElement | null;
    private readonly subListContainer: HTMLDivElement | null;
    private readonly idealContainer: HTMLDivElement | null;
    private readonly subLabel: HTMLLabelElement | null;

    constructor(
        dropdownId: string,
        listContainerId: string,
        idealContainerId: string,
        labelId: string
    ) {
        this.dropdownList = document.getElementById(dropdownId) as HTMLSelectElement | null;
        this.subListContainer = document.getElementById(listContainerId) as HTMLDivElement | null;
        this.idealContainer = document.getElementById(idealContainerId) as HTMLDivElement | null;
        this.subLabel = document.getElementById(labelId) as HTMLLabelElement | null;
    }

    public init(): void {
        if (!this.dropdownList) return;

        this.idealContainer?.appendChild(Utils.createPlaceholder(defaultIdealPlaceholder));

        this.dropdownList.addEventListener("change", async () => {
            const selectedCode = this.dropdownList?.value;
            this.clearContainers();

            if (selectedCode && this.subListContainer) {
                this.subListContainer.appendChild(Utils.createPlaceholder("Laden van deelgemeenten..."));
                try {
                    const data = await RestClient.fetchSubmunicipalities(selectedCode);
                    this.populateSubmunicipalityList(data);
                } catch (error) {
                    console.error("Error fetching submunicipalities:", error);
                    this.showError(this.subListContainer, "Fout bij laden van deelgemeenten.");
                }
            } else {
                this.subListContainer?.appendChild(Utils.createPlaceholder(defaultSubsPlaceholder));
            }
        });
    }

    private clearContainers(): void {
        if (this.subListContainer) this.subListContainer.innerHTML = "";
        if (this.idealContainer) {
            this.idealContainer.innerHTML = "";
            this.idealContainer.appendChild(Utils.createPlaceholder(defaultIdealPlaceholder));
        }
        if (this.subLabel) this.subLabel.style.display = "none";
    }

    private showError(container: HTMLDivElement, message: string): void {
        container.innerHTML = `<em class="form-text text-danger d-block text-center">${message}</em>`;
        if (this.subLabel) this.subLabel.style.display = "none";
    }

    private populateSubmunicipalityList(list: SubmunicipalityBasic[]): void {
        if (!this.subListContainer || !list.length) return;

        this.subListContainer.innerHTML = "";

        if (this.subLabel) this.subLabel.style.display = "";

        list.forEach((sub, index) => {
            const div = document.createElement("div");
            div.className = "form-check";

            const input = document.createElement("input");
            input.type = "checkbox";
            input.name = "subs";
            input.value = sub.code;
            input.id = `sub-${sub.code}-${index}`;
            input.className = "form-check-input";

            const label = document.createElement("label");
            label.htmlFor = input.id;
            label.className = "form-check-label";
            label.textContent = sub.name.split(" ").slice(1).join(" ") || sub.name;

            div.appendChild(input);
            div.appendChild(label);
            this.subListContainer?.appendChild(div);
        });

        const button = document.createElement("button");
        button.innerText = "Selecteer";
        button.type = "button";
        button.className = "btn btn-primary mt-3";
        button.id = "submitSelections";

        button.addEventListener("click", () => {
            const selectedValues = Array.from(document.querySelectorAll<HTMLInputElement>('input[name="subs"]:checked'))
                .map(checkbox => checkbox.value);

            this.generateIdealModel(selectedValues);
        });

        this.subListContainer.appendChild(button);
    }

    private generateIdealModel(codeList: string[]): void {
        if (!this.idealContainer) return;
        this.idealContainer.innerHTML = "";

        if (!codeList.length) {
            this.idealContainer.appendChild(Utils.createPlaceholder(defaultIdealPlaceholder));
            return;
        }

        this.idealContainer.appendChild(Utils.createPlaceholder("Ideaalmodel wordt geladen..."));

        RestClient.fetchSubmunicipalityDetails(codeList)
            .then((data) => {
                if (!this.idealContainer) return;
                this.idealContainer.innerHTML = "";
                const totalP = document.createElement("p");
                totalP.className = "fw-bold mt-2 mb-3";
                totalP.innerText = `Totaal aantal mensen in de geselecteerde regio: ${data.total}`;
                this.idealContainer?.appendChild(totalP);

                const groupedData = this.groupSubData(data, data.total);
                this.renderGroupedList(groupedData);
            })
            .catch((error) => {
                console.error("Error generating ideal model:", error);
                this.idealContainer!.innerHTML = '<em class="form-text text-danger d-block text-center">Fout bij genereren van ideaalmodel.</em>';
            });
    }

    private groupSubData(data: IdealModelApiResponse, total: number): GroupedSubmunicipalityData[] {
        const grouped: { [key: string]: GroupedSubmunicipalityData } = {};

        data.subs.forEach(sub => {
            if (!grouped[sub.name]) {
                grouped[sub.name] = { name: sub.name, stats: [] };
            }
            if (sub.male !== undefined) {
                grouped[sub.name].stats.push({
                    label: "mannen",
                    percentage: Math.round((sub.male / total) * 100)
                });
                grouped[sub.name].stats.push({
                    label: "vrouwen",
                    percentage: Math.round(100 - (sub.male / total) * 100)
                });
            }
            if (sub.young !== undefined) {
                grouped[sub.name].stats.push({
                    label: "jongeren",
                    percentage: Math.round((sub.young / total) * 100)
                });
                grouped[sub.name].stats.push({
                    label: "ouderen",
                    percentage: Math.round(100-(sub.young / total) * 100)
                });
            }
        });

        return Object.values(grouped);
    }

    private renderGroupedList(groupedData: GroupedSubmunicipalityData[]): void {
        const list = document.createElement("ul");
        list.className = "list-group list-group-flush";

        groupedData.forEach(group => {
            if (!group.stats.length) return;

            const header = document.createElement("li");
            header.className = "list-group-item list-group-item-secondary";
            header.textContent = group.name;
            list.appendChild(header);

            group.stats.forEach(stat => {
                const item = document.createElement("li");
                item.className = "list-group-item d-flex justify-content-between align-items-center";
                item.textContent = `${stat.label.charAt(0).toUpperCase() + stat.label.slice(1)}`;

                const badge = document.createElement("span");
                badge.className = "badge bg-primary rounded-pill";
                badge.textContent = `${stat.percentage}%`;

                item.appendChild(badge);
                list.appendChild(item);
            });
        });

        this.idealContainer?.appendChild(list);
    }
}