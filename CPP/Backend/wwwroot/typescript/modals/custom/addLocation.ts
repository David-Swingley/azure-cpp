/// <reference path="../events.ts" />

namespace Modals {
    export type AddLocationModalOptions = ModalOptions & {
        heading: string,
        okButtonMessage: string;
        states: any;
        shippingMethods: any;
    }

    export interface IAddLocationActionEvent {
        confirm: boolean;
        name?: string;
        attention?: string;
        address1?: string;
        address2?: string;
        city?: string;
        state?: string;
        zip?: string;
        shippingCarrier?: string;
        shippingCost?: number;
        addressBillingGroup?: string;
    }

    export class AddLocationModal extends Modals.BaseModal {
        private yesButton: HTMLButtonElement;
        private noButton: HTMLButtonElement;

        private loadingAnimation: HTMLDivElement;

        private heading: string;
        private okButtonMessage: string;

        private nameInput: HTMLInputElement;
        private attentionInput: HTMLInputElement;
        private addres1Input: HTMLInputElement;
        private address2Input: HTMLInputElement;
        private cityInput: HTMLInputElement;
        private stateSelect: HTMLSelectElement;
        private zipInput: HTMLInputElement;
        private shippingCarrierSelect: HTMLSelectElement;
        private shippingCostInput: HTMLInputElement;
        private addressBillingGroupInput: HTMLInputElement;

        private statesList: any;
        private shippingMethodsList: any;

        constructor(params: Modals.AddLocationModalOptions) {
            super(params);

            this.heading = params.heading;
            this.okButtonMessage = params.okButtonMessage;
            this.statesList = params.states;
            this.shippingMethodsList = params.shippingMethods;

            this.buildPage();
        }

        private buildPage(): void {
            let html = "<div class='add-location-modal'><h2>" + this.heading + "</h2>";

            html = html + "<div class='input-area'>";
                html = html + "<div class='row'>";
                    html = html + "<div class='form-element'><label>Name:</label><input type='text' class='name'/></div>"; 
                html = html + "</div>";
                html = html + "<div class='row'>";
                    html = html + "<div class='form-element' style='width: 350px;'><label>Attention:</label><input type='text' class='attention'/></div>"; 
                html = html + "</div>";
                html = html + "<div class='row'>";
                    html = html + "<div class='form-element' style='width: 350px;'><label>Address 1:</label><input type='text' class='address1'/></div>"; 
                    html = html + "<div class='form-element' style='width: 150px;'><label>Address 2:</label><input type='text' class='address2'/></div>";
                html = html + "</div>";
                html = html + "<div class='row'>";
                    html = html + "<div class='form-element' style='width: 250px;'><label>City:</label><input type='text' class='city'/></div>"; 
                    html = html + "<div class='form-element' style='width: 75px;'><label>State:</label><select class='pix-select state'></select></div>"; 
                    html = html + "<div class='form-element' style='width: 100px;'><label>Zip:</label><input type='text' class='zip'/></div>";
                html = html + "</div>";
                html = html + "<div class='row'>";
                    html = html + "<div class='form-element' style='width: 200px; margin-bottom: 20px;'><label>Shipping Method:</label><select class='pix-select shippingCarrier'></select></div>";
                    html = html + "<div class='form-element' style='width: 100px;'><label>Shipping Cost:</label><input type='text' class='shippingCost' value='0.00'/></div>";
                    html = html + "<div class='form-element' style='width: 200px;'><label>Address Billing Group:</label><input type='text' class='addressBillingGroup'/></div>";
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

        public ShowConfirm(processingMessage: string): void {
            super.Show();

            this.loadingAnimation = document.querySelector(".add-location-modal .processing") as HTMLDivElement;

            this.yesButton = document.querySelector(".add-location-modal .yes") as HTMLButtonElement;
            this.noButton = document.querySelector(".add-location-modal .no") as HTMLButtonElement;

            this.nameInput = document.querySelector(".add-location-modal .input-area .name") as HTMLInputElement;
            this.attentionInput = document.querySelector(".add-location-modal .input-area .attention") as HTMLInputElement;
            this.addres1Input = document.querySelector(".add-location-modal .input-area .address1") as HTMLInputElement;
            this.address2Input = document.querySelector(".add-location-modal .input-area .address2") as HTMLInputElement;
            this.cityInput = document.querySelector(".add-location-modal .input-area .city") as HTMLInputElement;
            this.stateSelect = document.querySelector(".add-location-modal .input-area .state") as HTMLSelectElement;
            this.zipInput = document.querySelector(".add-location-modal .input-area .zip") as HTMLInputElement;
            this.shippingCarrierSelect = document.querySelector(".add-location-modal .input-area .shippingCarrier") as HTMLSelectElement;
            this.shippingCostInput = document.querySelector(".add-location-modal .input-area .shippingCost") as HTMLInputElement;
            this.addressBillingGroupInput = document.querySelector(".add-location-modal .input-area .addressBillingGroup") as HTMLInputElement;

            let stateSelectSlimSelect = new SlimSelect({
                select: this.stateSelect,
                deselectLabel: '<span class="red">✖</span>',
                showSearch: true,
                closeOnSelect: true,
                allowDeselect: true,
                data: this.statesList
            });

            let shippingCarrierSlimSelect = new SlimSelect({
                select: this.shippingCarrierSelect,
                placeholder: "Please select a method",
                deselectLabel: '<span class="red">✖</span>',
                showSearch: true,
                closeOnSelect: true,
                allowDeselect: true,
                data: this.shippingMethodsList
            });

            this.stateSelect.value = null;
            this.shippingCarrierSelect.value = null;

            this.yesButton.addEventListener("click", () => {
                this.nameInput.classList.remove("invalid");
                this.addres1Input.classList.remove("invalid");
                this.cityInput.classList.remove("invalid");
                this.stateSelect.classList.remove("invalid");
                this.zipInput.classList.remove("invalid");
                this.shippingCostInput.classList.remove("invalid");

                if (this.validateInputs()) {
                    this.setButtonState(true);

                    this.showLoadingAnimation();
                    this.fireActionEvent({
                        confirm: true,
                        name: this.nameInput.value,
                        attention: this.attentionInput.value,
                        address1: this.addres1Input.value,
                        address2: this.address2Input.value,
                        city: this.cityInput.value,
                        state: this.stateSelect.value,
                        zip: this.zipInput.value,
                        shippingCarrier: this.shippingCarrierSelect.value,
                        shippingCost: parseFloat(this.shippingCostInput.value),
                        addressBillingGroup: this.addressBillingGroupInput.value,
                    });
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

            if (this.nameInput.value.trim().length <= 0) {
                this.nameInput.classList.add("invalid");
                anyFailed = true;
            }

            if (this.addres1Input.value.trim().length <= 0) {
                this.addres1Input.classList.add("invalid");
                anyFailed = true;
            }

            if (this.cityInput.value.trim().length <= 0) {
                this.cityInput.classList.add("invalid");
                anyFailed = true;
            }

            if (this.stateSelect.selectedIndex < 1) {
                this.stateSelect.classList.add("invalid");
                anyFailed = true;
            }

            if (this.zipInput.value.trim().length <= 0) {
                this.zipInput.classList.add("invalid");
                anyFailed = true;
            }

            if (this.shippingCostInput.value.trim().length < 1) {
                this.shippingCostInput.classList.add("invalid");
                anyFailed = true;
            }
            else if (isNaN(parseFloat(this.shippingCostInput.value.trim()))) {
                this.shippingCostInput.classList.add("invalid");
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

        private actionEventDispatcher = new EventDispatcher<IAddLocationActionEvent>();
        private fireActionEvent(event: IAddLocationActionEvent) {
            this.actionEventDispatcher.fire(event);
        }

        public onActionFired(handler: Handler<IAddLocationActionEvent>) {
            this.actionEventDispatcher.subscribe(handler);
        }
    }
}