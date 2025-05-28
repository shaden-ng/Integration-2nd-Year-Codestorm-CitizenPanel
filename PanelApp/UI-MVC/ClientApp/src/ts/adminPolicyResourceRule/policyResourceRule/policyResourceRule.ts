import { PolicyManager } from '../manager/policyManager';

document.addEventListener('DOMContentLoaded', () => {
    console.log("Initializing policy resource rule script...");
    new PolicyManager('conditionsContainer');
    
    document.getElementById('conditionsContainer')?.addEventListener('click', (event) => {
        const target = event.target as HTMLElement;
        if (target.matches('button.remove-condition')) {
            const manager = new PolicyManager('conditionsContainer');
            manager.removeCondition(target);
        }
    });
});