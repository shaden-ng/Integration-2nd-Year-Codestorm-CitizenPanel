document.addEventListener("DOMContentLoaded", () => {
    const handlePolicyChange = (): void => {
        const selectedPolicyText = (document.querySelector("#SelectedPolicyId option:checked") as HTMLOptionElement)?.text;

        if (selectedPolicyText && selectedPolicyText !== "-- Selecteer een bestaand beleid --") {
            const suggestedPolicyField = document.querySelector("#SuggestedPolicy") as HTMLInputElement;
            if (suggestedPolicyField) {
                suggestedPolicyField.value = selectedPolicyText;
            }
        }
    };

    const selectedPolicyElement = document.querySelector("#SelectedPolicyId") as HTMLSelectElement;
    if (selectedPolicyElement) {
        selectedPolicyElement.addEventListener("change", handlePolicyChange);
    }
});