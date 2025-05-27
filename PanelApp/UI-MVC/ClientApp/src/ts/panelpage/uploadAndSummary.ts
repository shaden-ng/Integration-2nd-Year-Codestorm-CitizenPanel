declare const marked: {
    parse: (text: string) => string;
};

function initSummaryGenerator(){
    const summaryField = document.getElementById("summaryField") as HTMLElement;
    const summarizeButton = document.getElementById("summarizeButton") as HTMLButtonElement | null;
    const expandButton = document.getElementById("expandButton") as HTMLButtonElement | null;
    const summaryDiv = document.getElementById("summary") as HTMLElement;
    
    const meetingIdElement = document.getElementsByName("meetingId")[0] as HTMLInputElement;
    let meetingId: number | null = null; // This is the meetingId for the current page context
    if (meetingIdElement && meetingIdElement.getAttribute("value")) {
        meetingId = Number(meetingIdElement.getAttribute("value"));
    }

    async function getSummaryHandler(currentMeetingId: number){
        if (!summaryDiv) return;
        const response = await fetch(`/api/PanelPages/Summary?meetingId=${encodeURIComponent(currentMeetingId.toString())}`);
        const text = await response.text();
        if (typeof marked !== 'undefined') {
            summaryDiv.innerHTML = marked.parse(text);
        } else {
            console.error("marked library is not available. Please include it in your project.");
            summaryDiv.innerHTML = text; 
        }
    }

    async function createSummaryHandler(){
        const container = document.getElementById("partialFilesContainer");
        if (!summaryField || meetingId === null) return;

        summaryField.innerHTML='Aan het laden...'; 
        const response = await fetch(`/api/PanelPages/Summarize?meetingId=${encodeURIComponent(meetingId.toString())}`,{
            method: 'POST'
        });
        if (response.ok){
            const htmlResponse = await fetch(`/PanelPage/GetFiles?meetingId=${encodeURIComponent(meetingId.toString())}`);
            if (htmlResponse.ok){
                const html = await htmlResponse.text();
                if (container){
                    container.innerHTML = html; 
                }
            }
            // Explicitly refresh the summary display area
            if (summaryDiv && meetingId !== null) {
                await getSummaryHandler(meetingId); // await to ensure summary is fresh
            }
             // Re-initialize everything after updates.
            initSummaryGenerator();
        }
        else{
            const errorText = await response.text();
            summaryField.innerHTML=`Er is iets fout gegaan. (${response.status}) Probeer later opnieuw. Details: ${errorText}`;
        }
    }

    function toggleSummaryHandler(){
        if (!summaryDiv) return;
        const buttonText = document.getElementById("summaryButtonText");
        const buttonImage = document.getElementById("expandImage");

        if (summaryDiv.getAttribute("hidden")){ 
            summaryDiv.removeAttribute("hidden");
            if (buttonImage) buttonImage.setAttribute("class","bi-arrow-bar-up");
            if (buttonText) buttonText.innerText="Inklappen";
        }
        else{
            summaryDiv.setAttribute("hidden","hidden");
            if (buttonImage) buttonImage.setAttribute("class","bi-arrow-bar-down");
            if (buttonText) buttonText.innerText="Uitklappen";
        }
    }
    
    // Assign to onclick for persistent buttons to avoid multiple listeners
    if (summarizeButton){
        summarizeButton.onclick = createSummaryHandler;
    }

    if (expandButton){
        expandButton.onclick = toggleSummaryHandler;
    }

    // Initial load of summary for the page
    if (summaryDiv && meetingId !== null){
        getSummaryHandler(meetingId);
    }
} 

// Content from upload.ts (modified)
document.addEventListener('DOMContentLoaded',() => {
        const uploadForm = document.getElementById("uploadForm") as HTMLFormElement;

        if (uploadForm) {
            uploadForm.addEventListener("submit", async(event) => {
                event.preventDefault();

                const formData = new FormData(uploadForm);
                const meetingIdValue = formData.get("meetingId");
                if (meetingIdValue === null) {
                    console.error("meetingId is not present in the form data for upload.");
                    return;
                }
                const meetingIdForUpload = Number(meetingIdValue);
                
                const response = await fetch(`/api/PanelPages/Upload?meetingId=${encodeURIComponent(meetingIdForUpload.toString())}`,{
                    method: "POST",
                    body: formData
                } as RequestInit);

                if (response.ok){
                    const htmlResponse = await fetch(`/PanelPage/GetFiles?meetingId=${encodeURIComponent(meetingIdForUpload.toString())}`);
                    if (htmlResponse.ok){
                        const html = await htmlResponse.text();
                        const container = document.getElementById("partialFilesContainer");
                        if (container){
                            container.innerHTML = html;
                            initSummaryGenerator(); 
                        }
                    }
                } else {
                    alert(`File upload failed: ${response.statusText}`);
                }
            });
        }
        initSummaryGenerator();
    }
);
