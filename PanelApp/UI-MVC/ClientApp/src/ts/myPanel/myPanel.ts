interface SubmunicipalityBasic {
    code: string;
    name: string;
}

interface SubmunicipalityDetail {
    name: string;
    male?: number; // Optional as your code checks for undefined
    young?: number; // Optional
    // Add other potential properties if your API sends more
}

interface IdealModelApiResponse {
    total: number;
    subs: SubmunicipalityDetail[];
}

interface GroupedStat {
    label: string;
    percentage: number;
}

interface GroupedSubmunicipalityData {
    name: string;
    stats: GroupedStat[];
}

document.addEventListener("DOMContentLoaded", function (): void {
    const dropdownList = document.getElementById("municipalities") as HTMLSelectElement | null;
    const submunicipalitiesListContainer = document.getElementById("submunicipalitiesListContainer") as HTMLDivElement | null;
    const submunicipalitiesLabel = document.getElementById("submunicipalitiesLabel") as HTMLLabelElement | null;
    const idealModelContainer = document.getElementById("ideal") as HTMLDivElement | null;

    const defaultSubmunicipalitiesPlaceholderText: string = "Selecteer een gemeente hierboven om deelgemeentes te tonen.";
    const defaultIdealModelPlaceholderText: string = "Selecteer deelgemeenten en klik 'Selecteer' om het ideaalmodel te genereren.";

    function createPlaceholder(text: string): HTMLElement {
        const placeholder = document.createElement('em');
        placeholder.className = "form-text text-muted d-block text-center";
        placeholder.textContent = text;
        return placeholder;
    }

    if (idealModelContainer) {
        idealModelContainer.appendChild(createPlaceholder(defaultIdealModelPlaceholderText));
    }

    if (dropdownList) {
        dropdownList.addEventListener("change", function (this: HTMLSelectElement): void {
            const selectedCode: string = this.value;

            if (submunicipalitiesListContainer) {
                submunicipalitiesListContainer.innerHTML = "";
            }
            if (idealModelContainer) {
                idealModelContainer.innerHTML = "";
                idealModelContainer.appendChild(createPlaceholder(defaultIdealModelPlaceholderText));
            }

            if (selectedCode) {
                if (submunicipalitiesListContainer) {
                    submunicipalitiesListContainer.appendChild(createPlaceholder("Laden van deelgemeenten..."));
                }
                if (submunicipalitiesLabel) {
                    submunicipalitiesLabel.style.display = "none";
                }

                fetch(`/api/MyPanels/GetSubmunicipalities?municipalityCode=${encodeURIComponent(selectedCode)}`)
                    .then(response => {
                        if (!response.ok) {
                            throw new Error("Network response failure");
                        }
                        return response.json() as Promise<SubmunicipalityBasic[]>;
                    })
                    .then((data: SubmunicipalityBasic[]) => {
                        populateSubmunicipalityList(data);
                    })
                    .catch(error => {
                        console.error("Error fetching submunicipalities:", error);
                        if (submunicipalitiesListContainer) {
                            submunicipalitiesListContainer.innerHTML = '<em class="form-text text-danger d-block text-center">Fout bij laden van deelgemeenten.</em>';
                        }
                        if (submunicipalitiesLabel) {
                            submunicipalitiesLabel.style.display = 'none';
                        }
                    });
            } else {
                if (submunicipalitiesListContainer) {
                    submunicipalitiesListContainer.appendChild(createPlaceholder(defaultSubmunicipalitiesPlaceholderText));
                }
                if (submunicipalitiesLabel) {
                    submunicipalitiesLabel.style.display = "none";
                }
            }
        });
    }

    function populateSubmunicipalityList(list: SubmunicipalityBasic[]): void {
        if (!submunicipalitiesListContainer) return;

        submunicipalitiesListContainer.innerHTML = "";

        if (list && list.length > 0) {
            if (submunicipalitiesLabel) {
                submunicipalitiesLabel.style.display = "";
            }

            list.forEach((submunicipality, index) => {
                const divFormCheck = document.createElement("div");
                divFormCheck.className = "form-check";

                const optionInput = document.createElement("input") as HTMLInputElement;
                optionInput.className = "form-check-input";
                optionInput.type = "checkbox";
                optionInput.value = submunicipality.code;
                optionInput.name = "subs";
                optionInput.id = `sub-${submunicipality.code}-${index}`;

                const labelForOption = document.createElement("label") as HTMLLabelElement;
                labelForOption.className = "form-check-label";
                labelForOption.htmlFor = optionInput.id;

                let namePart: string = submunicipality.name;
                const spaceIndex: number = submunicipality.name.indexOf(" ");
                if (spaceIndex !== -1) {
                    namePart = submunicipality.name.substring(spaceIndex + 1);
                }
                labelForOption.textContent = namePart;

                divFormCheck.appendChild(optionInput);
                divFormCheck.appendChild(labelForOption);
                submunicipalitiesListContainer.appendChild(divFormCheck);
            });

            const button = document.createElement("button") as HTMLButtonElement;
            button.id = "submitSelections";
            button.innerText = "Selecteer";
            button.type = "button";
            button.className = "btn btn-primary mt-3";
            submunicipalitiesListContainer.appendChild(button);

            button.addEventListener("click", function (event: MouseEvent): void {
                event.preventDefault();
                const selectedValues: string[] = Array.from(document.querySelectorAll<HTMLInputElement>('input[name="subs"]:checked'))
                    .map(checkbox => checkbox.value);
                generateIdealModel(selectedValues);
            });
        } else {
            submunicipalitiesListContainer.appendChild(createPlaceholder("Geen deelgemeenten gevonden voor deze selectie."));
            if (submunicipalitiesLabel) {
                submunicipalitiesLabel.style.display = "none";
            }
        }
    }

    function generateIdealModel(codeList: string[]): void {
        if (!idealModelContainer) return;

        idealModelContainer.innerHTML = "";

        if (!codeList || codeList.length === 0) {
            idealModelContainer.appendChild(createPlaceholder(defaultIdealModelPlaceholderText));
            return;
        }

        const parameters: string = codeList.map(code => `municipalityCodes=${encodeURIComponent(code)}`).join('&');
        console.log("selected values: " + codeList);
        console.log("parameters: " + parameters);

        const loadingMessage = document.createElement('p');
        loadingMessage.className = "text-muted";
        loadingMessage.textContent = "Ideaalmodel wordt geladen...";
        idealModelContainer.appendChild(loadingMessage);

        fetch(`/api/MyPanels/GetSubmunicipalityDetails?${parameters}`)
            .then(response => {
                if (!response.ok) {
                    throw new Error("Network messaging failed");
                }
                return response.json() as Promise<IdealModelApiResponse>;
            })
            .then((data: IdealModelApiResponse) => {
                idealModelContainer.innerHTML = "";

                const totalP = document.createElement("p");
                totalP.className = "fw-bold mt-2 mb-3";
                totalP.innerText = "Totaal aantal mensen in de geselecteerde regio: " + data.total;
                idealModelContainer.appendChild(totalP);
                console.log(data);

                const detailsList = document.createElement("ul");
                detailsList.className = "list-group list-group-flush";

                const groupedData: { [key: string]: GroupedSubmunicipalityData } = {};
                data.subs.forEach(sub => {
                    if (!groupedData[sub.name]) {
                        groupedData[sub.name] = { name: sub.name, stats: [] };
                    }
                    if (sub.male !== undefined) {
                        groupedData[sub.name].stats.push({
                            label: "mannen",
                            percentage: Math.round((sub.male / data.total) * 100)
                        });
                    }
                    if (sub.young !== undefined) {
                        groupedData[sub.name].stats.push({
                            label: "jongeren",
                            percentage: Math.round((sub.young / data.total) * 100)
                        });
                    }
                });

                Object.values(groupedData).forEach((group: GroupedSubmunicipalityData) => {
                    if (group.stats.length > 0) {
                        const headerLi = document.createElement("li");
                        headerLi.className = "list-group-item list-group-item-secondary";
                        headerLi.textContent = group.name;
                        detailsList.appendChild(headerLi);

                        group.stats.forEach((stat: GroupedStat) => {
                            const statLi = document.createElement("li");
                            statLi.className = "list-group-item d-flex justify-content-between align-items-center";
                            statLi.innerText = `${stat.label.charAt(0).toUpperCase() + stat.label.slice(1)}`;

                            const badge = document.createElement("span");
                            badge.className = "badge bg-primary rounded-pill";
                            badge.textContent = `${stat.percentage}%`;
                            statLi.appendChild(badge);
                            detailsList.appendChild(statLi);
                        });
                    }
                });
                idealModelContainer.appendChild(detailsList);
            })
            .catch(error => {
                console.error("Error generating ideal model:", error);
                idealModelContainer.innerHTML = '<em class="form-text text-danger d-block text-center">Fout bij genereren van ideaalmodel.</em>';
            });
    }
});