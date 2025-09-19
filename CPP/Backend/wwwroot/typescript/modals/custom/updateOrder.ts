/// <reference path="../events.ts" />

namespace Modals {
    export type UpdateModalOptions = ModalOptions & {
        heading: string,
        message: string,
        okButtonMessage: string;
        originalItems: any[];
    }

    export interface IUpdateActionEvent {
        confirm: boolean;
        items?: any[];
    }

    export class UpdateOrderModal extends Modals.BaseModal {
        private checkboxAll: HTMLInputElement;
        private yesButton: HTMLButtonElement;
        private noButton: HTMLButtonElement;
        private nameSpan: HTMLSpanElement;
        private labelSpan: HTMLSpanElement;

        private loadingAnimation: HTMLDivElement;

        private heading: string;
        private message: string;
        private okButtonMessage: string;

        private originalItems: any[];
        private updateItems: any[];

        private allInputs: any[];

        constructor(params: Modals.UpdateModalOptions) {
            super(params);

            this.heading = params.heading;
            this.message = params.message;
            this.okButtonMessage = params.okButtonMessage;
            this.originalItems = params.originalItems;

            this.buildPage();
        }

        private buildPage(): void {
            let html = "<div class='update-order-modal'><h2>" + this.heading + "</h2><p>" + this.message + "</p>";

            html = html + "<div class='input-area'>";
                html = html + "<div class='item-table'>";
                    html = html + "<div class='table'>";
                        html = html + "<div class='heading'>";
                            html = html + "<div class='column ckbox'>" + this.buildCheckbox("header")  + "</div><div class='column item'>Item</div><div class='column desc'>Description</div><div class='column qty'>Quantity</div><div class='column qtyReplace'>New Quantity</div>";
                        html = html + "</div>";
                        html = html + "<div class='rows'>";
                            let i = 0;
                            for (const item of this.originalItems) {
                                html = html + "<div class='row' data-idx='" + i + "'>";
                                html = html + "<div class='cell ckbox'>" + this.buildCheckbox(i.toString()) + "</div><div class='cell item'>" + item.item + "</div><div class='cell desc'>" + item.description + "</div><div class='cell qty'>" + item.quantity + "</div><div class='cell qtyReplace'><div class='form-element' style='align-items: center;'><input type='hidden' id='item-id-" + i + "' value='" + item.locationItemId + "' ><input class='pix-input qtyToReplace' type='text' id='qty-input-" + i + "' value='0' data-max='" + item.quantity + "' disabled></div></div>";
                                html = html + "</div>";
                                i += 1;
                            }
                        html = html + "</div>";
                    html = html + "</div>";
                html = html + "</div>";
            html = html + "</div>";

            //html = html + "<p><span class='modalLabel'></span>: <b><span class='modalIdentifier'></span></b></p>";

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
            let html = "<div class='form-element checkBox'><div class='pix-checkbox'><input type='checkbox' id='checkbox-" + name + "'><label for='checkbox-" + name + "'></label></div></div>";

            return html;
        }

        public showConfirm(processingMessage: string): void {
            this.ShowConfirm("", "", processingMessage);
        }

        private ShowConfirm(label: string, identifier: string, processingMessage: string): void {
            super.Show();

            //this.labelSpan = document.querySelector(".update-order-modal .modalLabel") as HTMLSpanElement;
            //this.labelSpan.innerHTML = label;

            //this.nameSpan = document.querySelector(".update-order-modal .modalIdentifier") as HTMLSpanElement;
            //this.nameSpan.innerHTML = identifier;

            let messageDiv = document.querySelector(".update-order-modal .processingMessage") as HTMLDivElement;
            messageDiv.innerHTML = processingMessage;

            this.loadingAnimation = document.querySelector(".update-order-modal .processing") as HTMLDivElement;

            this.yesButton = document.querySelector(".update-order-modal .yes") as HTMLButtonElement;
            this.noButton = document.querySelector(".update-order-modal .no") as HTMLButtonElement;

            let allCheckBoxes = document.querySelectorAll(".update-order-modal .rows input[type='checkbox']") as unknown as HTMLInputElement[];
            this.allInputs = document.querySelectorAll(".update-order-modal .rows input[type='text']") as unknown as HTMLInputElement[];
            //allCheckBoxes.shift(); //remove header checkbox

            this.checkboxAll = document.getElementById("checkbox-header") as HTMLInputElement;

            allCheckBoxes.forEach((el) => el.addEventListener("change", (evt) => this.handleCheckboxChange(evt)));

            this.allInputs.forEach((el) => el.addEventListener("keypress", (evt) => this.handleInputKeypress(evt)));


            this.checkboxAll.addEventListener("change", () => {
                for (var i = 0; i < allCheckBoxes.length; i++) {
                    allCheckBoxes[i].checked = this.checkboxAll.checked;

                    var evt = document.createEvent("HTMLEvents");
                    evt.initEvent("change", false, true);
                    allCheckBoxes[i].dispatchEvent(evt);
                }
            });

            this.yesButton.addEventListener("click", () => {
                for (let tb of this.allInputs) {
                    tb.classList.remove("invalid");
                }

                if (this.validateInputs()) {
                    this.updateItems = [];

                    for (let tb of this.allInputs) {
                        if (tb.disabled === false) {
                            let idx = tb.id.replace("qty-input-", "");
                            let itemId = document.getElementById("item-id-" + idx) as HTMLInputElement;

                            let item = {} as any;

                            item.ItemId = itemId.value;
                            item.Quantity = tb.value;

                            this.updateItems.push(item);
                        }
                    }

                    this.setButtonState(true);
                    this.showLoadingAnimation();

                    this.fireActionEvent({ confirm: true, items: this.updateItems });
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
                if (tb.disabled === false) {
                    if (tb.value.trim().length <= 0) {
                        tb.classList.add("invalid");
                        anyFailed = true;
                    }

                    if (parseInt(tb.value.trim()) > parseInt(tb.getAttribute('data-max'))) {
                        tb.classList.add("invalid");
                        anyFailed = true;
                    }

                    if (parseInt(tb.value.trim()) <= 0) {
                        tb.classList.add("invalid");
                        anyFailed = true;
                    }

                    count += 1;
                }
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

        private handleCheckboxChange(evt) {
            let ckbox = evt.srcElement as HTMLInputElement;

            let idx = ckbox.id.replace("checkbox-", "");

            let tb = document.getElementById("qty-input-" + idx) as HTMLInputElement;

            if (ckbox.checked) {
                tb.disabled = false;
            }
            else {
                tb.value = "0";
                tb.classList.remove("invalid");
                tb.disabled = true;
            }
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

        private actionEventDispatcher = new EventDispatcher<IUpdateActionEvent>();
        private fireActionEvent(event: IUpdateActionEvent) {
            this.actionEventDispatcher.fire(event);
        }

        public onActionFired(handler: Handler<IUpdateActionEvent>) {
            this.actionEventDispatcher.subscribe(handler);
        }
    }
}