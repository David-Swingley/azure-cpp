/// <reference path="../events.ts" />

namespace Modals {
    export type MultiOrderReshipmentModalOptions = ModalOptions & {
        heading: string,
        message: string,
        okButtonMessage: string;
        states: any;
        shippingMethods: any;
        location?: any;
        locations?: any[];
    }

    export interface IMultiOrderReshipmentActionEvent {
        confirm: boolean;
        request?: any;
    }

    export class MultiOrderReshipmentModal extends Modals.BaseModal {
        private heading: string;
        private message: string;
        private okButtonMessage: string;
        private statesList: any;
        private shippingMethodsList: any;

        private location?: any;
        private locations: any[];
        
        private loadingAnimation: HTMLDivElement;
        
        private yesButton: HTMLButtonElement;
        private noButton: HTMLButtonElement;

        private stateSelect: HTMLSelectElement;
        private shippingSelect: HTMLSelectElement;
        
        private allInputs: any[];
        private allCheckBoxes: any[];
        private checkboxAll: HTMLInputElement;

        constructor(params: Modals.MultiOrderReshipmentModalOptions) {
            super(params);

            this.heading = params.heading;
            this.message = params.message;
            this.okButtonMessage = params.okButtonMessage;
            this.statesList = params.states;
            this.shippingMethodsList = params.shippingMethods;

            this.location = params.location;
            this.locations = params.locations ?? [];

            this.buildPage();
        }

        private buildPage(): void {
            let html = "<div class='reshipment-modal'><h2>" + this.heading + "</h2><p>" + this.message + "</p>";

            html = html + "<div class='input-area'>";

            if (this.location) {
                html = html + "<div class='input-container'>";
                    html = html + "<div style='display: flex'>";
                        html = html + "<div class='form-element' style='margin-bottom: 0.5rem;'>";
                            html = html + "<label>Name:</label><input type='text' class='name' style='width: 800px;' value='" + this.location.name + "' required/>";
                        html = html + "</div>";
                    html = html + "</div>";

                    html = html + "<div style='display: flex'>";
                        html = html + "<div class='form-element' style='margin-bottom: 0.5rem;'>";
                            html = html + "<label>Attn:</label><input type='text' class='attention' style='width: 380px;' value='" + this.location.attention + "' required/>";
                        html = html + "</div>";
                    html = html + "</div>";

                    html = html + "<div style='display: flex'>";
                        html = html + "<div class='form-element' style='margin-bottom: 0.5rem; margin-right: 2rem;'>";
                            html = html + "<label>Address1:</label><input type='text' class='address1' style='width: 380px;' value='" + this.location.address1 + "' required/>";
                        html = html + "</div>";
                        html = html + "<div class='form-element'>";
                            html = html + "<label>Address2:</label><input type='text' class='address2' style='width: 380px;' value='" + this.location.address2 + "'/>";
                        html = html + "</div>";
                    html = html + "</div>";

                    html = html + "<div style='display: flex'>";
                        html = html + "<div class='form-element' style='margin-bottom: 0.5rem; margin-right: 2rem;'>";
                            html = html + "<label>City:</label><input type='text' class='city' style='width: 380px;' value='" + this.location.city + "' required/>";
                        html = html + "</div>";
                        html = html + "<div class='form-element' style='margin-right: 2rem;'>";
                            html = html + "<label>State:</label><select class='pix-select stateSelect' style='width: 170px;'></select>";
                        html = html + "</div>";
                        html = html + "<div class='form-element'>";
                            html = html + "<label>Zip:</label><input type='text' class='zip' style='width: 100px;' value='" + this.location.zip + "' required/>";
                        html = html + "</div>";
                    html = html + "</div>";

                    html = html + "<div style='display: flex; margin-top: 2rem;'>";
                        html = html + "<div class='form-element' style='margin-right: 2rem;'>";
                            html = html + "<label>Update Shipping Method:</label><select class='pix-select shippingSelect' style='width: 230px;' required></select>";
                        html = html + "</div>";
                        html = html + "<div class='form-element' style='margin-right: 2rem;'>";
                            html = html + "<label>Add Shipping Charge:</label><input type='text' class='shippingCharge' value='0.00' style='width: 125px;' required/>";
                        html = html + "</div>";
                        html = html + "<div class='form-element' style='margin-right: 2rem;'>";
                            html = html + "<label>Special Instructions:</label><input type='text' class='specialInstructions' value='' style='width: 325px;' />";
                        html = html + "</div>";
                    html = html + "</div>";
                html = html + "</div>";

                html = html + "<div class='item-table'>";
                    html = html + "<div class='table'>";
                        html = html + "<div class='heading'>";
                            html = html + "<div class='column ckbox'>" + this.buildCheckbox("header")  + "</div><div class='column item'>Item</div><div class='column desc'>Description</div><div class='column qty'>Quantity</div>";
                        html = html + "</div>";
                        html = html + "<div class='rows'>";
                            let i = 0;
                            for (const item of this.location.items) {
                                html = html + "<div class='row' data-idx='" + i + "'>";
                                html = html + "<div class='cell ckbox'>" + this.buildCheckbox(item.locationItemId) + "</div><div class='cell item'>" + item.item + "</div><div class='cell desc'>" + item.description + "</div><div class='form-element' style='align-items: center;width: 150px;align-items: center;justify-content: center;'><input class='pix-input qtyToReship' type='text' style='width: 50px;' value='" + item.quantity + "' /></div>";
                                html = html + "</div>";
                                i += 1;
                            }
                        html = html + "</div>";
                    html = html + "</div>";
                html = html + "</div>";
            } else {
                html = html + "<div class='input-container'>";
                    html = html + "<div style='display: flex; margin-top: 2rem;'>";
                        html = html + "<div class='form-element' style='margin-right: 2rem;'>";
                            html = html + "<label>Update Shipping Method:</label><select class='pix-select shippingSelect' style='width: 230px;' required></select>";
                        html = html + "</div>";
                        html = html + "<div class='form-element' style='margin-right: 2rem;'>";
                            html = html + "<label>Add Shipping Charge:</label><input type='text' class='shippingCharge' value='0.00' style='width: 125px;' required/>";
                        html = html + "</div>";
                        html = html + "<div class='form-element' style='margin-right: 2rem;'>";
                            html = html + "<label>Special Instructions:</label><input type='text' class='specialInstructions' value='' style='width: 325px;' />";
                        html = html + "</div>";
                    html = html + "</div>";
                html = html + "</div>";
            }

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

        private buildCheckbox(name: string): string {
            let html = "<div class='form-element checkBox'><div class='pix-checkbox'><input type='checkbox' id='checkbox-" + name + "' checked><label for='checkbox-" + name + "'></label></div></div>";

            return html;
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

            this.allCheckBoxes = document.querySelectorAll(".reshipment-modal .rows input[type='checkbox']") as unknown as HTMLInputElement[];
            this.allInputs = document.querySelectorAll(".reshipment-modal input[type='text']") as unknown as HTMLInputElement[];

            this.shippingSelect = document.querySelector(".reshipment-modal .input-area .shippingSelect") as HTMLSelectElement
            let select1 = new SlimSelect({
                select: this.shippingSelect,
                showSearch: false,
                closeOnSelect: true,
                data: this.shippingMethodsList
            });
            
            if (this.location) {
                select1.setSelected(this.location.shippingCarrier);

                this.stateSelect = document.querySelector(".reshipment-modal .input-area .stateSelect") as HTMLSelectElement
                let select2 = new SlimSelect({
                    select: this.stateSelect,
                    showSearch: false,
                    closeOnSelect: true,
                    data: this.statesList
                });
                select2.setSelected(this.location.state);

                this.checkboxAll = document.getElementById("checkbox-header") as HTMLInputElement;
                this.checkboxAll.addEventListener("change", () => {
                    for (var i = 0; i < this.allCheckBoxes.length; i++) {
                        this.allCheckBoxes[i].checked = this.checkboxAll.checked;

                        const evt = document.createEvent("HTMLEvents");
                        evt.initEvent("change", false, true);
                        this.allCheckBoxes[i].dispatchEvent(evt);
                    }
                });

                this.allInputs.forEach(tb => {
                    if ((tb as HTMLInputElement).classList.contains("qtyToReship")) {
                        tb.addEventListener("keypress", (evt) => this.handleInputKeypress(evt));
                    }
                });
            }
           
            this.yesButton.addEventListener("click", () => {
                for (let tb of this.allInputs) {
                    tb.classList.remove("invalid");
                }
                this.shippingSelect.classList.remove("invalid");

                if (this.validateInputs()) {
                    let request = {} as any;

                    if (this.location) {
                        request.MultiOrderLocationId = this.location.locationId;
                        request.name = (document.querySelector(".name") as HTMLInputElement).value;
                        request.attention = (document.querySelector(".attention") as HTMLInputElement).value;
                        request.address1 = (document.querySelector(".address1") as HTMLInputElement).value;
                        request.address2 = (document.querySelector(".address2") as HTMLInputElement).value;
                        request.city = (document.querySelector(".city") as HTMLInputElement).value;
                        request.state = this.stateSelect.selectedOptions[0].value;
                        request.zip = (document.querySelector(".zip") as HTMLInputElement).value;
                        request.shippingCarrier = this.shippingSelect.selectedOptions[0].value;
                        request.shippingCharge = (document.querySelector(".shippingCharge") as HTMLInputElement).value;
                        request.specialInstructions = (document.querySelector(".specialInstructions") as HTMLInputElement).value;

                        request.items = [];

                        for (let tb of this.allCheckBoxes) {
                            if (tb.checked) {
                                let id = tb.id.replace("checkbox-", "");

                                let item = {} as any;

                                item.ItemId = id;
                                item.Quantity = (tb.closest(".row").querySelector(".qtyToReship") as HTMLInputElement).value;

                                request.items.push(item);
                            }
                        }
                    } else {
                        request.multiOrderLocationIds = this.locations.map(l => l.locationId);
                        request.shippingCarrier = this.shippingSelect.selectedOptions[0].value;
                        request.shippingCharge = (document.querySelector(".shippingCharge") as HTMLInputElement).value;
                        request.specialInstructions = (document.querySelector(".specialInstructions") as HTMLInputElement).value;
                    }

                    this.setButtonState(true);
                    this.showLoadingAnimation();

                    this.fireActionEvent({ confirm: true, request: request });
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

                if ((tb as HTMLInputElement).classList.contains("qtyToReship")) {
                    if (parseInt(tb.value.trim()) <= 0) {
                        tb.classList.add("invalid");
                        anyFailed = true;
                    }
                }

                count += 1;
            }

            if (!this.shippingSelect.value) {
                this.shippingSelect.classList.add("invalid");
                anyFailed = true;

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

        private actionEventDispatcher = new EventDispatcher<IMultiOrderReshipmentActionEvent>();

        private fireActionEvent(event: IMultiOrderReshipmentActionEvent) {
            this.actionEventDispatcher.fire(event);
        }

        public onActionFired(handler: Handler<IMultiOrderReshipmentActionEvent>) {
            this.actionEventDispatcher.subscribe(handler);
        }
    }
}