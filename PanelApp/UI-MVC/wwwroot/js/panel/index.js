const tableBody = document.getElementById('panelTableBody')

async function retrieveAllPanels(){
    const response = await fetch('/api/panels', {
        headers : { 
            Accept: 'application/json' 
        },   
    })

    if(response.status === 200){
        tableBody.innerHTML = ''

        const panels = await response.json()
        for (const panel of panels) {
            const row = document.createElement('tr')
            const cell1 = document.createElement('td')
            cell1.innerText = panel.logo
            const cell2 = document.createElement('td')
            cell2.innerText = panel.name
            row.appendChild(cell1)
            row.appendChild(cell2)
            tableBody.appendChild(row)
        }
    }
}

retrieveAllPanels();