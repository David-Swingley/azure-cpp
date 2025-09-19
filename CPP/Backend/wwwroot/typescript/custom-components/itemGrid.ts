/// <reference path="../pix-components/events.ts" />

namespace CustomComponents {
    namespace CustomComponents.ItemGrid {
        export type ItemGridOptions = {
            title: string,
            mode: string,
            showPrice?: boolean,
            editFields?: string[]
        }

        export interface DataItem {
            locationItemId?: number,
            replacementOrderItemId?: number,
            itemId: number;
            item: string,
            description: string,
            quantity: number,
            price?: number
        }

        export interface TrackingDataItem extends DataItem{
            originalIdx?: number,
            status?: string,  //n=new, e=edit, d=deleted, u=unchanged
            inEdit?: boolean,
            isDirty?: boolean
        }

        export interface SelectItem {
            description: string,
            value: string,
            text: string
        }
        
        export interface ItemPrice {
            text: string,
            price: number
        }

        export interface IItemsChangeedEvent {
            locationId: number
        }

        export interface IReplacementRequestedEvent {
            locationId: number
        }

        export interface IUpdateRequestedEvent {
            locationId: number
        }
    }

    export class ItemGrid {
        private _parentElement: HTMLDivElement;
        private _originalData: CustomComponents.ItemGrid.DataItem[];
        private _trackingData: CustomComponents.ItemGrid.TrackingDataItem[];
        private _selectItems: CustomComponents.ItemGrid.SelectItem[];
        private _itemPrices: CustomComponents.ItemGrid.ItemPrice[];
        private _locationId: number;
        private _title: string;
        private _mode: string;
        private _showPrice: boolean = false;
        private _editFields: string[] = [];

        private container: HTMLDivElement;
        private header: HTMLDivElement;
        private titleDiv: HTMLDivElement;
        private addNewButton: HTMLButtonElement;
        private replacementButton: HTMLButtonElement;
        private updateButton: HTMLButtonElement;

        private table: HTMLDivElement;
        private headingRow: HTMLDivElement;
        private itemHeading: HTMLDivElement;
        private descHeading: HTMLDivElement;
        private qtyHeading: HTMLDivElement;
        private priceHeading: HTMLDivElement;
        private actionHeading: HTMLDivElement;

        private tableRows: HTMLDivElement;

        private isItemEditing: boolean;

        private anyItemsChanged: boolean;
        private originalDataLength: number;

        get hasRows(): boolean {
            let rowCount = 0;

            for (let i = 0; i < this._trackingData.length; i++) {
                let item = this._trackingData[i];
                if (item.status !== "d") {
                    rowCount += 1;
                }
            }

            if (rowCount > 0) {
                return true;
            }
            else {
                this.table.classList.add("invalid");
                return false;
            }
        }

        get isEditing(): boolean {
            let isOneRowEditing = false;

            for (let i = 0; i < this._trackingData.length; i++) {
                let item = this._trackingData[i];

                if (item.inEdit) {
                    isOneRowEditing = true;
                    break;
                }
            }

            if (!isOneRowEditing) {
                return true;
            }
            else {
                this.table.classList.add("invalid");
                return false;
            }
        }

        set items(data: CustomComponents.ItemGrid.DataItem[]) {
            this._originalData = data;
            this.originalDataLength = data.length;


            this._trackingData = [...data];

            for (let i = 0; i < this._trackingData.length; i++) {
                this._trackingData[i].originalIdx = i;
                this._trackingData[i].status = "u";
                this._trackingData[i].inEdit = false;
            }

            this.refresh();
        }

        get items() {
            let json = [];

            for (const item of this._trackingData) {
                if (item.status !== 'd') {
                    let newItem = {} as any;
                    newItem.locationItemId = item.locationItemId;
                    newItem.itemId = item.itemId;
                    newItem.item = item.item;
                    newItem.description = item.description;
                    newItem.quantity = item.quantity;

                    if (this._showPrice) {
                        newItem.price = item.price;
                    }

                    json.push(newItem);
                }
            }

            return json;
        }


        set selectItems(selectItems: CustomComponents.ItemGrid.SelectItem[]) {
            this._selectItems = selectItems;
        }
        
        set itemPrices(itemPrices: CustomComponents.ItemGrid.ItemPrice[]) {
            this._itemPrices = itemPrices;
        }

        set locationId(id: number) {
            this._locationId = id;
        }

        set showReplacement(val: boolean) {
            if (val) {
                this.replacementButton.style.display = "initial";
            }
            else {
                this.replacementButton.style.display = "none";
            }
        }

        set showUpdate(val: boolean) {
            if (val) {
                this.updateButton.style.display = "initial";
            }
            else {
                this.updateButton.style.display = "none";
            }
        }

        public getCreateJSON(): any[] {
            let json = [];

            for (const item of this._trackingData) {
                let jsonItem = {} as any;
                jsonItem.itemId = item.itemId;
                jsonItem.item = item.item;
                jsonItem.description = item.description;
                jsonItem.quantity = item.quantity;


                if (this._showPrice) {
                    jsonItem.price = item.price;
                }

                json.push(jsonItem);
            }

            return json;
        }


        public getEditJSON(propertyName: string = "locationItems"): any[] {
            let json = [];

            if (this.anyItemsChanged) {
                for (let idx = this.originalDataLength - 1; idx >= 0; idx--) {
                    let item = this._trackingData[idx];
                    if (item.status === 'u') {
                        continue;
                    }

                    let patch = {} as any;
                    patch.path = "/" + propertyName + "/" + idx;
                    patch.op = "remove";

                    json.push(patch);
                }

                for (const item of this._trackingData) {
                    if (item.status !== 'd' && item.status !== 'u') {
                        let newItem = {} as any;
                        newItem.locationId = this._locationId;
                        newItem.itemId = item.itemId;
                        newItem.item = item.item;
                        newItem.description = item.description;
                        newItem.quantity = item.quantity;

                        if (this._showPrice) {
                            newItem.price = item.price;
                        }

                        let patch = {} as any;
                        patch.path = "/" + propertyName + "/-";
                        patch.op = "add";
                        patch.value = newItem;

                        json.push(patch);
                    }
                }
            }

            return json;
        }

        public resetItemsChanged(): void {
            this.anyItemsChanged = false;

            let i = 0;
            for (const item of this._trackingData) {
                if (item.status !== 'd') {
                    i++;
                }
            }

            this.originalDataLength = i;
        }


        private itemsChangedEventDispatcher = new PixComponents.EventDispatcher<CustomComponents.ItemGrid.IItemsChangeedEvent>();
        private fireItemsChangedEvent(event: CustomComponents.ItemGrid.IItemsChangeedEvent) {
            this.itemsChangedEventDispatcher.fire(event);
        }

        public onItemsChanged(handler: PixComponents.Handler<CustomComponents.ItemGrid.IItemsChangeedEvent>) {
            this.itemsChangedEventDispatcher.subscribe(handler);
        }


        private replacementRequestedEventDispatcher = new PixComponents.EventDispatcher<CustomComponents.ItemGrid.IReplacementRequestedEvent>();
        private fireReplacementRequestedEvent(event: CustomComponents.ItemGrid.IReplacementRequestedEvent) {
            this.replacementRequestedEventDispatcher.fire(event);
        }

        public onReplacementRequested(handler: PixComponents.Handler<CustomComponents.ItemGrid.IReplacementRequestedEvent>) {
            this.replacementRequestedEventDispatcher.subscribe(handler);
        }

        private updateRequestedEventDispatcher = new PixComponents.EventDispatcher<CustomComponents.ItemGrid.IUpdateRequestedEvent>();
        private fireUpdateRequestedEvent(event: CustomComponents.ItemGrid.IUpdateRequestedEvent) {
            this.updateRequestedEventDispatcher.fire(event);
        }

        public onUpdateRequested(handler: PixComponents.Handler<CustomComponents.ItemGrid.IUpdateRequestedEvent>) {
            this.updateRequestedEventDispatcher.subscribe(handler);
        }


        constructor(parent: any, params: CustomComponents.ItemGrid.ItemGridOptions) {
            this._parentElement = this.validateElement(parent);
            this._title = params.title;
            this._mode = params.mode;  //readonly, editable, edit-only

            if (params.showPrice !== undefined) {
                this._showPrice = params.showPrice;
            }

            if (params.editFields !== undefined) {
                this._editFields = params.editFields;
            }

            this.init();
        }


        private init(): void {

            this.container = document.createElement('div');
            this.container.className = 'item-table';
            this._parentElement.appendChild(this.container);

            this.header = document.createElement('div');
            this.header.className = "header";

            this.titleDiv = document.createElement('div');
            this.titleDiv.className = "title";
            this.titleDiv.innerHTML = this._title;
            this.header.appendChild(this.titleDiv);

            let buttonsDiv = document.createElement('div');
            buttonsDiv.className = "buttons-div";

            this.addNewButton = document.createElement('button');
            this.addNewButton.className = 'add-new-button';
            this.addNewButton.innerHTML = "<span>Add New Item</span>";

            this.replacementButton = document.createElement('button');
            this.replacementButton.className = 'replacement-button';
            this.replacementButton.innerHTML = "<span>Create Replacement</span>";
            this.replacementButton.style.display = "none";

            this.updateButton = document.createElement('button');
            this.updateButton.className = 'update-button';
            this.updateButton.innerHTML = "<span>Create Qty Update</span>";
            this.updateButton.style.display = "none";

            buttonsDiv.appendChild(this.updateButton);
            buttonsDiv.appendChild(this.replacementButton);
            buttonsDiv.appendChild(this.addNewButton);

            this.header.appendChild(buttonsDiv);
            this.container.appendChild(this.header);


            this.table = document.createElement('div');
            this.table.className = "table";

            this.headingRow = document.createElement('div');
            this.headingRow.className = "heading";

            this.itemHeading = document.createElement('div');
            this.itemHeading.classList.add("column", "item");
            this.itemHeading.innerHTML = "Item";
            this.headingRow.appendChild(this.itemHeading);

            this.descHeading = document.createElement('div');
            this.descHeading.classList.add("column", "desc");
            this.descHeading.innerHTML = "Description";
            this.headingRow.appendChild(this.descHeading);

            this.qtyHeading = document.createElement('div');
            this.qtyHeading.classList.add("column", "qty");
            this.qtyHeading.innerHTML = "Quantity";
            this.headingRow.appendChild(this.qtyHeading);

            if (this._showPrice) {
                this.priceHeading = document.createElement('div');
                this.priceHeading.classList.add("column", "price");
                this.priceHeading.innerHTML = "Price";
                this.headingRow.appendChild(this.priceHeading);
            }

            this.actionHeading = document.createElement('div');
            this.actionHeading.classList.add("column", "actions", "last");
            this.actionHeading.innerHTML = "Actions";
            this.headingRow.appendChild(this.actionHeading);

            this.table.appendChild(this.headingRow);

            this.tableRows = document.createElement('div');
            this.tableRows.className = "rows";

            this.table.appendChild(this.tableRows);

            this.container.appendChild(this.table);


            this.isItemEditing = false;

            this.table.addEventListener("click", (evt) => {

                let target = evt.target as HTMLElement;

                let cell = target.closest(".cell") as HTMLDivElement;
                let row = target.closest(".row") as HTMLDivElement;

                if (row == null) //clicked on something outside the rows
                    return;

                let button = target.closest("button") as HTMLButtonElement;
                let idx = parseInt(row.dataset.idx);

                if (button != null) {
                    let parentRow = button.parentElement.parentElement;
                    let action = button.dataset.action;
                    let item = this._trackingData[idx];

                    if (action === "edit") {
                        if (this.isItemEditing)
                            return;

                        this.setItemEditingState(true);
                        item.inEdit = true;

                        this.refresh();
                    }
                    else if (action === "cancel") {
                        if (item.status === "n") {
                            this._trackingData.pop();
                        }
                        this.table.classList.remove("invalid");
                        this.setItemEditingState(false);
                        item.inEdit = false;

                        this.refresh();
                    }
                    else if (action === "save") {
                        if (this.IsValidEdit(item)) {
                            
                            let itemInput = this.getSelectorValue("item", parentRow);
                            let descInput = this.getInputValue("desc", parentRow);
                            let qtyInput = this.getInputValue("qty", parentRow);

                            item.itemId = parseInt(itemInput.value);
                            item.item = itemInput.text;
                            item.description = descInput;
                            item.quantity = parseInt(qtyInput);

                            if (this._showPrice && this.isEditable("price")) {
                                let priceInput = this.getInputValue("price", parentRow);
                                item.price = parseFloat(priceInput);
                            }

                            this.table.classList.remove("invalid");
                            
                            item.status = "e";
                            item.inEdit = false;
                            this.fireItemsChangedEvent({ locationId: this._locationId });

                            this.setItemEditingState(false);
                            this.anyItemsChanged = true;

                            this.refresh();
                        }
                    }
                    else if (action === "delete") {
                        if (this.isItemEditing)
                            return;

                        item.status = "d";
                        item.inEdit = false;
                        this.fireItemsChangedEvent({ locationId: this._locationId });

                        this.setItemEditingState(false);
                        this.anyItemsChanged = true;

                        this.refresh();
                    }
                }

                

                //    //const rowSelectedEvent = new PixComponents.Grid.RowSelectedEvent(row.dataset.id, parseInt(row.dataset.idx), colIdx);
                //    //this.fireRowSelected(rowSelectedEvent);
                //    return;
                //}

            });


            this.addNewButton.addEventListener("click", (evt) => {
                let item = {} as CustomComponents.ItemGrid.TrackingDataItem;
                item.item = "";
                item.description = "";
                item.quantity = 1;
                item.locationItemId = -1;
                item.originalIdx = -1;
                item.status = "n";
                item.inEdit = true;

                if (this._showPrice) {
                    item.price = 0;
                }

                this._trackingData.push(item);

                this.setItemEditingState(true);

                this.refresh();
            });

            this.replacementButton.addEventListener("click", (evt) => {
                this.fireReplacementRequestedEvent({ locationId: this._locationId });
            });

            this.updateButton.addEventListener("click", (evt) => {
                this.fireUpdateRequestedEvent({ locationId: this._locationId });
            })

            if (this._mode === "readonly") {
                this.addNewButton.style.display = "none";
                this.actionHeading.style.display = "none";

                if (this._showPrice) {
                    this.priceHeading.classList.add("last");
                }
                else {
                    this.qtyHeading.classList.add("last");
                }
            } else if (this._mode === "edit-only") {
                this.addNewButton.style.display = "none";
            }
        }


        private setItemEditingState(state: boolean) {
            this.isItemEditing = state;

            if (this.isItemEditing) {
                this.addNewButton.disabled = true;
                this.replacementButton.disabled = true;
                this.updateButton.disabled = true;
            }
            else {
                this.addNewButton.disabled = false;
                this.replacementButton.disabled = false;
                this.updateButton.disabled = false;
            }
        }


        private IsValidEdit(item: CustomComponents.ItemGrid.TrackingDataItem): boolean {
            let itemInput = document.getElementById("item-editor") as HTMLSelectElement;
            let descInput = document.getElementById("desc-editor") as HTMLInputElement;
            let qtyInput = document.getElementById("qty-editor") as HTMLInputElement;
            let priceInput = document.getElementById("price-editor") as HTMLInputElement;


            let anyFailed = false;


            app.common.messages.Hide("errors");
            app.common.messages.Clear("errors");

            if (this.isEditable("item") && itemInput.selectedIndex <= 0) {
                app.common.messages.Add("errors", "Items: Item", "You must select an item code");
                itemInput.classList.add("invalid");
                anyFailed = true;
            }
            //if (itemInput.value.length > 255) {
            //    app.common.messages.Add("errors", "Items: Item", "You must select at least on item code");
            //    itemInput.classList.add("invalid");
            //    anyFailed = true;

            //}

            if (this.isEditable("desc")) {
                if (descInput.value.trim().length <= 0) {
                    app.common.messages.Add("errors", "Items: Description", "The item description cannot be blank");
                    descInput.classList.add("invalid");
                    anyFailed = true;

                }
                if (descInput.value.length > 255) {
                    app.common.messages.Add("errors", "Items: Description", "The item description must be less than 255 characters");
                    descInput.classList.add("invalid");
                    anyFailed = true;

                }
            }

            if (this.isEditable("qty")) {
                if (qtyInput.value.trim().length <= 0) {
                    app.common.messages.Add("errors", "Items: Quantity", "You must enter a quantity");
                    qtyInput.classList.add("invalid");
                    anyFailed = true;

                }

                if (isNaN(parseInt(qtyInput.value))) {
                    app.common.messages.Add("errors", "Items: Quantity", "The quantity field must be a number");
                    qtyInput.classList.add("invalid");
                    anyFailed = true;

                }

                if (parseInt(qtyInput.value) <= 0) {
                    app.common.messages.Add("errors", "Items: Quantity", "The quantity field must be greater than 0");
                    qtyInput.classList.add("invalid");
                    anyFailed = true;

                }

                if (parseInt(qtyInput.value) >= 1000) {
                    app.common.messages.Add("errors", "Items: Quantity", "The quantity field must be less than 1000");
                    qtyInput.classList.add("invalid");
                    anyFailed = true;
                }
            }



            if (this._showPrice && this.isEditable("price")) {
                if (priceInput.value.trim().length <= 0) {
                    app.common.messages.Add("errors", "Items: Price", "You must enter a price");
                    priceInput.classList.add("invalid");
                    anyFailed = true;

                }

                if (isNaN(parseFloat(priceInput.value))) {
                    app.common.messages.Add("errors", "Items: Price", "The price field must be a number");
                    priceInput.classList.add("invalid");
                    anyFailed = true;

                }

                if (parseFloat(priceInput.value) < 0) {
                    app.common.messages.Add("errors", "Items: Price", "The price field must be greater than or equal to 0");
                    priceInput.classList.add("invalid");
                    anyFailed = true;
                }
            }



            if (anyFailed) {
                app.common.messages.Show("errors");
                return false;
            }
            else {
                return true;
            }
        }


        private refresh(): void {
            while (this.tableRows.firstChild) {
                this.tableRows.removeChild(this.tableRows.firstChild);
            }

            let rowCount = 0;
            let dataLength = this._trackingData.length;
            let data = this._trackingData;

            let displayedRowCount = 0;

            let editorsShowing = false;

            for (; rowCount < dataLength; rowCount++) {
                let r = data[rowCount];

                if (r.status === "d") {
                    continue;
                }

                displayedRowCount += 1;

                let row = document.createElement('div');
                row.className = "row";
                row.dataset.idx = rowCount.toString();
                row.dataset.itemId = r.itemId?.toString() ?? undefined;

                //row.dataset.id = r.locationItemId.toString();

                if (rowCount % 2) {
                    row.classList.add("alt");
                }

                if (r.inEdit) {
                    row.classList.add("selected");
                }

                let numCols = 4;

                if (this._showPrice) {
                    numCols = 5;
                }


                if (this._mode === "readonly")
                    numCols = numCols - 1;

                for (let colCount = 0; colCount < numCols; colCount++) {
                    let text = "";
                    let columnName = "";
                    let extraCss = "";

                    switch (colCount){
                        case 0:
                            text = r.item.toString();
                            columnName = "item";
                            break;

                        case 1:
                            text = r.description.toString();
                            columnName = "desc";
                            break;

                        case 2:
                            text = r.quantity.toString();
                            columnName = "qty";
                            if (r.quantity > 1) {
                                extraCss = "moreThanOne";
                            }
                            break;

                        case 3:
                            if (this._showPrice) {
                                text = r.price.toFixed(2).toString();
                                columnName = "price";
                                break;
                            }
                            else {
                                columnName = "actions";
                            }
                            break;

                        case 4:
                            if (this._showPrice) {
                                columnName = "actions";
                            }
                            break;
                    }

                    let cell = document.createElement('div');
                    cell.className = "cell";
                    cell.classList.add(columnName);

                    if (extraCss != "") {
                        cell.classList.add(extraCss);
                    }

                    if (columnName === "actions") {

                        if (r.inEdit) {
                            let saveButton = document.createElement('button');
                            saveButton.dataset.idx = rowCount.toString();
                            saveButton.dataset.action = "save";
                            saveButton.classList.add("action-button");
                            saveButton.innerHTML = '<div title="Save"><span><svg class="action-icon green"><use xlink:href="/images/icons.svg#save"></use></svg></span></div>';
                            cell.appendChild(saveButton);

                            let cancelButton = document.createElement('button');
                            cancelButton.dataset.idx = rowCount.toString();
                            cancelButton.dataset.action = "cancel";
                            cancelButton.classList.add("action-button");
                            cancelButton.innerHTML = '<div title="Cancel"><span><svg class="action-icon gray"><use xlink:href="/images/icons.svg#times"></use></svg></span></div>';
                            cell.appendChild(cancelButton);
                        }
                        else {
                            let editButton = document.createElement('button');
                            editButton.dataset.idx = rowCount.toString();
                            editButton.dataset.action = "edit";
                            editButton.classList.add("action-button");
                            editButton.innerHTML = '<div title="Edit"><span><svg class="action-icon"><use xlink:href="/images/icons.svg#pencil-alt"></use></svg></span></div>';
                            cell.appendChild(editButton);

                            if (this._mode !== "edit-only") {
                                let deleteButton = document.createElement('button');
                                deleteButton.dataset.idx = rowCount.toString();
                                deleteButton.dataset.action = "delete";
                                deleteButton.classList.add("action-button");
                                deleteButton.innerHTML = '<div title="Delete"><span><svg class="action-icon red"><use xlink:href="/images/icons.svg#minus-circle"></use></svg></span></div>';
                                cell.appendChild(deleteButton);
                            }
                        }
                    }
                    else {
                        if (r.inEdit) {
                            if (columnName === "item" && this.isEditable(columnName)) {
                                let select = document.createElement('select') as HTMLSelectElement;
                                select.className = "pix-select";
                                //input.value = text;
                                select.id = columnName + "-editor";
                                select.name = columnName + "-editor";
                                cell.appendChild(select);

                                let opt = document.createElement('option') as HTMLOptionElement;
                                opt.value = "";
                                opt.text = "Please select an item";
                                select.appendChild(opt);

                                for (const selectItem of this._selectItems) {
                                    let opt = document.createElement('option') as HTMLOptionElement;
                                    opt.value = selectItem.value;
                                    opt.text = selectItem.text;

                                    if (r.item === selectItem.text) {
                                        opt.selected = true;
                                    }
                                    select.appendChild(opt);
                                }
                            }
                            else if (this.isEditable(columnName)) {
                                let input = document.createElement('input') as HTMLInputElement;
                                input.value = text;
                                input.id = columnName + "-editor";
                                input.name = columnName + "-editor";
                                cell.appendChild(input);
                            }
                            else {
                                let textNode = document.createTextNode(text);
                                cell.appendChild(textNode);
                            }
                            editorsShowing = true;
                        }
                        else {
                            let textNode = document.createTextNode(text);
                            cell.appendChild(textNode);
                        }
                    }

                    row.appendChild(cell);
                }

                this.tableRows.appendChild(row);
            }


            if (displayedRowCount === 0) { //blank row
                let row = document.createElement('div');
                row.className = "no-results";

                let text = document.createTextNode("No items selected");
                row.appendChild(text);

                this.tableRows.appendChild(row);
            }


            if (editorsShowing && this.isEditable("item")) {
                let itemSelect = document.getElementById("item-editor") as HTMLSelectElement;

                let select = new SlimSelect({
                    select: itemSelect,
                    placeholder: "Please select an item",
                    deselectLabel: '<span class="red">✖</span>',
                    showSearch: true,
                    closeOnSelect: true,
                    allowDeselect: true,
                });

                itemSelect.addEventListener('change', (evt) => {
                    const select = evt.target as HTMLSelectElement;
                    select.classList.remove('invalid');

                    let descInput = document.getElementById("desc-editor") as HTMLInputElement;
                    let description = this._selectItems.find(x => x.value === select.selectedOptions[0].value).description;
                    descInput.value = description;
                    
                    if (this._showPrice && this.isEditable("price") && this._itemPrices) {
                        let priceInput = document.getElementById("price-editor") as HTMLInputElement;
                        let itemPrice = this._itemPrices.find(x => x.text === select.selectedOptions[0].text) 
                        
                        if (itemPrice) {
                            priceInput.value = itemPrice.price.toString();
                        }
                    }
                });
            }

        }



        private isEditable(fieldName: string) {
            return this._editFields.length === 0 || this._editFields.indexOf(fieldName) > -1
        }

        private getSelectorValue(field: string, parentRow: HTMLElement) {
            if (this.isEditable(field)) {
                var editorElement = document.getElementById(field + "-editor");
                var selector = document.getElementById(field + "-editor") as HTMLSelectElement;
                var selectedOption = selector.selectedOptions[0];

                return {
                    value: selectedOption.value,
                    text: selectedOption.text,
                }
            }

            let text = parentRow.getElementsByClassName(field)[0].textContent;
            return {
                value: parentRow.dataset.itemId,
                text: text,
            }
        }

        private getInputValue(field: string, parentRow: HTMLElement) {
            if (this.isEditable(field)) {
                var input = document.getElementById(field + "-editor") as HTMLInputElement;

                return input.value;
            }

            return parentRow.getElementsByClassName(field)[0].textContent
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