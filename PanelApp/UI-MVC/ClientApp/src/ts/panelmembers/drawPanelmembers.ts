document.addEventListener('DOMContentLoaded', () => {
        const modelId = document.getElementById("modelId").getAttribute("value");
        reloadPartial(modelId);
    }
);
export function initDrawing() {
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
                    console.log("Panel members drawn successfully");
                    const partialContainer = document.getElementById("partialContainer");
                    const status = document.createElement("input");
                    status.id="membersAmount"
                    status.setAttribute("hidden","hidden");
                    status.setAttribute("value","1") //Backend value to make sure the partial is reloaded right.
                    partialContainer.appendChild(status);
                    button.remove(); 
                    await reloadPartial(panelId);
                }
                else{
                    console.error("Failed to draw panel members",response.statusText);
                }
            }catch(error){
                console.error("Error during fetch",error);
            }
            
        });
    }
}

async function reloadPartial(panelId){
    const partialContainer = document.getElementById("partialContainer");
    const partial = await fetch(`/PanelPage/GetCandidatePartial?panelId=${encodeURIComponent(panelId)}`)
    const status = document.getElementById("membersAmount");
    partialContainer.innerHTML = await partial.text();
    
    const h2 = document.createElement("h2");
    h2.setAttribute("class","mb-4 mt-5");
    if (status.getAttribute("value")!="0"){
        h2.innerText = "Panellid Informatie";
        partialContainer.appendChild(status);
    }
    else h2.innerText = "Kandidaat Informatie";
    partialContainer.insertBefore(h2,partialContainer.firstChild);
}


