/// <reference path="../pix-components/events.ts" />

namespace CustomComponents {
    namespace CustomComponents.MultiOrderGrid {
        export interface DataItem {
            locationId: number,
            name: string,
            attention: string,
            address1: string,
            address2: string,
            city: string,
            state: string,
            zip: string,
            shippingCarrier: string,
            shippingCost: number,
            addressBillingGroup: string,
            items: any[],
            isDirty?: boolean,
            isDeleted?: boolean,
            isSelected?: boolean;
        }

        export interface SelectItem {
            value: string,
            text: string
        }

        export interface IItemSelectedEvent {
            locationId: number,
            selected: boolean
        }

        export interface IItemChangeedEvent {
            locationId: number
        }

        export interface IItemDeletedEvent {
            locationId: number
        }
    }

    export class MultiOrderGrid {
        private _parentElement: HTMLDivElement;
        private _data: CustomComponents.MultiOrderGrid.DataItem;
        private _stateSelectItems: CustomComponents.MultiOrderGrid.SelectItem[];

        private container: HTMLDivElement;

        private anyItemsChanged: boolean;

        private _mode: string;
        private _shippingMethodsList: any;

        private checkBoxInput: HTMLInputElement;
        private _itemGridControl: any;


        set data(data: CustomComponents.MultiOrderGrid.DataItem) {
            this._data = data;
            this._data.isDirty = false;
            this._data.isSelected = false;

            this.container.dataset.id = this._data.locationId.toString();

            this.draw();
        }

        set stateSelectItems(stateSelectItems: CustomComponents.MultiOrderGrid.SelectItem[]) {
            this._stateSelectItems = stateSelectItems;

            for (let val of this._stateSelectItems) {
                val.text = val.value;
            }
        }

        set itemGridControl(itemGrid: any) {
            this._itemGridControl = itemGrid;
        }

        get itemGridControl(): any {
            return this._itemGridControl;
        }

        get locationId(): number {
            return this._data.locationId;
        }

        get isSelected(): boolean {
            return this._data.isSelected;
        }

        set isSelected(val: boolean) {
            this._data.isSelected = val;
            this.checkBoxInput.checked = val; 
        }

        set isDirty(val: boolean) {
            this._data.isDirty = val;
        }

        get isDirty(): boolean {
            return this._data.isDirty;
        }

        set isDeleted(val: boolean) {
            this._data.isDeleted = val;
        }

        get isDeleted(): boolean {
            return this._data.isDeleted;
        }

        get isValid(): boolean {
            return this.validate();
        }

        public getEditJSON(): any[] {
            let json = [];

            let inputEditors = this.container.querySelectorAll("input[type=text]") as unknown as HTMLInputElement[];

            let locid = this.locationId;

            for (let i of inputEditors) {
                if (i.value !== i.getAttribute("data-old-value")){
                    let patch = {} as any;
                    patch.op = "replace";
                    patch.path = "/" + i.id.replace("-" + locid, "");
                    patch.value = i.value;

                    json.push(patch);
                }
            }

            let selectEditors = this.container.querySelectorAll("select") as unknown as HTMLSelectElement[];

            for (let i of selectEditors) {
                if (i.value !== i.getAttribute("data-old-value")) {
                    let patch = {} as any;
                    patch.op = "replace";
                    patch.path = "/" + i.id.replace("-" + locid, "");
                    patch.value = i.value;

                    json.push(patch);
                }
            }


            return json;
        }


        public resetItemsChanged(): void {
            this.anyItemsChanged = false;

            this.data.isDirty = false;
        }


        constructor(parent: any, mode: string, shippingMethods: any) {
            this._parentElement = this.validateElement(parent);
            this._mode = mode;
            this._shippingMethodsList = shippingMethods;
            this.init();
        }

        private init(): void {
            this.container = document.createElement('div');
            this.container.className = 'location-record';

            this._parentElement.appendChild(this.container);
        }


        private itemSelectedEventDispatcher = new PixComponents.EventDispatcher<CustomComponents.MultiOrderGrid.IItemSelectedEvent>();
        private fireItemSelectedEvent(event: CustomComponents.MultiOrderGrid.IItemSelectedEvent) {
            this.itemSelectedEventDispatcher.fire(event);
        }

        public onItemSelected(handler: PixComponents.Handler<CustomComponents.MultiOrderGrid.IItemSelectedEvent>) {
            this.itemSelectedEventDispatcher.subscribe(handler);
        }


        private itemDeletedEventDispatcher = new PixComponents.EventDispatcher<CustomComponents.MultiOrderGrid.IItemDeletedEvent>();
        private fireItemDeletedEvent(event: CustomComponents.MultiOrderGrid.IItemDeletedEvent) {
            this.itemDeletedEventDispatcher.fire(event);
        }

        public onItemDeleted(handler: PixComponents.Handler<CustomComponents.MultiOrderGrid.IItemDeletedEvent>) {
            this.itemDeletedEventDispatcher.subscribe(handler);
        }



        private itemChangedEventDispatcher = new PixComponents.EventDispatcher<CustomComponents.MultiOrderGrid.IItemChangeedEvent>();
        private fireItemChangedEvent(event: CustomComponents.MultiOrderGrid.IItemChangeedEvent) {
            this._data.isDirty = true;
            app.common.RaiseDirtyEvent();

            this.itemChangedEventDispatcher.fire(event);
        }

        public onItemChanged(handler: PixComponents.Handler<CustomComponents.MultiOrderGrid.IItemChangeedEvent>) {
            this.itemChangedEventDispatcher.subscribe(handler);
        }

        private draw(): void {
            while (this.container.firstChild) {
                this.container.removeChild(this.container.firstChild);
            }

            let locid = this.locationId;

            let master = document.createElement("div");
            master.className = "master-row";
            this.container.appendChild(master);

            let nameDiv = document.createElement("div");
            nameDiv.classList.add("form-element", "name");
            let nameInput = document.createElement("input");
            nameInput.classList.add("pix-input");
            nameInput.type = "text";
            nameInput.id = "name-" + locid;
            nameInput.value = this._data.name;
            nameInput.setAttribute("data-old-value", nameInput.value);
            nameDiv.appendChild(nameInput);
            master.appendChild(nameDiv);

            nameInput.addEventListener("change", (evt) => {
                let ip = evt.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });

            let attentionDiv = document.createElement("div");
            attentionDiv.classList.add("form-element", "attention");
            let attentionInput = document.createElement("input");
            attentionInput.classList.add("pix-input");
            attentionInput.type = "text";
            attentionInput.id = "attention-" + locid;
            attentionInput.value = this._data.attention || null;
            attentionInput.setAttribute("data-old-value", attentionInput.value);
            attentionDiv.appendChild(attentionInput);
            master.appendChild(attentionDiv);

            attentionInput.addEventListener("change", (evt) => {
                let ip = evt.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });


            let address1Div = document.createElement("div");
            address1Div.classList.add("form-element", "address1");
            let address1Input = document.createElement("input");
            address1Input.classList.add("pix-input");
            address1Input.type = "text";
            address1Input.id = "address1-" + locid;
            address1Input.value = this._data.address1;
            address1Input.setAttribute("data-old-value", address1Input.value);
            address1Div.appendChild(address1Input);
            master.appendChild(address1Div);

            address1Input.addEventListener("change", (evt) => {
                let ip = evt.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });


            let address2Div = document.createElement("div");
            address2Div.classList.add("form-element", "address2");
            let address2Input = document.createElement("input");
            address2Input.classList.add("pix-input");
            address2Input.type = "text";
            address2Input.id = "address2-" + locid;
            address2Input.value = this._data.address2 || null;
            address2Input.setAttribute("data-old-value", address2Input.value);
            address2Div.appendChild(address2Input);
            master.appendChild(address2Div);

            address2Input.addEventListener("change", (evt) => {
                let ip = evt.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });


            let cityDiv = document.createElement("div");
            cityDiv.classList.add("form-element", "city");
            let cityInput = document.createElement("input");
            cityInput.classList.add("pix-input");
            cityInput.type = "text";
            cityInput.id = "city-" + locid;
            cityInput.value = this._data.city;
            cityInput.setAttribute("data-old-value", cityInput.value);
            cityDiv.appendChild(cityInput);
            master.appendChild(cityDiv);

            cityInput.addEventListener("change", (evt) => {
                let ip = evt.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });



            let stateDiv = document.createElement("div");
            stateDiv.classList.add("form-element", "state");

            let stateSelect = document.createElement('select') as HTMLSelectElement;
            stateSelect.classList.add("pix-select");
            stateSelect.id = "state-" + locid;

            let opt = document.createElement('option') as HTMLOptionElement;
            opt.value = "";
            opt.text = "";
            stateSelect.appendChild(opt);

            for (const item of this._stateSelectItems) {
                let opt = document.createElement('option') as HTMLOptionElement;
                opt.value = item.value;
                opt.text = item.text;

                if (this._data.state === item.value) {
                    opt.selected = true;
                }
                stateSelect.appendChild(opt);
            }
            stateSelect.setAttribute("data-old-value", stateSelect.selectedOptions[0].value);
            stateDiv.appendChild(stateSelect);
            master.appendChild(stateDiv);

            stateSelect.addEventListener("change", (evt) => {
                let ip = evt.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });


            let zipDiv = document.createElement("div");
            zipDiv.classList.add("form-element", "zip");
            let zipInput = document.createElement("input");
            zipInput.classList.add("pix-input");
            zipInput.type = "text";
            zipInput.id = "zip-" + locid;
            zipInput.value = this._data.zip;
            zipInput.setAttribute("data-old-value", zipInput.value);
            zipDiv.appendChild(zipInput);
            master.appendChild(zipDiv);

            zipInput.addEventListener("change", (evt) => {
                let ip = evt.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });


            let shippingCarrierDiv = document.createElement("div");
            shippingCarrierDiv.classList.add("form-element", "shippingCarrier");
            let shippingCarrierSelect = document.createElement("select");
            shippingCarrierSelect.classList.add("pix-select");
            shippingCarrierSelect.id = "shippingCarrier-" + locid;
            shippingCarrierDiv.appendChild(shippingCarrierSelect);
            master.appendChild(shippingCarrierDiv);

            shippingCarrierSelect.addEventListener("change", (evt) => {
                let ip = evt.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });

            let shippingCarrierSlimSelect = new SlimSelect({
                select: shippingCarrierSelect,
                placeholder: "Please select a method",
                deselectLabel: '<span class="red">✖</span>',
                showSearch: true,
                closeOnSelect: true,
                allowDeselect: true,
                data: this._shippingMethodsList
            });

            shippingCarrierSelect.value = this._data.shippingCarrier;
            shippingCarrierSelect.setAttribute("data-old-value", this._data.shippingCarrier && shippingCarrierSelect.selectedOptions[0] ? shippingCarrierSelect.selectedOptions[0].value : "");


            let shippingCostDiv = document.createElement("div");
            shippingCostDiv.classList.add("form-element", "shippingCost");
            let shippingCostInput = document.createElement("input");
            shippingCostInput.classList.add("pix-input");
            shippingCostInput.type = "text";
            shippingCostInput.id = "shippingCost-" + locid;
            shippingCostInput.value = this._data.shippingCost.toFixed(2).toString();
            shippingCostInput.setAttribute("data-old-value", shippingCostInput.value);
            shippingCostDiv.appendChild(shippingCostInput);
            master.appendChild(shippingCostDiv);

            shippingCostInput.addEventListener("change", (evt) => {
                let ip = evt.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });

            let addressBillingGroupDiv = document.createElement("div");
            addressBillingGroupDiv.classList.add("form-element", "addressBillingGroup");
            let addressBillingGroupInput = document.createElement("input");
            addressBillingGroupInput.classList.add("pix-input");
            addressBillingGroupInput.type = "text";
            addressBillingGroupInput.id = "addressBillingGroup-" + locid;
            addressBillingGroupInput.value = this._data.addressBillingGroup || null;
            addressBillingGroupInput.setAttribute("data-old-value", addressBillingGroupInput.value);
            addressBillingGroupDiv.appendChild(addressBillingGroupInput);
            master.appendChild(addressBillingGroupDiv);

            addressBillingGroupInput.addEventListener("change", (evt) => {
                let ip = evt.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });

            let deleteDiv = document.createElement("div");
            deleteDiv.classList.add("form-element", "delete");

            let deleteButton = document.createElement('button');
            deleteButton.id = "delete-" + locid;
            deleteButton.classList.add("action-button");
            deleteButton.innerHTML = '<div title="Delete"><span><svg class="action-icon red"><use xlink:href="/images/icons.svg#trash"></use></svg></span></div>';
            deleteDiv.appendChild(deleteButton);
            master.appendChild(deleteDiv);

            deleteButton.addEventListener("click", (evt) => {
                let ip = evt.target as HTMLInputElement;
                this.fireItemDeletedEvent({ locationId: this.locationId });
            });


            let detail4 = document.createElement("div");
            detail4.className = "detail-row";
            detail4.style.padding = "5px";
            this.container.appendChild(detail4);

            let itemsDiv = document.createElement("div");
            itemsDiv.classList.add("items-grid-container");
            itemsDiv.id = "items-grid-container-" + locid;
            detail4.appendChild(itemsDiv);


            let detail5 = document.createElement("div");
            detail5.className = "footer-row";
            this.container.appendChild(detail5);
        }






        private validate(): boolean {
            let locId = this.locationId;

            let nameInput = document.getElementById("name-" + locId) as HTMLInputElement;
            let attentionInput = document.getElementById("attention-" + locId) as HTMLInputElement;
            let address1Input = document.getElementById("address1-" + locId) as HTMLInputElement;
            let address2Input = document.getElementById("address2-" + locId) as HTMLInputElement;
            let cityInput = document.getElementById("city-" + locId) as HTMLInputElement;
            let stateSelect = document.getElementById("state-" + locId) as HTMLSelectElement;
            let zipInput = document.getElementById("zip-" + locId) as HTMLInputElement;
            let shippingCostInput = document.getElementById("shippingCost-" + locId) as HTMLInputElement;
            let addressBillingGroupInput = document.getElementById("addressBillingGroup-" + locId) as HTMLInputElement;

            this.container.classList.remove("invalid");
            nameInput.classList.remove("invalid");
            attentionInput.classList.remove("invalid");
            address1Input.classList.remove("invalid");
            address2Input.classList.remove("invalid");
            cityInput.classList.remove("invalid");
            stateSelect.classList.remove("invalid");
            zipInput.classList.remove("invalid");
            shippingCostInput.classList.remove("invalid");
            addressBillingGroupInput.classList.remove("invalid");


            let anyFailed = false;

            app.common.messages.Hide("errors");
            app.common.messages.Clear("errors");



            if (nameInput.value.trim().length <= 0) {
                app.common.messages.Add("errors", "Name", "The name field cannot be blank");
                nameInput.classList.add("invalid");
                anyFailed = true;
            }

            if (address1Input.value.trim().length <= 0) {
                app.common.messages.Add("errors", "Address 1", "The address 1 field cannot be blank");
                address1Input.classList.add("invalid");
                anyFailed = true;
            }

            if (cityInput.value.trim().length <= 0) {
                app.common.messages.Add("errors", "City", "The city field cannot be blank");
                cityInput.classList.add("invalid");
                anyFailed = true;
            }

            if (stateSelect.selectedIndex < 1) {
                app.common.messages.Add("errors", "State", "The state field cannot be blank");
                stateSelect.classList.add("invalid");
                anyFailed = true;
            }

            if (zipInput.value.trim().length <= 0) {
                app.common.messages.Add("errors", "Zip Code", "The zip code field cannot be blank");
                zipInput.classList.add("invalid");
                anyFailed = true;
            }

            if (shippingCostInput.value.trim().length < 1) {
                app.common.messages.Add("errors", "Shipping Cost", "The shipping cost field cannot be blank");
                shippingCostInput.classList.add("invalid");
                anyFailed = true;
            }
            else if (isNaN(parseFloat(shippingCostInput.value.trim()))) {
                app.common.messages.Add("errors", "Shipping Cost", "The shipping cost field must be a number");
                shippingCostInput.classList.add("invalid");
                anyFailed = true;
            }

            if (anyFailed) {
                this.container.classList.add("invalid");
                app.common.messages.Show("errors");
                return false;
            }
            else {
                return true;
            }
        }


        private validateElement(elm) {
            const element = (typeof elm === 'string' ? document.querySelector(elm) : elm);
            if (!element) {
                throw new Error('Could not find element');
            }
            if (element.tagName !== 'DIV') {
                throw new Error('Element isnt of type div');
            }
            return element;
        }
    }
}