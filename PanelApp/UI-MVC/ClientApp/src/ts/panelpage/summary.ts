// import {marked} from 'marked';
//
// export function initSummaryGenerator(){
//     const summaryField = document.getElementById("summaryField")
//     const summarizeButton = document.getElementById("summarizeButton");
//     const expandButton = document.getElementById("expandButton");
//     const summaryDiv = document.getElementById("summary");
//     const meetingId = Number(document.getElementsByName("meetingId")[0].getAttribute("value"));
//    
//     if (summarizeButton){
//         summarizeButton.addEventListener('click',createSummary);
//     }
//    
//     if (expandButton){
//         expandButton.addEventListener('click',toggleSummary);
//     }
//
//     if (summaryDiv){
//         getSummary(meetingId);
//     }
//
//     async function getSummary(meetingId:Number){
//         const response = await fetch(`/api/PanelPages/Summary?meetingId=${encodeURIComponent(meetingId)}`);
//         const text = await response.text();
//         summaryDiv.innerHTML = marked.parse(text);
//     }
//     async function createSummary(){
//         const container = document.getElementById("partialFilesContainer");
//
//         summaryField.innerHTML='Aan het laden...'; //empty the HTML to prevent pressing the button once summary is made
//         const response = await fetch(`/api/PanelPages/Summarize?meetingId=${encodeURIComponent(meetingId)}`,{
//             method: 'POST'
//         });
//         if (response.ok){
//             const htmlResponse = await fetch(`/PanelPage/GetFiles?meetingId=${encodeURIComponent(meetingId)}`);
//             if (htmlResponse.ok){
//                 const html = await htmlResponse.text();
//                 if (container){
//                     container.innerHTML = html; //Reloads the partial so I don't need to insert complicated HTML
//                     initSummaryGenerator();
//                 }
//             }
//         }
//         else{
//             summaryField.innerHTML='Er is iets fout gegaan. Probeer later opnieuw.';
//         }
//     }
//    
//     function toggleSummary(){
//         const buttonText = document.getElementById("summaryButtonText");
//         const buttonImage = document.getElementById("expandImage")
//         if (summaryDiv.getAttribute("hidden")){ //If summaryDiv has the attribute 'hidden' (and is therefore hidden)
//             summaryDiv.removeAttribute("hidden");
//             buttonImage.setAttribute("class","bi-arrow-bar-up")
//             buttonText.innerText="Inklappen";
//         }
//         else{
//             summaryDiv.setAttribute("hidden","hidden");
//             buttonImage.setAttribute("class","bi-arrow-bar-down")
//             buttonText.innerText="Uitklappen";
//         }
//     }
// }