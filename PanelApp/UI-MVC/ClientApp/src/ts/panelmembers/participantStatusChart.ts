import { Chart, registerables } from 'chart.js';
import {round} from "@popperjs/core/lib/utils/math";
import {initDrawing} from "./drawPanelmembers";
Chart.register(...registerables);

document.addEventListener('DOMContentLoaded', () => {
    const canvas = document.getElementById("canvas") as HTMLCanvasElement;
    const ctx = canvas.getContext('2d');
    
    const dataset = canvas.dataset;
    
    //parsing JSON data from dataset
    const raw = dataset.reservees;
    const reservees: Candidate[] = JSON.parse(raw);
    //console.log(reservees);
    
    let labels:string[] = [];
    let data:number[] = [];
    let required:number[] = [];
    var i = 0;
    for (const key in dataset){
        if (dataset.hasOwnProperty(key)){
            if(key!="total"&&key!="reservees"){
                labels[i] = key
                //data[i] = round(parseInt(dataset[key])/100*dataset["total"]);
                const criteria : Criteria = JSON.parse(dataset[key]);
                //count how many people match EVERY criteria
                let count = 0;
                reservees.forEach(c => {
                    const matchesAll = criteria.citizenCharacteristic.every(requiredChar => {
                        return c.characteristics.some(candChar =>
                        candChar.characteristicKey == requiredChar.characteristicKey &&
                        candChar.characteristicValue == requiredChar.characteristicValue
                        );
                    });
                    if (matchesAll){
                        count++;
                    }
                })
                data[i]=count;
                
                //count how many people are required
                required[i] = round(parseInt(dataset["total"])*criteria.percentage/100)
                i++;
            }
        }
    }
    if (required[0] != null){
        checkStatus(data,required)
    }
    
    new Chart(ctx, {
        type: 'bar',
        data: {
            labels,
            datasets: [{
                label: 'aanmeldingen',
                data,
                backgroundColor: (ctx) => {
                    const index = ctx.dataIndex;
                    return data[index] >= required[index] ? 'rgba(40, 167, 69, 0.7)' : 'steelblue';
                },
            },
                {
                    label:'Nodig',
                    type:'scatter',
                    data: required,
                    pointBackgroundColor: 'rgba(108, 117, 125,1)',
                    pointRadius:5,
                    clip:false,
                    order:1
                }]
        },
        options:{
            indexAxis: 'y',
            scales:{
                x:{
                    ticks:{
                        callback:(value) => Number.isInteger(value) ? value : null //Stops non-whole numbers from being displayed (can't have half a candidate!)
                    }
                }
            }
        }
    })
});


interface Characteristic{
    id:number;
    characteristicKey:string;
    characteristicValue:string;
}

interface Candidate{
    id:number;
    characteristics:Characteristic[];
}

interface Criteria{
    citizenCharacteristic:Characteristic[];
    percentage:number;
}

function checkStatus(reservees:number[],required:number[]){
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
