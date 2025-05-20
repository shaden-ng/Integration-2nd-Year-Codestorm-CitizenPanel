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
