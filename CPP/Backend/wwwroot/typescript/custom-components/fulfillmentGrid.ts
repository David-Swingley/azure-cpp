/// <reference path="../pix-components/events.ts" />

namespace CustomComponents {
    namespace CustomComponents.FulfillmentGrid {
        export interface DataItem {
            replacementOrderId?: number,
            updateOrderId?: number,
            reshipmentId?: number,
            fulfillmentOrderId?: number,
            locationId: number,
            customerId: number,
            hasInitialAddress: boolean,
            name: string,
            attention: string,
            address1: string,
            address2: string,
            city: string,
            state: string,
            zip: string,
            shippingCarrier: string,
            phone: string,
            status: number,
            startDate?: Date,
            endDate?: Date,
            dateToShip?: Date,
            invoiceNumber: string,
            addressGroupId?: number,
            purchaseOrder?: string,
            specialInstructions: string,
            customerMemo: string,
            customerNotes: string,
            customCode?: string,
            doNotBill?: boolean,
            requestDate?: Date,
            shippingCost?: number,
            items: any[],
            emails: any[],
            addressGroups: any[],
            isDirty?: boolean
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
            locationId: number,
            refreshSearch?: boolean
        }
    }

    export class FulfillmentGrid {
        private _parentElement: HTMLDivElement;
        private _data: CustomComponents.FulfillmentGrid.DataItem;
        private _stateSelectItems: CustomComponents.FulfillmentGrid.SelectItem[];

        private container: HTMLDivElement;

        private anyItemsChanged: boolean;

        private _mode: string;
        private _shippingMethodsList: any;

        private checkBoxInput: HTMLInputElement;
        private _itemGridControl: any;


        set data(data: CustomComponents.FulfillmentGrid.DataItem) {
            this._data = data;
            this._data.isDirty = false;
            this._data.isSelected = false;

            this.container.dataset.id = this._data.locationId.toString();

            if (this._mode === 'replacements') {
                this.container.dataset.id = this._data.replacementOrderId.toString();
            }
            else if (this._mode === 'update-orders') {
                this.container.dataset.id = this._data.updateOrderId.toString();
            }
            else if (this._mode === 'reshipments') {
                this.container.dataset.id = this._data.reshipmentId.toString();
            }
            else if (this._mode === 'eCompliance-orders' || this._mode === 'renewals' || this._mode === 'billOnly-orders') {
                this.container.dataset.id = this._data.fulfillmentOrderId.toString();
            }
            this.draw();
        }

        set stateSelectItems(stateSelectItems: CustomComponents.FulfillmentGrid.SelectItem[]) {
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

        get replacementId(): number {
            return this._data.replacementOrderId;
        }

        get updateId(): number {
            return this._data.updateOrderId;
        }

        get reshipmentId(): number {
            return this._data.reshipmentId;
        }

        get fulfillmentId(): number {
            return this._data.fulfillmentOrderId;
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

        get isValid(): boolean {
            return this.validate();
        }

        public getId(actionType: string): number {
            if (actionType === 'replacements') {
                return this._data.replacementOrderId;
            }
            else if (actionType === "update-orders") {
                return this._data.updateOrderId;
            }
            else if (actionType === 'reshipments') {
                return this._data.reshipmentId;
            }
            else if (actionType === 'eCompliance-orders' || actionType === 'renewals' || actionType === 'billOnly-orders') {
                return this._data.fulfillmentOrderId;
            }
            else {
                return this._data.locationId;
            }
        }

        public getEditJSON(): any[] {
            let json = [];

            let locid = this.locationId;
            if (this._mode === 'replacements') {
                locid = this.replacementId;
            }
            else if (this._mode === 'update-orders') {
                locid = this.updateId;
            }
            else if (this._mode === 'reshipments') {
                locid = this.reshipmentId;
            }
            else if (this._mode === 'eCompliance-orders' || this._mode === 'renewals' || this._mode === 'billOnly-orders') {
                locid = this.fulfillmentId;
            }

            let inputEditors = this.container.querySelectorAll("input[type=text]") as unknown as HTMLInputElement[];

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


        private itemSelectedEventDispatcher = new PixComponents.EventDispatcher<CustomComponents.FulfillmentGrid.IItemSelectedEvent>();
        private fireItemSelectedEvent(event: CustomComponents.FulfillmentGrid.IItemSelectedEvent) {
            this.itemSelectedEventDispatcher.fire(event);
        }

        public onItemSelected(handler: PixComponents.Handler<CustomComponents.FulfillmentGrid.IItemSelectedEvent>) {
            this.itemSelectedEventDispatcher.subscribe(handler);
        }


        private itemChangedEventDispatcher = new PixComponents.EventDispatcher<CustomComponents.FulfillmentGrid.IItemChangeedEvent>();
        private fireItemChangedEvent(event: CustomComponents.FulfillmentGrid.IItemChangeedEvent) {
            this._data.isDirty = true;
            app.common.RaiseDirtyEvent();

            this.itemChangedEventDispatcher.fire(event);
        }

        public onItemChanged(handler: PixComponents.Handler<CustomComponents.FulfillmentGrid.IItemChangeedEvent>) {
            this.itemChangedEventDispatcher.subscribe(handler);
        }

        private draw(): void {
            while (this.container.firstChild) {
                this.container.removeChild(this.container.firstChild);
            }

            if (this._data.hasInitialAddress) {
                this.container.classList.add("has-initial-address")
            }

            let locid = this.locationId;
            if (this._mode === 'replacements') {
                locid = this.replacementId;
            }
            else if (this._mode === 'update-orders') {
                locid = this.updateId;
            }
            else if (this._mode === 'reshipments') {
                locid = this.reshipmentId;
            }
            else if (this._mode === 'eCompliance-orders' || this._mode === 'renewals' || this._mode === 'billOnly-orders') {
                locid = this.fulfillmentId;
            }

            let master = document.createElement("div");
            master.className = "master-row";
            this.container.appendChild(master);

            let checkboxDiv = document.createElement("div");
            checkboxDiv.classList.add("form-element", "checkBox");
            master.appendChild(checkboxDiv);

            let cbContainer = document.createElement("div");
            cbContainer.classList.add("pix-checkbox");
            checkboxDiv.appendChild(cbContainer);

            this.checkBoxInput = document.createElement("input");
            this.checkBoxInput.type = "checkbox";
            this.checkBoxInput.id = "checkbox-" + locid;
            this.checkBoxInput.checked = this._data.isSelected;
            cbContainer.appendChild(this.checkBoxInput);

            this.checkBoxInput.addEventListener("change", (evt) => {
                let cb = evt.target as HTMLInputElement;
                this._data.isSelected = cb.checked;

                this.fireItemSelectedEvent({ locationId: this.locationId, selected: cb.checked });
            });

            let cbLabel = document.createElement("label");
            cbLabel.htmlFor = "checkbox-" + locid;
            cbLabel.innerHTML = "";
            cbContainer.appendChild(cbLabel);



            let startDateDiv = document.createElement("div");
            startDateDiv.classList.add("form-element", "startDate");
            let startDateInput = document.createElement("input");
            startDateInput.classList.add("pix-input");
            startDateInput.type = "text";
            startDateInput.id = "startDate-" + locid;
            startDateInput.value = (new Date(this._data.startDate)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' })
            startDateInput.setAttribute("data-old-value", startDateInput.value);
            startDateDiv.appendChild(startDateInput);
            master.appendChild(startDateDiv);

            startDateInput.addEventListener("change", (evt) => {
                let ip = evt.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });



            let endDateDiv = document.createElement("div");
            endDateDiv.classList.add("form-element", "endDate");
            let endDateInput = document.createElement("input");
            endDateInput.classList.add("pix-input");
            endDateInput.type = "text";
            endDateInput.id = "endDate-" + locid;
            endDateInput.value = (new Date(this._data.endDate)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' })
            endDateInput.setAttribute("data-old-value", endDateInput.value);
            endDateDiv.appendChild(endDateInput);
            master.appendChild(endDateDiv);

            endDateInput.addEventListener("change", (evt) => {
                let ip = evt.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });


            let shipDateDiv = document.createElement("div");
            shipDateDiv.classList.add("form-element", "dateToShip");
            let shipDateInput = document.createElement("input");
            shipDateInput.classList.add("pix-input");
            shipDateInput.type = "text";
            shipDateInput.id = "dateToShip-" + locid;
            if (this._data.dateToShip) {
                shipDateInput.value = (new Date(this._data.dateToShip)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' });
            }
            else {
                shipDateInput.value = "";
            }
            shipDateInput.setAttribute("data-old-value", shipDateInput.value);
            shipDateDiv.appendChild(shipDateInput);
            master.appendChild(shipDateDiv);

            shipDateInput.addEventListener("change", (evt) => {
                let ip = evt.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });



            let invoiceDiv = document.createElement("div");
            invoiceDiv.classList.add("form-element", "invoice");
            let invoiceInput = document.createElement("input");
            invoiceInput.classList.add("pix-input");
            invoiceInput.type = "text";
            invoiceInput.id = "invoiceNumber-" + locid;
            invoiceInput.value = this._data.invoiceNumber ? this._data.invoiceNumber : "";
            invoiceInput.setAttribute("data-old-value", invoiceInput.value);
            invoiceDiv.appendChild(invoiceInput);
            master.appendChild(invoiceDiv);

            invoiceInput.addEventListener("change", (evt) => {
                let ip = evt.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });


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
            attentionInput.value = this._data.attention ? this._data.attention : "";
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
            address2Input.value = this._data.address2 ? this._data.address2 : "";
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
                showSearch: true,
                closeOnSelect: true,
                data: this._shippingMethodsList
            });

            shippingCarrierSelect.value = this._data.shippingCarrier;
            shippingCarrierSelect.setAttribute("data-old-value", this._data.shippingCarrier && shippingCarrierSelect.selectedOptions[0] ? shippingCarrierSelect.selectedOptions[0].value : "");

            let detailIds = document.createElement("div");
            detailIds.className = "detail-row";
            this.container.appendChild(detailIds);

            let locIdLabel = document.createElement("div");
            locIdLabel.className = "label";
            locIdLabel.innerHTML = "Location Id:";
            detailIds.appendChild(locIdLabel);

            let locIdDiv = document.createElement("div");
            locIdDiv.classList.add("form-element", "detail", "location-id");
            locIdDiv.innerHTML = this._data.locationId.toString();
            detailIds.appendChild(locIdDiv);

            let customerIdLabel = document.createElement("div");
            customerIdLabel.className = "label";
            customerIdLabel.innerHTML = "Customer Id:";
            detailIds.appendChild(customerIdLabel);

            let cppnameDiv = document.createElement("div");
            cppnameDiv.classList.add("form-element", "detail", "customer-id");
            cppnameDiv.innerHTML = this._data.customerId.toString();
            detailIds.appendChild(cppnameDiv);

            let detail0 = document.createElement("div");
            detail0.className = "detail-row";
            this.container.appendChild(detail0);

            let purchaseOrderLabel = document.createElement("div");
            purchaseOrderLabel.className = "label";
            purchaseOrderLabel.innerHTML = "Purchase Order:";
            detail0.appendChild(purchaseOrderLabel);
            let purchaseOrderDiv = document.createElement("div");
            purchaseOrderDiv.classList.add("form-element", "detail", "purchase-order");
            let purchaseOrderInput = document.createElement("input");
            purchaseOrderInput.classList.add("pix-input");
            purchaseOrderInput.type = "text";
            purchaseOrderInput.id = "purchaseOrder-" + locid;
            purchaseOrderInput.value = this._data.purchaseOrder || "";
            purchaseOrderInput.style.width = "100%";
            purchaseOrderInput.setAttribute("data-old-value", purchaseOrderInput.value);
            purchaseOrderInput.addEventListener("change", (e) => {
                let el = e.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });
            purchaseOrderDiv.appendChild(purchaseOrderInput);
            detail0.appendChild(purchaseOrderDiv);

            let addressBillingGroupLabel = document.createElement("div");
            addressBillingGroupLabel.className = "label";
            addressBillingGroupLabel.innerHTML = "Address Billing Group:";
            detail0.appendChild(addressBillingGroupLabel);
            let addressBilillingGroupDiv = document.createElement("div");
            addressBilillingGroupDiv.classList.add("form-element", "detail", "address-billing-group");
            let addressBillingGroupSelect = document.createElement("select");
            addressBillingGroupSelect.classList.add("pix-select");
            addressBillingGroupSelect.id = "addressGroupId-" + locid;
            addressBilillingGroupDiv.appendChild(addressBillingGroupSelect);
            addressBillingGroupSelect.addEventListener("change", (evt) => {
                let ip = evt.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });
            let addressBillingGroupSlimSelect = new SlimSelect({
                select: addressBillingGroupSelect,
                placeholder: "Please select a group",
                deselectLabel: '<span class="red">✖</span>',
                showSearch: true,
                closeOnSelect: true,
                allowDeselect: true,
                data: [{ text: "Please select a group", value: "", placeholder: true }, ...this._data.addressGroups?.map(ag => ({ text: ag.name, value: ag.addressGroupId }))]  
            });
            addressBillingGroupSelect.value = this._data.addressGroupId?.toString() || "";
            addressBillingGroupSelect.setAttribute("data-old-value", this._data.addressGroupId && addressBillingGroupSelect.selectedOptions[0] ? addressBillingGroupSelect.selectedOptions[0].value : null);
            detail0.appendChild(addressBilillingGroupDiv);

            let customCodeLabel = document.createElement("div");
            customCodeLabel.className = "label";
            customCodeLabel.innerHTML = "Custom Code:"
            detail0.appendChild(customCodeLabel);
            let customCodeDiv = document.createElement("div");
            customCodeDiv.classList.add("form-element", "detail", "custom-code")
            let customCodeInput = document.createElement("input");
            customCodeInput.classList.add("pix-input");
            customCodeInput.type = "text";
            customCodeInput.id = "customCode-" + locid;
            customCodeInput.value = this._data.customCode || "";
            customCodeInput.style.width = "100%";
            customCodeInput.setAttribute("data-old-value", customCodeInput.value);
            customCodeInput.addEventListener("change", (e) => {
                let el = e.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });
            customCodeDiv.appendChild(customCodeInput);
            detail0.appendChild(customCodeDiv);

            let detail1 = document.createElement("div");
            detail1.className = "detail-row";
            this.container.appendChild(detail1);

            let siLabel = document.createElement("div");
            siLabel.className = "label";
            siLabel.innerHTML = "Special Instructions:"
            detail1.appendChild(siLabel);

            let siDiv = document.createElement("div");
            siDiv.classList.add("form-element", "detail", "special-instructions");
            let siInput = document.createElement("input");
            siInput.classList.add("pix-input");
            siInput.type = "text";
            siInput.id = "specialInstructions-" + locid;
            if (typeof this._data.specialInstructions === 'undefined' || this._data.specialInstructions === 'undefined') {
                siInput.value = "";
            }
            else {
                siInput.value = this._data.specialInstructions;
            }
            siInput.style.width = "100%";
            siInput.setAttribute("data-old-value", siInput.value);
            detail1.appendChild(siDiv);
            siDiv.appendChild(siInput);

            siInput.addEventListener("change", (evt) => {
                let ip = evt.target as HTMLInputElement;
                this.fireItemChangedEvent({ locationId: this.locationId });
            });

            if (this._data.hasInitialAddress !== undefined && !this._data.hasInitialAddress) {
                let setInitButton = document.createElement('button');
                setInitButton.classList.add('set-init-addr-button');
                setInitButton.innerHTML = "<span>Set Initial</span>";
                siDiv.appendChild(setInitButton);

                setInitButton.addEventListener("click", (evt) => {
                    this.onAddInitialLocationClicked(this._data.locationId);
                });
            }

            let detail2 = document.createElement("div");
            detail2.className = "detail-row";
            this.container.appendChild(detail2);

            let memoLabel = document.createElement("div");
            memoLabel.className = "label";
            memoLabel.innerHTML = "Customer Memo:"
            detail2.appendChild(memoLabel);

            let memoDiv = document.createElement("div");
            memoDiv.classList.add("form-element", "detail", "memo");
            memoDiv.innerHTML = this._data.customerMemo ? this._data.customerMemo : "";
            detail2.appendChild(memoDiv);

            let notesRow = document.createElement("div");
            notesRow.className = "detail-row";
            this.container.appendChild(notesRow);

            let notesLabel = document.createElement("div");
            notesLabel.className = "label";
            notesLabel.innerHTML = "Notes:"
            notesRow.appendChild(notesLabel);

            let notesTextarea = document.createElement("textarea");
            notesTextarea.classList.add("form-element", "detail", "notes");
            notesTextarea.setAttribute("disabled", "disabled");
            notesTextarea.setAttribute("cols", "1");
            notesTextarea.setAttribute("rows", this._data.customerNotes ? "5" : "1");
            notesTextarea.innerHTML = this._data.customerNotes ?? "";
            notesRow.appendChild(notesTextarea);

            let detail3 = document.createElement("div");
            detail3.className = "detail-row";
            this.container.appendChild(detail3);

            let emailLabel = document.createElement("div");
            emailLabel.className = "label";
            emailLabel.innerHTML = "Email(s):"
            detail3.appendChild(emailLabel);

            let emailDiv = document.createElement("div");
            emailDiv.classList.add("form-element", "detail", "email");
            emailDiv.innerHTML = this._data.emails.map(x => x.email).join(", ");
            detail3.appendChild(emailDiv);


            
            let detail6 = document.createElement("div");
            detail6.className = "detail-row";
            this.container.appendChild(detail6);

            if (this._mode !== 'orders') {
                let requestDateLabel = document.createElement("div");
                requestDateLabel.className = "label";
                requestDateLabel.innerHTML = "Request Date:";
                detail6.appendChild(requestDateLabel);

                let requestDateDiv = document.createElement("div");
                requestDateDiv.classList.add("form-element", "detail", "memo");
                requestDateDiv.innerHTML = (new Date(this._data.requestDate)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' });
                detail6.appendChild(requestDateDiv);
            }

            if (this._mode !== 'eCompliance-orders' && this._mode !== 'renewals') {
                let shippingChargeLabel = document.createElement("div");
                shippingChargeLabel.className = "label";
                shippingChargeLabel.innerHTML = "Shipping Charge:";
                detail6.appendChild(shippingChargeLabel);
                let shippingChargeDiv = document.createElement("div");
                shippingChargeDiv.classList.add("form-element", "detail", "shipping-cost");
                let shippingChargeInput = document.createElement("input");
                shippingChargeInput.classList.add("pix-input");
                shippingChargeInput.type = "text";
                shippingChargeInput.id = "shippingCost-" + locid;
                shippingChargeInput.value = this._data.shippingCost?.toFixed(2) || null;
                shippingChargeInput.style.width = "100%";
                shippingChargeInput.setAttribute("data-old-value", shippingChargeInput.value);
                shippingChargeInput.addEventListener("change", (e) => {
                    let el = e.target as HTMLInputElement;
                    this.fireItemChangedEvent({ locationId: this.locationId });
                });
                shippingChargeDiv.appendChild(shippingChargeInput);
                detail6.appendChild(shippingChargeDiv);
            }


            if (this._data.doNotBill != undefined && this._data.doNotBill == true) {
                let detail7 = document.createElement("div");
                detail7.classList.add("detail-row", "doNotBill");
                this.container.appendChild(detail7);

                let codeLabel = document.createElement("div");
                codeLabel.className = "label";
                codeLabel.innerHTML = "**DO NOT BILL**"
                detail7.appendChild(codeLabel);

                let dnbDiv = document.createElement("div");
                dnbDiv.classList.add("form-element", "detail");
                dnbDiv.style.flexDirection = "row";
                dnbDiv.innerHTML = this._data.doNotBill ? "Do not bill for this order" : "";
                detail7.appendChild(dnbDiv);
            }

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








            if (this._mode === 'update-orders' || this._mode === 'reshipments' || this._mode === 'eCompliance-orders' || this._mode === 'renewals') {
                nameInput.disabled = true;
                attentionInput.disabled = true;
                address1Input.disabled = true;
                address2Input.disabled = true;
                cityInput.disabled = true;
                stateSelect.disabled = true;
                zipInput.disabled = true;
            }
            else {
                flatpickr(startDateInput, {
                    dateFormat: "m/d/Y",
                    monthSelectorType: "static",
                    allowInput: true
                });

                flatpickr(endDateInput, {
                    dateFormat: "m/d/Y",
                    monthSelectorType: "static",
                    allowInput: true
                });

                flatpickr(shipDateInput, {
                    dateFormat: "m/d/Y",
                    monthSelectorType: "static",
                    allowInput: true
                });
            }
        }






        private validate(): boolean {
            let locId = this.locationId;
            if (this._mode === 'replacements') {
                locId = this.replacementId;
            }
            else if (this._mode === 'update-orders') {
                locId = this.updateId;
            }
            else if (this._mode === 'reshipments') {
                locId = this.reshipmentId;
            } else if (this._mode === 'eCompliance-orders' || this._mode === 'renewals' || this._mode === 'billOnly-orders') {
                locId = this.fulfillmentId;
            }

            let startDateInput = document.getElementById("startDate-" + locId) as HTMLInputElement;
            let endDateInput = document.getElementById("endDate-" + locId) as HTMLInputElement;
            let shipDateInput = document.getElementById("dateToShip-" + locId) as HTMLInputElement;
            let invoiceInput = document.getElementById("invoiceNumber-" + locId) as HTMLInputElement;
            let nameInput = document.getElementById("name-" + locId) as HTMLInputElement;
            let attentionInput = document.getElementById("attention-" + locId) as HTMLInputElement;
            let address1Input = document.getElementById("address1-" + locId) as HTMLInputElement;
            let address2Input = document.getElementById("address2-" + locId) as HTMLInputElement;
            let cityInput = document.getElementById("city-" + locId) as HTMLInputElement;
            let stateSelect = document.getElementById("state-" + locId) as HTMLSelectElement;
            let zipInput = document.getElementById("zip-" + locId) as HTMLInputElement;
            let shippingCarrierSelect = document.getElementById("shippingCarrier-" + locId) as HTMLSelectElement;
            let siInput = document.getElementById("specialInstructions-" + locId) as HTMLInputElement;

            this.container.classList.remove("invalid");

            startDateInput.classList.remove("invalid");
            endDateInput.classList.remove("invalid");
            shipDateInput.classList.remove("invalid");
            invoiceInput.classList.remove("invalid");
            nameInput.classList.remove("invalid");
            attentionInput.classList.remove("invalid");
            address1Input.classList.remove("invalid");
            address2Input.classList.remove("invalid");
            cityInput.classList.remove("invalid");
            stateSelect.classList.remove("invalid");
            zipInput.classList.remove("invalid");
            shippingCarrierSelect.classList.remove("invalid");
            siInput.classList.remove("invalid");


            let anyFailed = false;

            app.common.messages.Hide("errors");
            app.common.messages.Clear("errors");


            if (startDateInput.value.trim().length <= 0) {
                app.common.messages.Add("errors", "Start Date", "The start date cannot be blank");
                startDateInput.classList.add("invalid");
                anyFailed = true;
            }


            if (endDateInput.value.trim().length <= 0) {
                app.common.messages.Add("errors", "End Date", "The end date cannot be blank");
                endDateInput.classList.add("invalid");
                anyFailed = true;
            }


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

            if (shippingCarrierSelect.selectedIndex < 0) {
                app.common.messages.Add("errors", "Shipping Method", "The shipping method field cannot be blank");
                shippingCarrierSelect.classList.add("invalid");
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


        private async onAddInitialLocationClicked(locationId) {
            if (app.common.AreEditorsDirty) {
                Swal.fire({
                    title: 'Unsaved Changes',
                    text: "There are unsaved changes on the page.  Please save or cancel before adding the initial address.",
                    icon: 'warning',
                    showCancelButton: false,
                    confirmButtonColor: '#f8bb86',
                    cancelButtonColor: '#999',
                    confirmButtonText: 'OK'
                });
            }
            else {
                let confirm = new Modals.AddInitialLocationModal({
                    heading: "Add an initial location to this location",
                    okButtonMessage: "Yes, add initial address",
                    locationId: locationId
                });

                confirm.onActionFired(async action => {
                    if (action.confirm) {
                        let locationObject = {} as any;

                        locationObject.locationId = locationId;
                        locationObject.name = action.name;
                        locationObject.attention = action.attention;
                        locationObject.address1 = action.address1;
                        locationObject.address2 = action.address2;
                        locationObject.city = action.city;
                        locationObject.state = action.state;
                        locationObject.zip = action.zip;

                        const result = await axios.post(app.data.config.apiUrl + 'locations/' + locationId + '/initial-addresses', locationObject)
                            .then((response) => {
                                if (response.status == 201) {
                                    app.notifications.Show({ type: Notifications.Type.Success, text: "Initial location added" });
                                    this.itemChangedEventDispatcher.fire({ locationId, refreshSearch: true });
                                }
                            })
                            .catch((error) => {
                                console.log(error);
                            });

                        confirm.destroy();
                    }
                });

                confirm.ShowConfirm("Add location...");
            }
        }
    }
}