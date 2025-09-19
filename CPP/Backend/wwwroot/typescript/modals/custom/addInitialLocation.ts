/// <reference path="../events.ts" />

namespace Modals {
    export type AddInitialLocationModalOptions = ModalOptions & {
        heading: string,
        okButtonMessage: string;
        locationId: string;
    }

    export interface IAddInitialLocationActionEvent {
        confirm: boolean;
        locationId: string;
        name?: string;
        attention?: string;
        address1?: string;
        address2?: string;
        city?: string;
        state?: string;
        zip?: string;
    }

    export class AddInitialLocationModal extends Modals.BaseModal {
        private yesButton: HTMLButtonElement;
        private noButton: HTMLButtonElement;
        private confirmButton: HTMLButtonElement;
        private editButton: HTMLButtonElement;

        private loadingAnimation: HTMLDivElement;
        private inputArea: HTMLDivElement;
        private confirmArea: HTMLDivElement;

        private heading: string;
        private okButtonMessage: string;
        private locationId: string;

        private nameInput: HTMLInputElement;
        private attentionInput: HTMLInputElement;
        private addres1Input: HTMLInputElement;
        private address2Input: HTMLInputElement;
        private cityInput: HTMLInputElement;
        private stateSelect: HTMLSelectElement;
        private zipInput: HTMLInputElement;

        constructor(params: Modals.AddInitialLocationModalOptions) {
            super(params);

            this.heading = params.heading;
            this.okButtonMessage = params.okButtonMessage;

            this.buildPage();
        }

        private buildPage(): void {
            let html = "<div class='initial-addr-modal'><h2>" + this.heading + "</h2>";

            html = html + "<div class='input-area'>";
                html = html + "<div style='display: flex'>";
                    html = html + "<div class='form-element' style='margin-bottom: 0.5rem;'>";
                        html = html + "<label>Name:</label><input type='text' class='name' style='width: 800px;' value='' required/>";
                    html = html + "</div>";
                html = html + "</div>";

                html = html + "<div style='display: flex'>";
                    html = html + "<div class='form-element' style='margin-bottom: 0.5rem;'>";
                        html = html + "<label>Attn:</label><input type='text' class='attention' style='width: 380px;' value='' required/>";
                    html = html + "</div>";
                html = html + "</div>";

                html = html + "<div style='display: flex'>";
                    html = html + "<div class='form-element' style='margin-bottom: 0.5rem; margin-right: 2rem;'>";
                        html = html + "<label>Address 1:</label><input type='text' class='address1' style='width: 380px;' value='' required/>";
                    html = html + "</div>";
                    html = html + "<div class='form-element'>";
                        html = html + "<label>Address 2:</label><input type='text' class='address2' style='width: 380px;' value=''/>";
                    html = html + "</div>";
                html = html + "</div>";

                html = html + "<div style='display: flex'>";
                    html = html + "<div class='form-element' style='margin-bottom: 0.5rem; margin-right: 2rem;'>";
                        html = html + "<label>City:</label><input type='text' class='city' style='width: 380px;' value='' required/>";
                    html = html + "</div>";
                    html = html + "<div class='form-element' style='margin-right: 2rem;'>";
                        html = html + "<div class='form-element' style='width: 60px;'><label>State:</label><select class='pix-select state'><option value=''></option><option value='AL'>AL</option><option value='AK'>AK</option><option value='AZ'>AZ</option><option value='AR'>AR</option><option value='CA'>CA</option><option value='CO'>CO</option><option value='CT'>CT</option><option value='DE'>DE</option><option value='DC'>DC</option><option value='FL'>FL</option><option value='GA'>GA</option><option value='HI'>HI</option><option value='ID'>ID</option><option value='IL'>IL</option><option value='IN'>IN</option><option value='IA'>IA</option><option value='KS'>KS</option><option value='KY'>KY</option><option value='LA'>LA</option><option value='ME'>ME</option><option value='MD'>MD</option><option value='MA'>MA</option><option value='MI'>MI</option><option value='MN'>MN</option><option value='MS'>MS</option><option value='MO'>MO</option><option value='MT'>MT</option><option value='NE'>NE</option><option value='NV'>NV</option><option value='NH'>NH</option><option value='NJ'>NJ</option><option value='NM'>NM</option><option value='NY'>NY</option><option value='NC'>NC</option><option value='ND'>ND</option><option value='OH'>OH</option><option value='OK'>OK</option><option value='OR'>OR</option><option value='PA'>PA</option><option value='PR'>PR</option><option value='RI'>RI</option><option value='SC'>SC</option><option value='SD'>SD</option><option value='TN'>TN</option><option value='TX'>TX</option><option value='UT'>UT</option><option value='VI'>VI</option><option value='VT'>VT</option><option value='VA'>VA</option><option value='WA'>WA</option><option value='WV'>WV</option><option value='WI'>WI</option><option value='WY'>WY</option></select></div>"; 
                    html = html + "</div>";
                    html = html + "<div class='form-element'>";
                        html = html + "<label>Zip:</label><input type='text' class='zip' style='width: 100px;' value='' required/>";
                    html = html + "</div>";
                html = html + "</div>";

            html = html + "</div>";

            html = html + "<div class='confirm-area' style='display: none;'></div>";

            html = html + "<div class='processing' style='display: none;'>";
                html = html + "<div class='loader'>";
                    html = html + "<svg class='spinner' viewBox='0 0 66 66' xmlns='http://www.w3.org/2000/svg'>";
                        html = html + "<circle class='path' fill='none' stroke-width='6' stroke-linecap='round' cx='33' cy='33' r='30'></circle>";
                    html = html + "</svg>";
                html = html + "</div>";
                html = html + "<div class='status-message'><p class='processingMessage'></p></div>";
            html = html + "</div>";

            html = html + "<button class='yes'>" + this.okButtonMessage + "</button><button class='no'>No, go back</button>";

            html = html + "<button class='confirm' style='display: none;'>Confirm Address</button><button class='edit' style='display: none;'>Edit Address</button>";

            html = html + "</div>";

            super.SetContent(html);
        }

        public ShowConfirm(processingMessage: string): void {
            super.Show();

            this.loadingAnimation = document.querySelector(".initial-addr-modal .processing") as HTMLDivElement;
            this.inputArea = document.querySelector(".initial-addr-modal .input-area") as HTMLDivElement;
            this.confirmArea = document.querySelector(".initial-addr-modal .confirm-area") as HTMLDivElement;

            this.yesButton = document.querySelector(".initial-addr-modal .yes") as HTMLButtonElement;
            this.noButton = document.querySelector(".initial-addr-modal .no") as HTMLButtonElement;

            this.confirmButton = document.querySelector(".initial-addr-modal .confirm") as HTMLButtonElement;
            this.editButton = document.querySelector(".initial-addr-modal .edit") as HTMLButtonElement;

            this.nameInput = document.querySelector(".initial-addr-modal .input-area .name") as HTMLInputElement;
            this.attentionInput = document.querySelector(".initial-addr-modal .input-area .attention") as HTMLInputElement;
            this.addres1Input = document.querySelector(".initial-addr-modal .input-area .address1") as HTMLInputElement;
            this.address2Input = document.querySelector(".initial-addr-modal .input-area .address2") as HTMLInputElement;
            this.cityInput = document.querySelector(".initial-addr-modal .input-area .city") as HTMLInputElement;
            this.stateSelect = document.querySelector(".initial-addr-modal .input-area .state") as HTMLSelectElement;
            this.zipInput = document.querySelector(".initial-addr-modal .input-area .zip") as HTMLInputElement;

            this.yesButton.addEventListener("click", () => {
                this.confirmArea.innerHTML = this.setAddressHtml();
                this.confirmArea.style.display = "block";
                this.confirmButton.style.display = "inline";
                this.editButton.style.display = "inline";

                this.inputArea.style.display = "none";
                this.yesButton.style.display = "none";
                this.noButton.style.display = "none";
            });
            this.editButton.addEventListener("click", () => {
                this.confirmArea.style.display = "none";
                this.confirmButton.style.display = "none";
                this.editButton.style.display = "none";

                this.inputArea.style.display = "block";
                this.yesButton.style.display = "inline";
                this.noButton.style.display = "inline";
            });
            this.confirmButton.addEventListener("click", () => {
                this.nameInput.classList.remove("invalid");
                this.addres1Input.classList.remove("invalid");
                this.cityInput.classList.remove("invalid");
                this.stateSelect.classList.remove("invalid");
                this.zipInput.classList.remove("invalid");

                if (this.validateInputs()) {
                    this.setButtonState(true);

                    this.showLoadingAnimation();
                    this.fireActionEvent({
                        confirm: true,
                        locationId: this.locationId,
                        name: this.nameInput.value,
                        attention: this.attentionInput.value,
                        address1: this.addres1Input.value,
                        address2: this.address2Input.value,
                        city: this.cityInput.value,
                        state: this.stateSelect.selectedOptions[0].value,
                        zip: this.zipInput.value
                    });
                }
            });
            this.noButton.addEventListener("click", () => {
                this.fireActionEvent({ confirm: false, locationId: this.locationId });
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
            return !anyFailed;
        }

        private setButtonState(disabled: boolean = false) {
            this.yesButton.disabled = disabled;
            this.noButton.disabled = disabled;
        }

        private setAddressHtml() {
            let html = "<h3>Please Confirm the Following Address:</h3>";
            html = html + "<p>" + this.nameInput.value + "</p>";
            html = this.attentionInput.value ? html + "<p>" + this.attentionInput.value + "</p>" : html;
            html = html + "<p>" + this.addres1Input.value + "</p>";
            html = this.address2Input.value ? html + "<p>" + this.address2Input.value + "</p>" : html;
            html = html + "<p>" + this.cityInput.value + ", " + this.stateSelect.selectedOptions[0].value + " " + this.zipInput.value + "</p>";

            return html
        }

        private showLoadingAnimation() {
            this.loadingAnimation.style.display = "block";
        }

        private hideLoadingAnimation() {
            this.loadingAnimation.style.display = "none";
        }

        private actionEventDispatcher = new EventDispatcher<IAddInitialLocationActionEvent>();
        private fireActionEvent(event: IAddInitialLocationActionEvent) {
            this.actionEventDispatcher.fire(event);
        }

        public onActionFired(handler: Handler<IAddInitialLocationActionEvent>) {
            this.actionEventDispatcher.subscribe(handler);
        }
    }
}