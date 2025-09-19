/// <reference path="../events.ts" />

namespace Modals {
    export type ReshipmentModalOptions = ModalOptions & {
        heading: string,
        message: string,
        okButtonMessage: string;
        order: any;
        states: any;
        shippingMethods: any;
    }

    export interface IReshipmentActionEvent {
        confirm: boolean;
        order?: any[];
    }

    export class ReshipmentModal extends Modals.BaseModal {
        private checkboxAll: HTMLInputElement;
        private yesButton: HTMLButtonElement;
        private noButton: HTMLButtonElement;
        private nameSpan: HTMLSpanElement;
        private labelSpan: HTMLSpanElement;

        private loadingAnimation: HTMLDivElement;
        private shippingSelect: HTMLSelectElement;
        private updateAddressSelect: HTMLSelectElement;
        private stateSelect: HTMLSelectElement;

        private heading: string;
        private message: string;
        private okButtonMessage: string;

        private order: any;
        private statesList: any;
        private reshipmentItems: any[];
        private shippingMethodsList: any;

        private allInputs: any[];
        private allCheckBoxes: any[];

        constructor(params: Modals.ReshipmentModalOptions) {
            super(params);

            this.heading = params.heading;
            this.message = params.message;
            this.okButtonMessage = params.okButtonMessage;
            this.order = params.order;
            this.statesList = params.states;
            this.shippingMethodsList = params.shippingMethods;

            this.buildPage();
        }

        private buildPage(): void {
            let html = "<div class='reshipment-modal'><h2>" + this.heading + "</h2><p>" + this.message + "</p>";

            html = html + "<div class='input-area'>";
                html = html + "<div class='input-container'>";
                    html = html + "<div style='display: flex'>";
                        html = html + "<div class='form-element' style='margin-bottom: 0.5rem;'>";
                            html = html + "<label>Name:</label><input type='text' class='name' style='width: 800px;' value='" + this.order.name + "' required/>";
                        html = html + "</div>";
                    html = html + "</div>";

                    html = html + "<div style='display: flex'>";
                        html = html + "<div class='form-element' style='margin-bottom: 0.5rem;'>";
                            html = html + "<label>Attn:</label><input type='text' class='attention' style='width: 380px;' value='" + this.order.attention + "' required/>";
                        html = html + "</div>";
                    html = html + "</div>";

                    html = html + "<div style='display: flex'>";
                        html = html + "<div class='form-element' style='margin-bottom: 0.5rem; margin-right: 2rem;'>";
                            html = html + "<label>Address1:</label><input type='text' class='address1' style='width: 380px;' value='" + this.order.address1 + "' required/>";
                        html = html + "</div>";
                        html = html + "<div class='form-element'>";
                            html = html + "<label>Address2:</label><input type='text' class='address2' style='width: 380px;' value='" + this.order.address2 + "'/>";
                        html = html + "</div>";
                    html = html + "</div>";

                    html = html + "<div style='display: flex'>";
                        html = html + "<div class='form-element' style='margin-bottom: 0.5rem; margin-right: 2rem;'>";
                            html = html + "<label>City:</label><input type='text' class='city' style='width: 380px;' value='" + this.order.city + "' required/>";
                        html = html + "</div>";
                        html = html + "<div class='form-element' style='margin-right: 2rem;'>";
                            html = html + "<label>State:</label><select class='pix-select stateSelect' style='width: 170px;'></select>";
                        html = html + "</div>";
                        html = html + "<div class='form-element'>";
                            html = html + "<label>Zip:</label><input type='text' class='zip' style='width: 100px;' value='" + this.order.zip + "' required/>";
                        html = html + "</div>";
                    html = html + "</div>";


                    html = html + "<div style='display: flex; margin-top: 2rem;'>";
                        html = html + "<div class='form-element' style='margin-right: 2rem;'>";
                            html = html + "<label>Update Location Address:</label><select class='pix-select updateAddressSelect' style='width: 150px'><option value='true'>Yes</option><option value='false'>No</option></select>";
                        html = html + "</div>";
                        html = html + "<div class='form-element' style='margin-right: 2rem;'>";
                            html = html + "<label>Update Shipping Method:</label><select class='pix-select shippingSelect' style='width: 230px;'></select>";
                        html = html + "</div>";
                        html = html + "<div class='form-element' style='margin-right: 2rem;'>";
                            html = html + "<label>Add Shipping Charge:</label><input type='text' class='shippingCharge' value='0.00' style='width: 125px;' required/>";
                        html = html + "</div>";
                        html = html + "<div class='form-element' style='margin-right: 2rem;'>";
                            html = html + "<label>Special Instructions:</label><input type='text' class='specialInstructions' value='' style='width: 325px;' required/>";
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
                            for (const item of this.order.items) {
                                html = html + "<div class='row' data-idx='" + i + "'>";
                                html = html + "<div class='cell ckbox'>" + this.buildCheckbox(item.shippedOrderItemId) + "</div><div class='cell item'>" + item.item + "</div><div class='cell desc'>" + item.description + "</div><div class='form-element' style='align-items: center;width: 150px;align-items: center;justify-content: center;'><input class='pix-input qtyToReship' type='text' style='width: 50px;' value='" + item.quantity + "' /></div>";
                                html = html + "</div>";
                                i += 1;
                            }
                        html = html + "</div>";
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


            this.shippingSelect = document.querySelector(".reshipment-modal .input-area .shippingSelect") as HTMLSelectElement

            let select = new SlimSelect({
                select: this.shippingSelect,
                showSearch: false,
                closeOnSelect: true,
                data: this.shippingMethodsList
            });

            select.setSelected(this.order.shippingCarrier);


            this.updateAddressSelect = document.querySelector(".reshipment-modal .input-area .updateAddressSelect") as HTMLSelectElement

            let select2 = new SlimSelect({
                select: this.updateAddressSelect,
                showSearch: false,
                closeOnSelect: true,
            });


            this.stateSelect = document.querySelector(".reshipment-modal .input-area .stateSelect") as HTMLSelectElement

            let select3 = new SlimSelect({
                select: this.stateSelect,
                showSearch: false,
                closeOnSelect: true,
                data: this.statesList
            });

            select3.setSelected(this.order.state);


            this.yesButton = document.querySelector(".reshipment-modal .yes") as HTMLButtonElement;
            this.noButton = document.querySelector(".reshipment-modal .no") as HTMLButtonElement;

            this.allCheckBoxes = document.querySelectorAll(".reshipment-modal .rows input[type='checkbox']") as unknown as HTMLInputElement[];
            this.allInputs = document.querySelectorAll(".reshipment-modal input[type='text']") as unknown as HTMLInputElement[];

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


            this.yesButton.addEventListener("click", () => {
                for (let tb of this.allInputs) {
                    tb.classList.remove("invalid");
                }

                if (this.validateInputs()) {

                    let newOrder = {} as any;

                    newOrder.shippedOrderId = this.order.shippedOrderId;
                    newOrder.name = (document.querySelector(".name") as HTMLInputElement).value;
                    newOrder.attention = (document.querySelector(".attention") as HTMLInputElement).value;
                    newOrder.address1 = (document.querySelector(".address1") as HTMLInputElement).value;
                    newOrder.address2 = (document.querySelector(".address2") as HTMLInputElement).value;
                    newOrder.city = (document.querySelector(".city") as HTMLInputElement).value;
                    newOrder.state = this.stateSelect.selectedOptions[0].value;
                    newOrder.zip = (document.querySelector(".zip") as HTMLInputElement).value;
                    newOrder.updateLocationAddress = this.updateAddressSelect.selectedOptions[0].value;
                    newOrder.shippingCarrier = this.shippingSelect.selectedOptions[0].value;
                    newOrder.shippingCharge = (document.querySelector(".shippingCharge") as HTMLInputElement).value;
                    newOrder.specialInstructions = (document.querySelector(".specialInstructions") as HTMLInputElement).value;

                    newOrder.items = [];

                    for (let tb of this.allCheckBoxes) {
                        if (tb.checked) {
                            let id = tb.id.replace("checkbox-", "");

                            let item = {} as any;

                            item.ItemId = id;
                            item.Quantity = (tb.closest(".row").querySelector(".qtyToReship") as HTMLInputElement).value;

                            newOrder.items.push(item);
                        }
                    }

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

                if ((tb as HTMLInputElement).classList.contains("qtyToReship")) {
                    if (parseInt(tb.value.trim()) <= 0) {
                        tb.classList.add("invalid");
                        anyFailed = true;
                    }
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

        private actionEventDispatcher = new EventDispatcher<IReshipmentActionEvent>();
        private fireActionEvent(event: IReshipmentActionEvent) {
            this.actionEventDispatcher.fire(event);
        }

        public onActionFired(handler: Handler<IReshipmentActionEvent>) {
            this.actionEventDispatcher.subscribe(handler);
        }
    }
}