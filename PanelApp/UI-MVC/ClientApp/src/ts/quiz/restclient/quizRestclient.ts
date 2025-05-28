export async function deleteQuestion(questionId: number): Promise<void> {
    const response = await fetch(`/api/questions/${questionId}`, {
        method: 'DELETE',
    });

    if (!response.ok) {
        throw new Error(`Failed to delete question ${questionId}`);
    }
}