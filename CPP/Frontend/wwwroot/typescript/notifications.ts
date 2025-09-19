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
                    timeout: 5000,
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
                timeout: 5000,
                text: notification.text,
            }).show();
        }
    }
}