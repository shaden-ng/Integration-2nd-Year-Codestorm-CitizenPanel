document.addEventListener("DOMContentLoaded",()=> {
    const button = document.getElementById("drawButton");
    
    if (button){
        button.addEventListener("click",async () =>{
            console.log("Button clicked")
            try{
                const panelId = button.getAttribute("value");
                if (!panelId){
                    console.error("Panel Id missing")
                    return;
                }
                
                const response = await fetch(`/api/Panels/Draw?panelId=${encodeURIComponent(panelId)}`,{
                    method: 'POST'
                })
                
                if (response.ok){
                    //Parse return data
                    const data = await response.json()
                    console.log(data);
                    fillMembersList(data)
                    console.log("Panel members drawn successfully");
                }
                else{
                    console.error("Failed to draw panel members",response.statusText);
                }
            }catch(error){
                console.error("Error during fetch",error);
            }
            
        });
    }
});

function fillMembersList(list: any[]){
    const membersList = document.getElementById("drawnMembers")
    list.forEach(member => {
        console.log(member)
        const nameField = document.createElement("p");
        const ul = document.createElement("ul");
        nameField.innerText=member.name;
        member.characteristics.forEach((characteristic: string) => {
            const listEntry = document.createElement("li");
            listEntry.innerText=characteristic;
            ul.appendChild(listEntry);
        });
        if (membersList) {
            membersList.appendChild(nameField);
            membersList.appendChild(ul);
        } else {
            console.error("Element with ID 'drawnMembers' not found.");
        }
    });
}
