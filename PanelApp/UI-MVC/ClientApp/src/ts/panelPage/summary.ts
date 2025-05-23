import {marked} from 'marked';

document.addEventListener('DOMContentLoaded',() => {
    const summaryField = document.getElementById("summaryField");
    const summarizeButton = document.getElementById("summarizeButton");
    const meetingId = Number(document.getElementsByName("meetingId")[0].getAttribute("value"));
    const expandButton = document.getElementById("expandButton");
    const summaryDiv = document.getElementById("summary");
    
    if (summarizeButton){
        summarizeButton.addEventListener('click',createSummary)
    }
    if (expandButton){
        expandButton.addEventListener("click",toggleSummary)
    }
    if (summaryDiv){
        getSummary(meetingId);
    }
    
    async function getSummary(meetingId:Number){
        const response = await fetch(`/api/PanelPages/Summary?meetingId=${encodeURIComponent(meetingId)}`);
        const text = await response.text();
        summaryDiv.innerHTML = marked.parse(text);
        return "ok"
    }
    
    async function createSummary(){
        summaryField.innerHTML=''; //Remove innerHTML to prevent pressing the button during loading.
        summaryField.innerText='Aan het laden';
        const response = await fetch(`/api/PanelPages/Summarize?meetingId=${encodeURIComponent(meetingId)}`,{
            method: 'POST'
        });
        if (response.ok){
            const text = await response.text();
            const h5 = document.createElement("h5");
            
            h5.setAttribute("class","h6 text-muted mt-2 mb-1 small");
            h5.innerText="Samenvatting:";
            summaryField.appendChild(h5);
            
            const summaryDiv = document.createElement("div");
            summaryDiv.setAttribute("id","summary");
            summaryDiv.setAttribute("hidden","hidden");
            summaryField.appendChild(summaryDiv);
            
            //expand button
            const expandButton = document.createElement("button");
            const image = document.createElement("i");
            expandButton.setAttribute("id","expandButton");
            image.setAttribute("class","bi-plus-square");
            expandButton.innerText="Uitklappen"
            expandButton.appendChild(image);
            
            summaryField.appendChild(expandButton);
            expandButton.addEventListener("click",toggleSummary);
            
            summaryDiv.innerHTML=marked.parse(text);
        }
        else{
            summaryField.innerText='Er is iets fout gegaan. Probeer later opnieuw'
        }
    }
    function toggleSummary(){
        const expandButton = document.getElementById("expandButton")
        const summaryDiv = document.getElementById("summary")
        //const image = expandButton.querySelector("i");
        if (summaryDiv.hasAttribute("hidden")){
            expandButton.innerText="Inklappen";
            //image.setAttribute("class","bi-x-square")
            summaryDiv.removeAttribute("hidden")
        }
        else summaryDiv.setAttribute("hidden","hidden");
        expandButton.innerText="Uitklappen";
        //image.setAttribute("class","bi-plus-square");
    }
    
})