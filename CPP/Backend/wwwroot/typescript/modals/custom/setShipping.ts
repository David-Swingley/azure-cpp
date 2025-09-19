/// <reference path="../events.ts" />

namespace Modals {
    export type SetShippingModalOptions = ModalOptions & {
        heading: string,
        message: string,
        okButtonMessage: string;
        shippingMethods: any;
    }

    export interface ISetShippingActionEvent {
        confirm: boolean;
        shippingProvider?: string;
    }

    export class SetShippingModal extends Modals.BaseModal {
        private yesButton: HTMLButtonElement;
        private noButton: HTMLButtonElement;
        private nameSpan: HTMLSpanElement;
        private labelSpan: HTMLSpanElement;

        private loadingAnimation: HTMLDivElement;

        private heading: string;
        private message: string;
        private okButtonMessage: string;

        private shippingSelect: HTMLSelectElement;

        private shippingMethodsList: any;

        constructor(params: Modals.SetShippingModalOptions) {
            super(params);

            this.heading = params.heading;
            this.message = params.message;
            this.okButtonMessage = params.okButtonMessage;
            this.shippingMethodsList = params.shippingMethods;

            this.buildPage();
        }

        private buildPage(): void {
            let html = "<div class='set-shipping-modal'><h2>" + this.heading + "</h2><p>" + this.message + "</p>";

            html = html + "<div class='input-area'><div class='form-element'>";
            html = html + "<label>Shipping Method:</label><select class='pix-select shippingSelect'></select>";
            html = html + "</div></div > ";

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

            this.labelSpan = document.querySelector(".set-shipping-modal .modalLabel") as HTMLSpanElement;
            this.labelSpan.innerHTML = label;

            this.nameSpan = document.querySelector(".set-shipping-modal .modalIdentifier") as HTMLSpanElement;
            this.nameSpan.innerHTML = identifier;

            let messageDiv = document.querySelector(".set-shipping-modal .processingMessage") as HTMLDivElement;
            messageDiv.innerHTML = processingMessage;

            this.loadingAnimation = document.querySelector(".set-shipping-modal .processing") as HTMLDivElement;

            this.yesButton = document.querySelector(".set-shipping-modal .yes") as HTMLButtonElement;
            this.noButton = document.querySelector(".set-shipping-modal .no") as HTMLButtonElement;

            this.shippingSelect = document.querySelector(".set-shipping-modal .input-area .shippingSelect") as HTMLSelectElement

            let select = new SlimSelect({
                select: this.shippingSelect,
                placeholder: "Please select a method",
                deselectLabel: '<span class="red">✖</span>',
                showSearch: true,
                closeOnSelect: true,
                allowDeselect: true,
                data: this.shippingMethodsList
            });

            this.yesButton.addEventListener("click", () => {
                this.shippingSelect.classList.remove("invalid");

                if (this.validateInputs()) {
                    this.setButtonState(true);

                    this.showLoadingAnimation();
                    this.fireActionEvent({ confirm: true, shippingProvider: this.shippingSelect.selectedOptions[0].value});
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

            if (this.shippingSelect.selectedIndex == 0) {
                this.shippingSelect.classList.add("invalid");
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

        private actionEventDispatcher = new EventDispatcher<ISetShippingActionEvent>();
        private fireActionEvent(event: ISetShippingActionEvent) {
            this.actionEventDispatcher.fire(event);
        }

        public onActionFired(handler: Handler<ISetShippingActionEvent>) {
            this.actionEventDispatcher.subscribe(handler);
        }
    }
}