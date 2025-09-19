//import { Modal, ModalOptions } from "../components/modal.js";
//import { Handler, EventDispatcher } from "../components/events.js";

/// <reference path="./events.ts" />

namespace Modals {
    export interface ITimeoutActionEvent {
        logoff: boolean;
    }

    export class TimeoutModal extends Modals.BaseModal {
        private timeoutId: number;
        private confirmButton: HTMLButtonElement;
        private logoffButton: HTMLButtonElement;

        constructor(params: Modals.ModalOptions) {
            super(params);
            this.buildPage();
        }

        private buildPage(): void {
            let html = "<div class='timeout-modal'><h2>Session Timeout</h2><p>Your session is about to expire.  You will be logged out in</p>";

            html = html + "<div class='timer'><span id='timer-secs'></span><div class='label'> seconds</div></div>";

            html = html + "<button class='confirm'>Keep me logged in</button><button class='logoff'>Log me out</button></div>";

            super.SetContent(html);
        }

        public ShowCountdown(expire: Date): void {
            super.Show();
            this.setupTimer(expire);

            this.confirmButton = document.querySelector(".timeout-modal .confirm") as HTMLButtonElement;
            this.logoffButton = document.querySelector(".timeout-modal .logoff") as HTMLButtonElement;

            this.confirmButton.addEventListener("click", () => {
                this.destroy(false);
            });
            this.logoffButton.addEventListener("click", () => {
                this.destroy(true);
            });
        }

        private setupTimer(expire: Date): void {
            let endDate = expire.getTime();
            let now = new Date().getTime();
            let t = endDate - now;
            let secs = Math.floor((t % (1000 * 60)) / 1000);
            document.getElementById("timer-secs").innerHTML = ("0" + secs).slice(-2);

            this.timeoutId = setInterval(() => {
                let now = new Date().getTime();
                let t = endDate - now;

                if (t >= 0) {
                    let secs = Math.floor((t % (1000 * 60)) / 1000);
                    document.getElementById("timer-secs").innerHTML = ("0" + secs).slice(-2);
                } else {
                    this.destroy(true);
                }
            }, 1000);
        }

        private destroy(action: boolean): void {

            //this.confirmButton.removeEventListener("click", this.ConfirmClickedHandler);
            //this.logoffButton.removeEventListener("click", this.LogoffClickedHandler);

            clearTimeout(this.timeoutId);
            this.fireActionEvent({ logoff: action });
            super.Hide();
        }

        private actionEventDispatcher = new EventDispatcher<ITimeoutActionEvent>();
        private fireActionEvent(event: ITimeoutActionEvent) {
            this.actionEventDispatcher.fire(event);
        }

        public onActionFired(handler: Handler<ITimeoutActionEvent>) {
            this.actionEventDispatcher.subscribe(handler);
        }
    }
}