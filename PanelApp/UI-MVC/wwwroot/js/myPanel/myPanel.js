document.addEventListener("DOMContentLoaded", function(){
    const dropdownList = document.getElementById("municipalities"); //Select the dropdown in MyPanel/Add
    const selectList = document.getElementById("submunicipalities"); //Select the list to fill up with submunicipalities
    console.log("JS loaded");
    console.log(dropdownList);
    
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
                        populateList(data);
                    });
            }
        });
    }
        
    function populateList(list){
        selectList.innerHTML = ""; //Clear inner options (in case another option was selected earlier)
        
        //Label
        const label = document.createElement("label");
        label.setAttribute("for","subsList")
        label.textContent = "Deelgemeentes"
        selectList.appendChild(label);
        
        /*//Select element
        const select = document.createElement("select");
        select.id="subsList"
        select.classList.add("form-select"); //bootstrap here
        select.multiple=true; //Allow multiple options to be selected
        selectList.appendChild(select);
        
        
        list.forEach(submunicipality => {
            const option = document.createElement("option")
            option.value=submunicipality.code;
            option.innerText=submunicipality.name.substring(submunicipality.name.indexOf(" ")+1);
            select.appendChild(option);
        });*/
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
    }
});