namespace Notifications {

    export enum Type {
        Success = "success",
        Warning = "warning",
        Error = "error",
        Info = "info"
    }

    export interface INotification {
        type: Type;
        text: string;
        timeout?: number;
    }

    export class Manager {
        constructor() {
            this.init();
        }

        private init(): void {
            this.displayQueued();
        }

        private displayQueued(): void {
            if (localStorage.getItem("queuedNotification") != null && localStorage.getItem("queuedNotification") != "") {
                let n = localStorage.getItem("queuedNotification").split('|');

                new Noty({
                    type: n[0],
                    theme: 'pixel',
                    timeout: 3000,
                    text: n[1],
                }).show();

                localStorage.setItem("queuedNotification", "");
            }
        }

        public Queue(notification: INotification): void {
            localStorage.setItem("queuedNotification", notification.type + "|" + notification.text);
        }

        public Show(notification: INotification): void {
            new Noty({
                type: notification.type,
                theme: 'pixel',
                timeout: notification.timeout || 3000,
                text: notification.text,
            }).show();
        }

        public CloseAll(): void {
            Noty.closeAll();
        }
    }
}