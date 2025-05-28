import { PanelMember } from '../types/panelmemberTypes';

export function fillMembersList(members: PanelMember[]): void {
    const container = document.getElementById("drawnMembers");
    if (!container) {
        console.error("Container element not found");
        return;
    }

    container.innerHTML = "";

    members.forEach(member => {
        const nameField = document.createElement("p");
        const ul = document.createElement("ul");

        nameField.innerText = member.name;

        member.characteristics.forEach(char => {
            const li = document.createElement("li");
            li.innerText = char;
            ul.appendChild(li);
        });

        container.appendChild(nameField);
        container.appendChild(ul);
    });
}