/// <reference path="../events.ts" />

namespace Modals {
    export type SetShipDateModalOptions = ModalOptions & {
        heading: string,
        message: string,
        okButtonMessage: string;
    }

    export interface ISetShipDateActionEvent {
        confirm: boolean;
        shipDate?: string;
    }

    export class SetShipDateModal extends Modals.BaseModal {
        private yesButton: HTMLButtonElement;
        private noButton: HTMLButtonElement;
        private nameSpan: HTMLSpanElement;
        private labelSpan: HTMLSpanElement;

        private loadingAnimation: HTMLDivElement;

        private heading: string;
        private message: string;
        private okButtonMessage: string;

        private shipDateInput: HTMLInputElement;

        constructor(params: Modals.SetShipDateModalOptions) {
            super(params);

            this.heading = params.heading;
            this.message = params.message;
            this.okButtonMessage = params.okButtonMessage;

            this.buildPage();
        }

        private buildPage(): void {
            let html = "<div class='set-ship-date-modal'><h2>" + this.heading + "</h2><p>" + this.message + "</p>";

            html = html + "<div class='input-area'><div class='form-element'><label>Ship Date:</label><input type='text' class='shipDate' /></div></div>";

            html = html + "<p><span class='modalLabel'></span>: <b><span class='modalIdentifier'></span></b></p>";

            html = html + "<div class='processing' style='display: none;'>";
                html = html + "<div class='loader'>";
                    html = html + "<svg class='spinner' viewBox='0 0 66 66' xmlns='http://www.w3.org/2000/svg'>";
                        html = html + "<circle class='path' fill='none' stroke-width='6' stroke-linecap='round' cx='33' cy='33' r='30'></circle>";
                    html = html + "</svg>";
                html = html + "</div>";
                html = html + "<div class='status-message'><p class='processingMessage'></p></div>";
            html = html + "</div>";

            html = html + "<button class='yes'>" + this.okButtonMessage + "</button><button class='no'>No, go back</button></div>";

            super.SetContent(html);
        }

        public ShowConfirm(label: string, identifier: string, processingMessage: string): void {
            super.Show();

            this.labelSpan = document.querySelector(".set-ship-date-modal .modalLabel") as HTMLSpanElement;
            this.labelSpan.innerHTML = label;

            this.nameSpan = document.querySelector(".set-ship-date-modal .modalIdentifier") as HTMLSpanElement;
            this.nameSpan.innerHTML = identifier;

            let messageDiv = document.querySelector(".set-ship-date-modal .processingMessage") as HTMLDivElement;
            messageDiv.innerHTML = processingMessage;

            this.loadingAnimation = document.querySelector(".set-ship-date-modal .processing") as HTMLDivElement;

            this.yesButton = document.querySelector(".set-ship-date-modal .yes") as HTMLButtonElement;
            this.noButton = document.querySelector(".set-ship-date-modal .no") as HTMLButtonElement;

            this.shipDateInput = document.querySelector(".set-ship-date-modal .input-area .shipDate") as HTMLInputElement;

            let d = new Date();

            flatpickr(this.shipDateInput, {
                defaultDate: d.toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }),
                dateFormat: "m/d/Y",
                maxDate: new Date().fp_incr(365),
                minDate: d,
                monthSelectorType: "static",
                allowInput: true
            });

            this.yesButton.addEventListener("click", () => {
                this.shipDateInput.classList.remove("invalid");

                if (this.validateInputs()) {
                    this.setButtonState(true);

                    this.showLoadingAnimation();
                    this.fireActionEvent({ confirm: true, shipDate: this.shipDateInput.value});
                }
            });
            this.noButton.addEventListener("click", () => {
                this.fireActionEvent({ confirm: false });
                this.destroy();
            });
        }

        public destroy(): void {
            super.Hide();
        }

        private validateInputs(): boolean {
            let anyFailed = false;

            if (this.shipDateInput.value.trim().length <= 0) {
                this.shipDateInput.classList.add("invalid");
                anyFailed = true;
            }

            if (isNaN(Date.parse(this.shipDateInput.value))) {
                this.shipDateInput.classList.add("invalid");
                anyFailed = true;
            }

            return !anyFailed;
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

        private actionEventDispatcher = new EventDispatcher<ISetShipDateActionEvent>();
        private fireActionEvent(event: ISetShipDateActionEvent) {
            this.actionEventDispatcher.fire(event);
        }

        public onActionFired(handler: Handler<ISetShipDateActionEvent>) {
            this.actionEventDispatcher.subscribe(handler);
        }
    }
}