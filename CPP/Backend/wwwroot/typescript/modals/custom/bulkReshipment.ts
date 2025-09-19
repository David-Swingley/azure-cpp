/// <reference path="../events.ts" />

namespace Modals {
    export type BulkReshipmentModalOptions = ModalOptions & {
        heading: string,
        message: string,
        okButtonMessage: string;
        shippedOrderIds: any;
    }

    export interface IBulkReshipmentActionEvent {
        confirm: boolean;
        order?: any[];
    }

    export class BulkReshipmentModal extends Modals.BaseModal {
        private yesButton: HTMLButtonElement;
        private noButton: HTMLButtonElement;

        private loadingAnimation: HTMLDivElement;

        private heading: string;
        private message: string;
        private okButtonMessage: string;
        private shippedOrderIds: any[];

        private allInputs: any[];

        constructor(params: Modals.BulkReshipmentModalOptions) {
            super(params);

            this.heading = params.heading;
            this.message = params.message;
            this.okButtonMessage = params.okButtonMessage;
            this.shippedOrderIds = params.shippedOrderIds;

            this.buildPage();
        }

        private buildPage(): void {
            let html = "<div class='reshipment-modal'><h2>" + this.heading + "</h2><p>" + this.message + "</p>";

            html = html + "<div class='input-area'>";
            html = html + "<div class='input-container'>";
            html = html + "<div class='form-element' style='margin-bottom: 0.5rem;'>";
            html = html + "<label>Add Shipping Charge:</label><input type='text' class='shippingCharge' value='0.00' style='width: 800px;' required/>";
            html = html + "</div>";
            html = html + "<div class='form-element' style='margin-bottom: 0.5rem;'>";
            html = html + "<label>Special Instructions:</label><input type='text' class='specialInstructions' value='' style='width: 800px;'/>";
            html = html + "</div>";
            html = html + "</div>";
            html = html + "</div>";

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

        public showConfirm(processingMessage: string): void {
            this.ShowConfirm("", "", processingMessage);
        }

        private ShowConfirm(label: string, identifier: string, processingMessage: string): void {
            super.Show();

            let messageDiv = document.querySelector(".reshipment-modal .processingMessage") as HTMLDivElement;
            messageDiv.innerHTML = processingMessage;

            this.loadingAnimation = document.querySelector(".reshipment-modal .processing") as HTMLDivElement;

            this.yesButton = document.querySelector(".reshipment-modal .yes") as HTMLButtonElement;
            this.noButton = document.querySelector(".reshipment-modal .no") as HTMLButtonElement;

            this.allInputs = document.querySelectorAll(".reshipment-modal input[type='text']") as unknown as HTMLInputElement[];

            this.yesButton.addEventListener("click", () => {
                for (let tb of this.allInputs) {
                    tb.classList.remove("invalid");
                }

                if (this.validateInputs()) {

                    let newOrder = {} as any;

                    newOrder.shippedOrderIds = this.shippedOrderIds;
                    newOrder.shippingCharge = (document.querySelector(".shippingCharge") as HTMLInputElement).value;
                    newOrder.specialInstructions = (document.querySelector(".specialInstructions") as HTMLInputElement).value;

                    this.setButtonState(true);
                    this.showLoadingAnimation();

                    this.fireActionEvent({ confirm: true, order: newOrder });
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

            let count = 0;

            for (let tb of this.allInputs) {
                if (tb.required && tb.value.trim().length <= 0) {
                    tb.classList.add("invalid");
                    anyFailed = true;
                }

                count += 1;
            }

            if (count < 1) {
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

        private handleInputKeypress(evt) {
            let theEvent = (evt || window.event) as KeyboardEvent;
            let key = theEvent.keyCode || theEvent.which;
            let val = String.fromCharCode(key);
            var regex = /[0-9]/;
            if (!regex.test(val)) {
                theEvent.returnValue = false;
                if (theEvent.preventDefault) theEvent.preventDefault();
            }
        }

        private actionEventDispatcher = new EventDispatcher<IBulkReshipmentActionEvent>();
        private fireActionEvent(event: IBulkReshipmentActionEvent) {
            this.actionEventDispatcher.fire(event);
        }

        public onActionFired(handler: Handler<IBulkReshipmentActionEvent>) {
            this.actionEventDispatcher.subscribe(handler);
        }
    }
}