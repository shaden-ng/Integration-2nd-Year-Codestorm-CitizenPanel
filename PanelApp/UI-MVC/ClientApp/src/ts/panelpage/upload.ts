// import {initSummaryGenerator} from "./summary";
//
// document.addEventListener('DOMContentLoaded',() => {
//     const uploadForm = document.getElementById("uploadForm");
//    
//     uploadForm.addEventListener("submit", async(event) => {
//         event.preventDefault();
//        
//         const formData = new FormData(uploadForm);
//         const meetingId = Number(formData.get("meetingId"));
//         const response = await fetch(`/api/PanelPages/Upload?meetingId=${encodeURIComponent(meetingId)}`,{
//             method: "POST",
//             body: formData
//         } as RequestInit);
//        
//         if (response.ok){
//             //Call the partial to fill page.
//             const htmlResponse = await fetch(`/PanelPage/GetFiles?meetingId=${encodeURIComponent(meetingId)}`);
//             if (htmlResponse.ok){
//                 const html = await htmlResponse.text();
//                 const container = document.getElementById("partialFilesContainer");
//                 if (container){
//                     container.innerHTML = html;
//                     initSummaryGenerator();
//                 }
//             }
//         }
//     })
//     }
// )