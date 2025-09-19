//import { Modal, ModalOptions } from "../components/modal.js";
//import { Handler, EventDispatcher } from "../components/events.js";

/// <reference path="./events.ts" />

namespace Modals {
    export type ConfirmModalOptions = ModalOptions & {
        heading: string,
        message: string,
        okButtonMessage: string,
        error?: string;
    }

    export interface IConfirmActionEvent {
        confirm: boolean;
    }

    export class ConfirmModal extends Modals.BaseModal {
        private yesButton: HTMLButtonElement;
        private noButton: HTMLButtonElement;
        private nameSpan: HTMLSpanElement;
        private labelSpan: HTMLSpanElement;

        private loadingAnimation: HTMLDivElement;

        private heading: string;
        private message: string;
        private error: string;
        private okButtonMessage: string;

        constructor(params: Modals.ConfirmModalOptions) {
            super(params);

            this.heading = params.heading;
            this.message = params.message;
            this.okButtonMessage = params.okButtonMessage;
            this.error = params.error;

            this.buildPage();
        }

        private buildPage(): void {
            let html = "<div class='confirm-modal'><h2>" + this.heading + "</h2><p>" + this.message + "</p>";

            html = html + "<p><span class='modalLabel'></span>: <b><span class='modalIdentifier'></span></b></p>";

            html = this.error ? (html + "<p class='error'> " + this.error + "</p>") : html;

            html = html + "<div class='processing' style='display: none;'>";
                html = html + "<div class='loader'>";
                    html = html + "<svg class='spinner' viewBox='0 0 66 66' xmlns='http://www.w3.org/2000/svg'>";
                        html = html + "<circle class='path' fill='none' stroke-width='6' stroke-linecap='round' cx='33' cy='33' r='30'></circle>";
                    html = html + "</svg>";
                html = html + "</div>";
                html = html + "<div class='status-message'><p class='processingMessage'></p></div>";
            html = html + "</div>";

            html = html + "<button class='yes'" + (this.error ? "disabled" : "") + ">" + this.okButtonMessage + "</button><button class='no'>No, go back</button></div>";

            super.SetContent(html);
        }

        public ShowConfirm(label: string, identifier: string, processingMessage: string): void {
            super.Show();

            this.labelSpan = document.querySelector(".confirm-modal .modalLabel") as HTMLSpanElement;
            this.labelSpan.innerHTML = label;

            this.nameSpan = document.querySelector(".confirm-modal .modalIdentifier") as HTMLSpanElement;
            this.nameSpan.innerHTML = identifier;

            let messageDiv = document.querySelector(".confirm-modal .processingMessage") as HTMLDivElement;
            messageDiv.innerHTML = processingMessage;

            this.loadingAnimation = document.querySelector(".confirm-modal .processing") as HTMLDivElement;

            this.yesButton = document.querySelector(".confirm-modal .yes") as HTMLButtonElement;
            this.noButton = document.querySelector(".confirm-modal .no") as HTMLButtonElement;

            this.yesButton.addEventListener("click", () => {
                this.setButtonState(true);

                this.showLoadingAnimation();
                this.fireActionEvent({ confirm: true });
            });
            this.noButton.addEventListener("click", () => {
                this.fireActionEvent({ confirm: false });
                this.destroy();
            });
        }

        public destroy(): void {
            super.Hide();
        }

        private setButtonState(disabled: boolean = false) {
            this.yesButton.disabled = disabled;
            this.noButton.disabled = disabled;
        }


        private showLoadingAnimation() {
            this.loadingAnimation.style.display = "block";
        }

        private hideLoadingAnimation() {
            this.loadingAnimation.style.display = "none";
        }

        private actionEventDispatcher = new EventDispatcher<IConfirmActionEvent>();
        private fireActionEvent(event: IConfirmActionEvent) {
            this.actionEventDispatcher.fire(event);
        }

        public onActionFired(handler: Handler<IConfirmActionEvent>) {
            this.actionEventDispatcher.subscribe(handler);
        }
    }
}