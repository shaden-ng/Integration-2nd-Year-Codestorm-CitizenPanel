import {initDrawing} from "../drawPanelmembers";

export interface Characteristic{
    id:number;
    characteristicKey:string;
    characteristicValue:string;
}

export interface Candidate{
    id:number;
    characteristics:Characteristic[];
}

export interface Criteria{
    citizenCharacteristic:Characteristic[];
    percentage:number;
}

export function checkStatus(reservees:number[],required:number[]){
    const allMatch = reservees.every((value, index) => value >= required[index]);
    const status = document.getElementById("drawingStatus");
    if (allMatch && !status){
        const buttonContainer = document.getElementById("buttonContainer");
        if (buttonContainer){
            const modelId = document.getElementById("modelId").getAttribute("value");
            if (modelId){
                const drawButton = document.createElement("button");
                drawButton.id="drawButton";
                drawButton.value=modelId;
                drawButton.setAttribute("class","btn btn-primary rounded-pill shadow-sm")
                drawButton.innerText="Doe loting";
                buttonContainer.appendChild(drawButton);
                initDrawing(); //calls to drawPanelmembers.ts to add a listener to the button
            }
        }
    }
}