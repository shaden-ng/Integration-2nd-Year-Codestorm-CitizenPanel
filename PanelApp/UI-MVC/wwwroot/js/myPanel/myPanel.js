// document.addEventListener("DOMContentLoaded", function(){
//     const dropdownList = document.getElementById("municipalities"); //Select the dropdown in MyPanel/Add
//     const selectList = document.getElementById("submunicipalities"); //Select the list to fill up with submunicipalities
//    
//     if (dropdownList) { //If it exists
//         dropdownList.addEventListener("change",function() {
//             const selectedCode = this.value;
//             if (selectedCode) {
//                 fetch (`/api/MyPanels/GetSubmunicipalities?municipalityCode=${encodeURIComponent(selectedCode)}`)
//                     .then(response =>{
//                         if (!response.ok){
//                             throw new Error("Network response failure")
//                         }
//                         console.log(response);
//                         return response.json();
//                     })
//                     .then(data => {
//                         console.log(data);
//                         populateSubmunicipalityList(data);
//                     });
//             }
//         });
//     }
//        
//     function populateSubmunicipalityList(list){
//         selectList.innerHTML = ""; //Clear inner options (in case another option was selected earlier)
//        
//         //Label
//         const label = document.createElement("label");
//         //label.setAttribute("for","subsList")
//         label.textContent = "Deelgemeentes"
//         selectList.appendChild(label);
//        
//         list.forEach(submunicipality => {
//             const label = document.createElement("label")
//             const option = document.createElement("input")
//             option.type="checkbox";
//             option.value=submunicipality.code;
//             option.name="subs";
//             label.innerHTML=submunicipality.name.substring(submunicipality.name.indexOf(" ")+1);
//             selectList.appendChild(label);
//             label.appendChild(option);
//         });
//        
//         const button = document.createElement("button");
//         button.id="submitSelections";
//         button.innerText="Selecteer";
//         button.type="button"//Makes sure it's not a submit
//         selectList.appendChild(button);
//        
//         button.addEventListener("click",function(event){
//             event.preventDefault(); //Stops the button from submitting (cuz it is in a form)
//             const selectedValues = Array.from(document.querySelectorAll('input[name="subs"]:checked'))
//                 .map(checkbox => checkbox.value);
//             generateIdealModel(selectedValues)
//         })
//     }
//    
//     function generateIdealModel(codeList){  //Give a list of submunicipality codes and receive a list of ideal percentages.
//         const idealModel = document.getElementById("ideal");
//         idealModel.innerHTML=""; //Empties the innerHTML any time it's called so you don't overlap data.
//         const parameters = codeList.map(code => `municipalityCodes=${encodeURIComponent(code)}`).join('&');
//         console.log("selected values: " + codeList);
//         console.log("parameters: "+ parameters);
//         fetch (`/api/MyPanels/GetSubmunicipalityDetails?${parameters}`)
//             .then(response => {
//                 if (!response.ok){
//                     throw new Error("Network messaging failed")
//                 }
//                 return response.json()
//             })
//             .then(data =>{
//                 //Total amount of people in the selected subs
//                 const total = document.createElement("p")
//                 total.innerText="Totaal aantal mensen in de regio: " + data.total;
//                 idealModel.appendChild(total);
//                 console.log(data);
//                 //Percentage of groups for ideal model
//                 const detailsList = document.createElement("ul")
//                 data.subs.forEach(sub => {
//                     //male list
//                     console.log(sub)
//                     const listMale = document.createElement("li");
//                     var percentMale = Math.round(sub.male/data.total*100);
//                     listMale.innerText=percentMale+"% mannen uit "+sub.name;
//                     detailsList.appendChild(listMale);
//                     //young list
//                     const listAge = document.createElement("li");
//                     var percentYoung = Math.round(sub.young/data.total*100);
//                     listAge.innerText=percentYoung+"% jongeren uit "+sub.name;
//                     detailsList.appendChild(listAge);
//                     }
//                 )
//                 idealModel.appendChild(detailsList);
//             })
//     }
// });

document.addEventListener("DOMContentLoaded", function(){
    const dropdownList = document.getElementById("municipalities");
    const submunicipalitiesListContainer = document.getElementById("submunicipalitiesListContainer");
    const submunicipalitiesLabel = document.getElementById("submunicipalitiesLabel"); // The label from HTML
    const idealModelContainer = document.getElementById("ideal");

    const defaultSubmunicipalitiesPlaceholderText = "Selecteer een gemeente hierboven om deelgemeentes te tonen.";
    const defaultIdealModelPlaceholderText = "Selecteer deelgemeenten en klik 'Selecteer' om het ideaalmodel te genereren.";

    // Set initial placeholder for ideal model
    if (idealModelContainer) {
        const placeholder = document.createElement('em');
        placeholder.className = "form-text text-muted d-block text-center";
        placeholder.textContent = defaultIdealModelPlaceholderText;
        idealModelContainer.appendChild(placeholder);
    }

    if (dropdownList) {
        dropdownList.addEventListener("change",function() {
            const selectedCode = this.value;
            if (submunicipalitiesListContainer) {
                submunicipalitiesListContainer.innerHTML = ""; // Clear previous content
            }
            if (idealModelContainer) { // Also reset ideal model when main municipality changes
                idealModelContainer.innerHTML = "";
                const placeholder = document.createElement('em');
                placeholder.className = "form-text text-muted d-block text-center";
                placeholder.textContent = defaultIdealModelPlaceholderText;
                idealModelContainer.appendChild(placeholder);
            }

            if (selectedCode) {
                // Show a loading message for submunicipalities
                if (submunicipalitiesListContainer) {
                    const loadingPlaceholder = document.createElement('em');
                    loadingPlaceholder.className = "form-text text-muted d-block text-center";
                    loadingPlaceholder.textContent = "Laden van deelgemeenten...";
                    submunicipalitiesListContainer.appendChild(loadingPlaceholder);
                }
                if (submunicipalitiesLabel) {
                    submunicipalitiesLabel.style.display = "none"; // Hide label while loading
                }

                fetch (`/api/MyPanels/GetSubmunicipalities?municipalityCode=${encodeURIComponent(selectedCode)}`)
                    .then(response =>{
                        if (!response.ok){
                            throw new Error("Network response failure")
                        }
                        return response.json();
                    })
                    .then(data => {
                        populateSubmunicipalityList(data);
                    })
                    .catch(error => {
                        console.error("Error fetching submunicipalities:", error);
                        if(submunicipalitiesListContainer) {
                            submunicipalitiesListContainer.innerHTML = '<em class="form-text text-danger d-block text-center">Fout bij laden van deelgemeenten.</em>';
                        }
                        if(submunicipalitiesLabel) submunicipalitiesLabel.style.display = 'none';
                    });
            } else {
                // No municipality selected, show default placeholder for submunicipalities
                if (submunicipalitiesListContainer) {
                    const defaultPlaceholder = document.createElement('em');
                    defaultPlaceholder.className = "form-text text-muted d-block text-center";
                    defaultPlaceholder.textContent = defaultSubmunicipalitiesPlaceholderText;
                    submunicipalitiesListContainer.appendChild(defaultPlaceholder);
                }
                if (submunicipalitiesLabel) {
                    submunicipalitiesLabel.style.display = "none";
                }
            }
        });
    }

    function populateSubmunicipalityList(list){
        if (!submunicipalitiesListContainer) return;

        submunicipalitiesListContainer.innerHTML = ""; // Clear loading message or previous content

        if (list && list.length > 0) {
            if (submunicipalitiesLabel) {
                submunicipalitiesLabel.style.display = ""; // Show the "Deelgemeentes" label
            }

            list.forEach((submunicipality, index) => {
                const divFormCheck = document.createElement("div");
                divFormCheck.className = "form-check"; // Bootstrap class for checkbox container

                const optionInput = document.createElement("input");
                optionInput.className = "form-check-input"; // Bootstrap class for checkbox
                optionInput.type = "checkbox";
                optionInput.value = submunicipality.code;
                optionInput.name = "subs"; // Keep original name
                optionInput.id = `sub-${submunicipality.code}-${index}`; // Unique ID for label association

                const labelForOption = document.createElement("label");
                labelForOption.className = "form-check-label"; // Bootstrap class for checkbox label
                labelForOption.htmlFor = optionInput.id;

                let namePart = submunicipality.name;
                const spaceIndex = submunicipality.name.indexOf(" ");
                if (spaceIndex !== -1) { // Keep original name processing logic
                    namePart = submunicipality.name.substring(spaceIndex + 1);
                }
                labelForOption.textContent = namePart;

                divFormCheck.appendChild(optionInput);
                divFormCheck.appendChild(labelForOption);
                submunicipalitiesListContainer.appendChild(divFormCheck);
            });

            const button = document.createElement("button");
            button.id = "submitSelections"; // Keep original ID
            button.innerText = "Selecteer"; // Keep original text
            button.type = "button";
            button.className = "btn btn-primary mt-3"; // Bootstrap button styling
            submunicipalitiesListContainer.appendChild(button);

            button.addEventListener("click", function(event){
                event.preventDefault();
                const selectedValues = Array.from(document.querySelectorAll('input[name="subs"]:checked'))
                    .map(checkbox => checkbox.value);
                generateIdealModel(selectedValues);
            });
        } else {
            // No submunicipalities found
            const noDataPlaceholder = document.createElement('em');
            noDataPlaceholder.className = "form-text text-muted d-block text-center";
            noDataPlaceholder.textContent = "Geen deelgemeenten gevonden voor deze selectie.";
            submunicipalitiesListContainer.appendChild(noDataPlaceholder);
            if (submunicipalitiesLabel) {
                submunicipalitiesLabel.style.display = "none"; // Hide label if no data
            }
        }
    }

    function generateIdealModel(codeList){
        if (!idealModelContainer) return;

        idealModelContainer.innerHTML = ""; // Clear previous content

        if (!codeList || codeList.length === 0) {
            const placeholder = document.createElement('em');
            placeholder.className = "form-text text-muted d-block text-center";
            placeholder.textContent = defaultIdealModelPlaceholderText;
            idealModelContainer.appendChild(placeholder);
            return;
        }

        const parameters = codeList.map(code => `municipalityCodes=${encodeURIComponent(code)}`).join('&');
        console.log("selected values: " + codeList);
        console.log("parameters: "+ parameters);

        // Show a loading message for ideal model
        const loadingMessage = document.createElement('p');
        loadingMessage.className = "text-muted";
        loadingMessage.textContent = "Ideaalmodel wordt geladen...";
        idealModelContainer.appendChild(loadingMessage);

        fetch (`/api/MyPanels/GetSubmunicipalityDetails?${parameters}`)
            .then(response => {
                if (!response.ok){
                    throw new Error("Network messaging failed")
                }
                return response.json()
            })
            .then(data =>{
                idealModelContainer.innerHTML = ""; // Clear loading message

                const totalP = document.createElement("p");
                totalP.className = "fw-bold mt-2 mb-3"; // Bootstrap typography
                totalP.innerText = "Totaal aantal mensen in de geselecteerde regio: " + data.total;
                idealModelContainer.appendChild(totalP);
                console.log(data);

                const detailsList = document.createElement("ul");
                detailsList.className = "list-group list-group-flush"; // Bootstrap list group

                // Group data by submunicipality name for a cleaner display
                const groupedData = {};
                data.subs.forEach(sub => {
                    if (!groupedData[sub.name]) {
                        groupedData[sub.name] = { name: sub.name, stats: [] };
                    }
                    if (sub.male !== undefined) { // Check if property exists
                        groupedData[sub.name].stats.push({
                            label: "mannen",
                            percentage: Math.round(sub.male / data.total * 100)
                        });
                    }
                    if (sub.young !== undefined) { // Check if property exists
                        groupedData[sub.name].stats.push({
                            label: "jongeren",
                            percentage: Math.round(sub.young / data.total * 100)
                        });
                    }
                });

                Object.values(groupedData).forEach(group => {
                    if (group.stats.length > 0) {
                        const headerLi = document.createElement("li");
                        headerLi.className = "list-group-item list-group-item-secondary"; // Header for the sub-group
                        headerLi.textContent = group.name;
                        detailsList.appendChild(headerLi);

                        group.stats.forEach(stat => {
                            const statLi = document.createElement("li");
                            statLi.className = "list-group-item d-flex justify-content-between align-items-center";
                            statLi.innerText = `${stat.label.charAt(0).toUpperCase() + stat.label.slice(1)}`; // Capitalize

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