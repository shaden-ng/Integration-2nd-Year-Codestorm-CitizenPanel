export class CountdownManager {
    private timerId: number | undefined;

    constructor(private element: HTMLElement, private updateCallback: (timeLeft: number) => void) {}

    start(endDate: Date): void {
        this.update(endDate);
        this.timerId = window.setInterval(() => this.update(endDate), 1000);
    }

    stop(): void {
        if (this.timerId) clearInterval(this.timerId);
    }

    private update(endDate: Date): void {
        // const now = new Date(Date.now() + new Date().getTimezoneOffset() * 60000);
        const now = new Date();
        const timeLeft = endDate.getTime() - now.getTime();

        if (timeLeft <= 0) {
            this.stop();
            return;
        }

        this.updateCallback(timeLeft);
    }
}