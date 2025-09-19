/// <reference path="../events.ts" />

namespace Modals {
    export type RenewalModalOptions = ModalOptions & {
        heading: string,
        message: string,
        okButtonMessage: string;
    }

    export interface IRenewalActionEvent {
        confirm: boolean;
        invoice?: string;
        renewalDate?: string;
    }

    export class RenewalModal extends Modals.BaseModal {
        private yesButton: HTMLButtonElement;
        private noButton: HTMLButtonElement;
        private nameSpan: HTMLSpanElement;
        private labelSpan: HTMLSpanElement;

        private loadingAnimation: HTMLDivElement;

        private heading: string;
        private message: string;
        private okButtonMessage: string;

        private invoiceInput: HTMLInputElement;
        private renewalDateInput: HTMLInputElement;

        constructor(params: Modals.RenewalModalOptions) {
            super(params);

            this.heading = params.heading;
            this.message = params.message;
            this.okButtonMessage = params.okButtonMessage;

            this.buildPage();
        }

        private buildPage(): void {
            let html = "<div class='renewal-modal'><h2>" + this.heading + "</h2><p>" + this.message + "</p>";

            html = html + "<div class='input-area'><div class='form-element'><label>Invoice #:</label><input type='text' class='invoiceNumber' /></div><div class='form-element'><label>Expiration Date:</label><input type='text' class='expirationDate' /></div></div>";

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

            this.labelSpan = document.querySelector(".renewal-modal .modalLabel") as HTMLSpanElement;
            this.labelSpan.innerHTML = label;

            this.nameSpan = document.querySelector(".renewal-modal .modalIdentifier") as HTMLSpanElement;
            this.nameSpan.innerHTML = identifier;

            let messageDiv = document.querySelector(".renewal-modal .processingMessage") as HTMLDivElement;
            messageDiv.innerHTML = processingMessage;

            this.loadingAnimation = document.querySelector(".renewal-modal .processing") as HTMLDivElement;

            this.yesButton = document.querySelector(".renewal-modal .yes") as HTMLButtonElement;
            this.noButton = document.querySelector(".renewal-modal .no") as HTMLButtonElement;

            this.invoiceInput = document.querySelector(".renewal-modal .input-area .invoiceNumber") as HTMLInputElement;
            this.renewalDateInput = document.querySelector(".renewal-modal .input-area .expirationDate") as HTMLInputElement;

            let d = new Date();

            flatpickr(this.renewalDateInput, {
                defaultDate: d.toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }),
                dateFormat: "m/d/Y",
                maxDate: new Date().fp_incr(365),
                minDate: d,
                monthSelectorType: "static",
                allowInput: true
            });

            this.yesButton.addEventListener("click", () => {
                this.invoiceInput.classList.remove("invalid");
                this.renewalDateInput.classList.remove("invalid");

                if (this.validateInputs()) {
                    this.setButtonState(true);

                    this.showLoadingAnimation();
                    this.fireActionEvent({ confirm: true, invoice: this.invoiceInput.value, renewalDate: this.renewalDateInput.value });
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

            if (this.invoiceInput.value.trim().length <= 0) {
                this.invoiceInput.classList.add("invalid");
                anyFailed = true;
            }

            if (this.invoiceInput.value.length > 20) {
                this.invoiceInput.classList.add("invalid");
                anyFailed = true;
            }

            if (this.invoiceInput.value.length < 1) {
                this.invoiceInput.classList.add("invalid");
                anyFailed = true;
            }

            if (this.renewalDateInput.value.trim().length <= 0) {
                this.renewalDateInput.classList.add("invalid");
                anyFailed = true;
            }

            if (isNaN(Date.parse(this.renewalDateInput.value))) {
                this.renewalDateInput.classList.add("invalid");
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

        private actionEventDispatcher = new EventDispatcher<IRenewalActionEvent>();
        private fireActionEvent(event: IRenewalActionEvent) {
            this.actionEventDispatcher.fire(event);
        }

        public onActionFired(handler: Handler<IRenewalActionEvent>) {
            this.actionEventDispatcher.subscribe(handler);
        }
    }
}