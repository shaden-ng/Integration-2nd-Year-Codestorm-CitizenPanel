// Preview uploaded image before submission
function previewImage(input: HTMLInputElement, previewId: string): void {
    if (input.files && input.files[0]) {
        const reader = new FileReader();
        reader.onload = function (e: ProgressEvent<FileReader>) {
            const previewElement = document.getElementById(previewId) as HTMLImageElement | null;
            if (previewElement && e.target?.result) {
                previewElement.src = e.target.result as string;
                previewElement.style.display = 'block';
            }
        };
        reader.readAsDataURL(input.files[0]);
    }
}

(window as any).previewImage = previewImage;