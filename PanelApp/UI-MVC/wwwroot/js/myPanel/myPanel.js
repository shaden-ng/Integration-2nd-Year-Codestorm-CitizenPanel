document.addEventListener("DOMContentLoaded", function(){
    const dropdownList = document.getElementById("municipalities"); //Select the dropdown in MyPanel/Add
    const selectList = document.getElementById("submunicipalities"); //Select the list to fill up with submunicipalities
    
    if (dropdownList) { //If it exists
        dropdownList.addEventListener("change",function() {
            const selectedCode = this.value;
            if (selectedCode) {
                fetch (`/api/MyPanels/GetSubmunicipalities?municipalityCode=${encodeURIComponent(selectedCode)}`)
                    .then(response =>{
                        if (!response.ok){
                            throw new Error("Network response failure")
                        }
                        console.log(response);
                        return response.json();
                    })
                    .then(data => {
                        console.log(data);
                        populateSubmunicipalityList(data);
                    });
            }
        });
    }
        
    function populateSubmunicipalityList(list){
        selectList.innerHTML = ""; //Clear inner options (in case another option was selected earlier)
        
        //Label
        const label = document.createElement("label");
        //label.setAttribute("for","subsList")
        label.textContent = "Deelgemeentes"
        selectList.appendChild(label);
        
        list.forEach(submunicipality => {
            const label = document.createElement("label")
            const option = document.createElement("input")
            option.type="checkbox";
            option.value=submunicipality.code;
            option.name="subs";
            label.innerHTML=submunicipality.name.substring(submunicipality.name.indexOf(" ")+1);
            selectList.appendChild(label);
            label.appendChild(option);
        });
        
        const button = document.createElement("button");
        button.id="submitSelections";
        button.innerText="Selecteer";
        button.type="button"//Makes sure it's not a submit
        selectList.appendChild(button);
        
        button.addEventListener("click",function(event){
            event.preventDefault(); //Stops the button from submitting (cuz it is in a form)
            const selectedValues = Array.from(document.querySelectorAll('input[name="subs"]:checked'))
                .map(checkbox => checkbox.value);
            generateIdealModel(selectedValues)
        })
    }
    
    function generateIdealModel(codeList){  //Give a list of submunicipality codes and receive a list of ideal percentages.
        const idealModel = document.getElementById("ideal");
        idealModel.innerHTML=""; //Empties the innerHTML any time it's called so you don't overlap data.
        const parameters = codeList.map(code => `municipalityCodes=${encodeURIComponent(code)}`).join('&');
        console.log("selected values: " + codeList);
        console.log("parameters: "+ parameters);
        fetch (`/api/MyPanels/GetSubmunicipalityDetails?${parameters}`)
            .then(response => {
                if (!response.ok){
                    throw new Error("Network messaging failed")
                }
                return response.json()
            })
            .then(data =>{
                //Total amount of people in the selected subs
                const total = document.createElement("p")
                total.innerText="Totaal aantal mensen in de regio: " + data.total;
                idealModel.appendChild(total);
                console.log(data);
                //Percentage of groups for ideal model
                const detailsList = document.createElement("ul")
                data.subs.forEach(sub => {
                    //male list
                    console.log(sub)
                    const listMale = document.createElement("li");
                    var percentMale = Math.round(sub.male/data.total*100);
                    listMale.innerText=percentMale+"% mannen uit "+sub.name;
                    detailsList.appendChild(listMale);
                    //young list
                    const listAge = document.createElement("li");
                    var percentYoung = Math.round(sub.young/data.total*100);
                    listAge.innerText=percentYoung+"% jongeren uit "+sub.name;
                    detailsList.appendChild(listAge);
                    }
                )
                idealModel.appendChild(detailsList);
            })
    }
});