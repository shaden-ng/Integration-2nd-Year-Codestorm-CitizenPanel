document.addEventListener('DOMContentLoaded', function () {
    const deletePostModalElement = document.getElementById('deletePostModal');
    if (deletePostModalElement) {
        deletePostModalElement.addEventListener('show.bs.modal', function (event: Event) {
            const modalEvent = event as Event & { relatedTarget?: HTMLElement };
            const button = modalEvent.relatedTarget;

            if (button) {
                const postId = button.getAttribute('data-post-id');
                const postTitle = button.getAttribute('data-post-title'); // Assuming you might want to show the title

                const modalTitle = deletePostModalElement.querySelector('.modal-title') as HTMLElement | null;
                const postTitleSpan = deletePostModalElement.querySelector('#postTitleToDelete') as HTMLElement | null; // Element to display post title
                const postIdInput = deletePostModalElement.querySelector('#postIdToDelete') as HTMLInputElement | null;

                if (modalTitle) {
                    modalTitle.textContent = 'Bevestig Verwijdering van Post: ' + (postTitle || '');
                }
                if (postTitleSpan) {
                    postTitleSpan.textContent = postTitle || '';
                }
                if (postIdInput) {
                    postIdInput.value = postId || '';
                }
            }
        });
    }
});
