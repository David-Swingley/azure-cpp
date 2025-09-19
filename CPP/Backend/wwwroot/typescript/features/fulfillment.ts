
class FulfillOrders {
    private data: any;
    private dataDisplayed: any;
    private pageSize: number;
    private currentPageNumber: number;
    private totalPages: number;
    private itemsSelectList: any;
    private stateSelectList: any;
    private shippingMethodsSelectList: any;
    private searchInput: PixComponents.SearchInput;
    private fulfillmentPlaceholder: HTMLDivElement;
    private fulfillHeader: HTMLDivElement;
    private checkboxAll: HTMLInputElement;
    private startDate: HTMLInputElement;
    private endDate: HTMLInputElement;

    private fillControls: CustomComponents.FulfillmentGrid[];

    private createButton: HTMLButtonElement;
    private deleteButton: HTMLButtonElement;
    private exportButton: HTMLButtonElement;
    private loadingAnimation: HTMLDivElement;
    private pagination: HTMLDivElement;
    private pageSizeWrapper: HTMLDivElement;
    private pageSizeSelect: HTMLSelectElement;

    private actionType: string;
    private searchTerm: string;

    constructor(data: any, actionType: string, itemsSelectList: any, stateSelectList: any, shippingMethodsSelectList: any) {
        this.data = data;
        this.currentPageNumber = 1;
        this.pageSize = 500;
        this.totalPages = data.length ? Math.ceil(data.length / this.pageSize) : 1;
        this.dataDisplayed = data.slice(0, this.pageSize);
        this.itemsSelectList = itemsSelectList;
        this.stateSelectList = stateSelectList;
        this.shippingMethodsSelectList = shippingMethodsSelectList;

        this.actionType = actionType;
        this.init();
    }

    private init(): void {
        this.createButton = document.getElementById("create-orders-button") as HTMLButtonElement;
        this.deleteButton = document.getElementById("delete-orders-button") as HTMLButtonElement;
        this.exportButton = document.getElementById("export-orders-button") as HTMLButtonElement;
        this.loadingAnimation = document.querySelector(".processing-global") as HTMLDivElement;
        this.pagination = document.querySelector(".fulfill-pagination") as HTMLDivElement;
        this.pageSizeWrapper = document.querySelector(".fulfill-pagesize") as HTMLDivElement;
        this.pageSizeSelect = document.getElementById("pagesize") as HTMLSelectElement;
        this.startDate = document.getElementById("startDate") as HTMLInputElement;
        this.endDate = document.getElementById("endDate") as HTMLInputElement;

        this.fulfillHeader = document.querySelector(".fulfill-header") as HTMLDivElement;
        this.checkboxAll = document.getElementById("checkbox-header") as HTMLInputElement;
        this.fulfillmentPlaceholder = document.querySelector(".fulfill-placeholder") as HTMLDivElement;

        this.pagination?.addEventListener("click", (event) => {
            let selectedPage = event.target as HTMLButtonElement;

            if (selectedPage.classList.contains("fulfill-pagination__page")) {
                let activePage = document.querySelector(".active.fulfill-pagination__page") as HTMLButtonElement;
                activePage.classList.remove("active");

                selectedPage.classList.add("active");

                this.currentPageNumber = parseInt(selectedPage.innerHTML)
                this.buildControls();
            }
        });

        this.pageSizeSelect?.addEventListener("change", (event) => {
            let select = event.target as HTMLSelectElement;
            this.pageSize = parseInt(select.value);
            this.currentPageNumber = 1;
            
            this.buildControls();
        });

        this.searchTerm = "";

        if (this.startDate) {
            flatpickr(this.endDate, {
                dateFormat: "m/d/Y",
                monthSelectorType: "static",
                allowInput: true
            });
        }

        if (this.endDate) {
            flatpickr(this.startDate, {
                dateFormat: "m/d/Y",
                monthSelectorType: "static",
                allowInput: true
            });
        }
        
        if (this.actionType == "update-orders" || this.actionType == "reshipments" || this.actionType == 'eCompliance-orders') {
            this.exportButton.style.display = "none";
        }

        this.checkboxAll.addEventListener("change", (evt) => {
            for (let i of this.fillControls) {
                if (this.checkboxAll.checked && !i.isSelected) {
                    i.isSelected = true;
                    this.resetButtons(true);
                }
                else if (!this.checkboxAll.checked) {
                    i.isSelected = false;
                    this.resetButtons(false);
                }
            }
        });

        this.buildControls();

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            width: 600,
            placeholder: "Find by Name, Invoice or Email...",
            minInput: 0
        });

        this.searchInput.onReset(async (evt) => {
            this.searchInput.Spin(true);
            this.searchTerm = "";

            const locations = await axios.get(app.data.config.apiUrl + 'fulfillment/' + this.actionType);
            this.data = locations.data;
            this.currentPageNumber = 1;

            this.buildControls();

            this.searchInput.Spin(false);

        });

        this.searchInput.onSearchRequested(async event => {
            this.searchInput.Spin(true);
            this.searchTerm = event.search;

            let params = {
                query: event.search,
                filter: this.actionType === "orders" ? (document.querySelector('input[name="onHoldToggle"]:checked') as HTMLInputElement).value : 1,
            };
            
            if (this.startDate) {
                params["startDate"] = this.startDate.value;
            }
            if (this.endDate) {
                params["endDate"] = this.endDate.value;
            }

            const locations = await axios.post(app.data.config.apiUrl + 'fulfillment/' + this.actionType + '/search', params);
            this.data = locations.data;
            this.currentPageNumber = 1;

            this.buildControls();


            this.searchInput.Spin(false);
        });


        this.deleteButton.addEventListener('click', (evt) => {
            this.onDeleteClicked();
        });

        this.createButton.addEventListener('click', (evt) => {
            this.onCreateClicked();
        });

        this.exportButton.addEventListener('click', (evt) => {
            this.onExportClicked();
        });

        app.common.SaveEventCallback = () => this.save();
        app.common.SaveSuccessEventCallback = () => this.saveSuccess();

    }

    private buildPagination() {
        this.totalPages = this.data.length ? Math.ceil(this.data.length / this.pageSize) : 1;

        if (this.totalPages > 1 && this.pagination) {
            let html = "<label>Pagination:</label>";

            for (let i = 0; i < this.totalPages; i++) {
                let page = i + 1
                html += `<button class="fulfill-pagination__page ${this.currentPageNumber === page ? "active" : ""}">${page}</button>`;
            }

            this.pagination.innerHTML = html
            this.pagination.style.display = "flex";
            this.pageSizeWrapper.style.display = "block";
            this.fulfillmentPlaceholder.style.paddingTop = "260px";
        }
        else {
            this.pagination.style.display = "none";
        }
    }

    public async refreshSearchContent(): Promise<void> {
        this.searchInput.Spin(true);
        this.loadingAnimation.style.display = "block";

        const locations = await axios.post(app.data.config.apiUrl + 'fulfillment/' + this.actionType + '/search', {
            query: this.searchTerm,
            filter: this.actionType === "orders" ? (document.querySelector('input[name="onHoldToggle"]:checked') as HTMLInputElement).value : 1,
        });
        this.data = locations.data;
        this.currentPageNumber = 1;

        this.buildControls();


        this.searchInput.Spin(false);
        this.loadingAnimation.style.display = "none";
    }

    private onExportClicked() {
        let idArray = [];
        for (let i of this.fillControls) {
            if (i.isSelected) {

                let idField = null;
                if (this.actionType === "replacements") {
                    idField = i.replacementId;
                }
                else if (this.actionType === "update-orders") {
                    idField = i.updateId;
                }
                else if (this.actionType === "reshipments") {
                    idField = i.reshipmentId;
                }
                else if (this.actionType === 'eCompliance-orders' || this.actionType === 'renewals' || this.actionType === 'billOnly-orders') {
                    idField = i.fulfillmentId;
                }
                else {
                    idField = i.locationId;
                }

                idArray.push(idField);
            }
        }

        let ids = document.getElementById("locationIds") as HTMLInputElement;
        ids.value = idArray.toString();

        let form = document.getElementsByName("exportform")[0] as HTMLFormElement;
        form.action = app.data.config.apiUrl + "exports/fulfill-" + this.actionType + "/";
        form.submit();

    }


    private save(): void {
        let json = [];
        let allValid = true;

        app.common.messages.Hide("errors");

        for (let i of this.fillControls) {
            if (i.isDirty) {
                if (i.isValid) {

                    let idField = null;
                    let itemsPropertyName = "locationItems";
                    if (this.actionType === 'replacements') {
                        idField = i.replacementId;
                        itemsPropertyName = "replacementOrderItems";
                    }
                    else if (this.actionType === "update-orders") {
                        idField = i.updateId;
                        itemsPropertyName = "updateOrderItems";
                    }
                    else if (this.actionType === 'reshipments') {
                        idField = i.reshipmentId;
                    }
                    else if (this.actionType === 'eCompliance-orders' || this.actionType === 'renewals' || this.actionType === 'billOnly-orders') {
                        idField = i.fulfillmentId;
                        itemsPropertyName = "fulfillmentOrderItems";
                    }
                    else {
                        idField = i.locationId;
                    }

                    let item = {} as any;
                    item.id = idField;
                    item.patch = i.getEditJSON();

                    let gc = i.itemGridControl as CustomComponents.ItemGrid;
                    if (!gc.hasRows) {
                        app.common.messages.Add("errors", "Items", "You must enter at least one item for this location");
                        allValid = false;
                        break;
                    }

                    if (!gc.isEditing) {
                        app.common.messages.Add("errors", "Items", "You must finish entering your item before saving this record");
                        allValid = false;
                        break;
                    }

                    let itemJson = gc.getEditJSON(itemsPropertyName);

                    for (const ig of itemJson) {
                        item.patch.push(ig);
                    }

                    json.push(item);
                }
                else {
                    allValid = false;
                    break;
                }
            }
        }

        if (allValid) {
            this.submitEdits(json);
        }
        else {
            app.common.messages.Show("errors");
        }
    }


    private async saveSuccess(): Promise<void> {
        const locations = await axios.get(app.data.config.apiUrl + 'fulfillment/' + this.actionType);
        this.data = locations.data;
        this.currentPageNumber = 1;

        this.buildControls();

        let search = document.querySelector(".search-input-control input") as HTMLInputElement;
        search.value = "";
    }

    private async submitEdits(json: any): Promise<void> {
        if (json.length > 0) {
            let confirm = new Modals.ConfirmModal({
                heading: "Are you sure?",
                message: "This will update the orders you have edited",
                okButtonMessage: "Yes",
                showClose: false
            });  

            confirm.onActionFired(async action => {
                if (action.confirm) {
                    const result =
                        await axios.patch(app.data.config.apiUrl + 'fulfillment/' + this.actionType + '/update', json)
                            .then((response) => {
                                if (response.status === 204) {
                                    let message = "Orders updates SUCCESSFULLY";

                                    app.notifications.Show({ type: Notifications.Type.Success, text: message });
                                    //app.notifications.Show();

                                    confirm.destroy();

                                    this.saveSuccess();
                                }
                                else {
                                    console.log("bad request");
                                }
                            })
                            .catch((error) => {
                                console.log("error");
                            });
                }
            });

            confirm.ShowConfirm("# of Items", json.length, "Saving, please wait...");
        }
    }


    private buildControls() {
        this.resetButtons(false);
        this.fillControls = [];

        app.common.ResetDirtyState();
        app.common.HideButton("goback");
        app.common.OverrideButton("edit");
        app.common.OverrideButton("save");
        app.common.OverrideButton("cancel");

        this.dataDisplayed = this.data.slice((this.currentPageNumber - 1) * this.pageSize, this.pageSize * this.currentPageNumber);
        this.buildPagination();


        while (this.fulfillmentPlaceholder.firstChild) {
            this.fulfillmentPlaceholder.removeChild(this.fulfillmentPlaceholder.firstChild);
        }

        for (let location of this.dataDisplayed) {
            let item = new CustomComponents.FulfillmentGrid(
                this.fulfillmentPlaceholder,
                this.actionType,
                this.shippingMethodsSelectList
            );
            item.stateSelectItems = this.stateSelectList;
            item.data = location;

            item.onItemSelected(action => {
                let anySelected = false;

                let selectedCount = 0;
                let notSelectedCount = 0;

                for (let fci of this.fillControls) {
                    if (fci.isSelected) {
                        selectedCount += 1;
                    }
                    else {
                        notSelectedCount += 1;
                    }
                }


                if (selectedCount > 0) { //one selected
                    this.resetButtons(true);
                }
                else {
                    this.resetButtons(false);
                }

                if (selectedCount === this.fillControls.length) { // all selected
                    this.checkboxAll.checked = true;
                }
                else {
                    this.checkboxAll.checked = false;
                }
                if (notSelectedCount === this.fillControls.length) { //none selected
                    this.checkboxAll.checked = false;
                }
            });

            item.onItemChanged(action => {
                if (action.refreshSearch) {
                    this.refreshSearchContent();
                }
            });

            let idField = null;
            let editFields = [];
            let mode = "editable";

            let usedIdField = "";
            if (this.actionType === 'replacements') {
                idField = location.replacementOrderId;
                usedIdField = "replacementOrderId";
                mode = "edit-only";
                editFields = ["price"];
            }
            else if (this.actionType === "update-orders") {
                idField = location.updateOrderId;
                usedIdField = "updateOrderId";
                mode = "readonly";
            }
            else if (this.actionType === 'reshipments') {
                idField = location.reshipmentId;
                usedIdField = "reshipmentId";
                mode = "readonly";
            }
            else if (this.actionType === 'eCompliance-orders' || this.actionType === 'renewals' || this.actionType === 'billOnly-orders') {
                idField = location.fulfillmentOrderId;
                usedIdField = "fulfillmentOrderId";
                mode = "readonly";
            }
            else {
                if (this.actionType === 'orders') {
                    editFields = ["item", "desc", "qty"];
                }
                idField = location.locationId;
                usedIdField = "locationId";
            }

            let showPriceGrids = ['orders', 'billOnly-orders', 'replacements', 'update-orders', 'eCompliance-orders', 'renewals']
            let itemGrid = new CustomComponents.ItemGrid(
                document.getElementById("items-grid-container-" + idField) as HTMLDivElement,
                {
                    mode: mode,
                    showPrice: showPriceGrids.indexOf(this.actionType) > -1,
                    editFields: editFields,
                    title: "Items"
                }
            );

            itemGrid.selectItems = this.itemsSelectList;
            itemGrid.locationId = idField;
            itemGrid.items = location.items;

            itemGrid.onItemsChanged(action => {
                for (let i of this.fillControls) {
                    if (i.getId(this.actionType) === action.locationId) {
                        i.isDirty = true;
                        app.common.RaiseDirtyEvent();
                        break;
                    }
                }
            });

            item.itemGridControl = itemGrid;

            this.fillControls.push(item);
        }
    }

    private resetButtons(enable: boolean) {
        this.createButton.disabled = !enable;
        this.deleteButton.disabled = !enable;
        this.exportButton.disabled = !enable;
    }


    private onDeleteClicked() {
        let confirm = new Modals.ConfirmModal({
            heading: "Are you sure?",
            message: "This will remove all selected orders from fulfillment",
            okButtonMessage: "Yes, delete orders",
            showClose: false
        });



        let idArray = [];
        for (let i of this.fillControls) {
            let idField = null;
            if (this.actionType === "replacements") {
                idField = i.replacementId;
            }
            else if (this.actionType === "update-orders") {
                idField = i.updateId;
            }
            else if (this.actionType === "reshipments") {
                idField = i.reshipmentId;
            }
            else if (this.actionType === 'eCompliance-orders' || this.actionType === 'renewals' || this.actionType === 'billOnly-orders') {
                idField = i.fulfillmentId;
            }
            else {
                idField = i.locationId;
            }

            if (i.isSelected) {
                let item = {
                    id: idField
                };
                idArray.push(item);
            }
        }

        confirm.onActionFired(async action => {
            if (action.confirm) {
                const result = await axios.post(app.data.config.apiUrl + "fulfillment/" + this.actionType + "/delete", idArray)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Records deleted from fulfillment" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();

                const locations = await axios.get(app.data.config.apiUrl + 'fulfillment/' + this.actionType);
                this.data = locations.data;
                this.currentPageNumber = 1;

                this.buildControls();
            }
        });

        confirm.ShowConfirm("# of Items", idArray.length.toString(), "Deleting orders from fulfillment...");
    }


    private onCreateClicked() {
        let message = "This will create new shipping orders and set the locations to active";

        if (this.actionType === "replacements") {
            message = "This will create replacement order(s)";
        }
        else if (this.actionType === "update-orders") {
            message = "This will create quantity update order(s)";
        }
        else if (this.actionType === "reshipments") {
            message = "This will create reshipment order(s)";
        }
        else if (this.actionType === "eCompliance-order") {
            message = "This will create eCompliance order(s)"
        }
        else if (this.actionType === "renewals") {
            message = "This will create renewal order(s)"
        }
        else if (this.actionType === 'billOnly-orders') {
            message = "This will create bill only order(s)"
        }

        let idArray = [];
        for (let i of this.fillControls) {
            if (i.isSelected) {

                let idField = null;
                if (this.actionType === "replacements") {
                    idField = i.replacementId;
                }
                else if (this.actionType === "update-orders") {
                    idField = i.updateId;
                }
                else if (this.actionType === "reshipments") {
                    idField = i.reshipmentId;
                }
                else if (this.actionType === 'eCompliance-orders' || this.actionType === 'renewals' || this.actionType === 'billOnly-orders') {
                    idField = i.fulfillmentId;
                }
                else {
                    idField = i.locationId;
                }

                let item = {
                    id: idField
                };
                idArray.push(item);
            }
        }

        let confirm = new Modals.ConfirmModal({
            heading: "Are you sure?",
            message: message,
            okButtonMessage: "Yes, fulfill orders",
            error: (this.totalPages === 1 && idArray.length > 25 && idArray.length >= this.fillControls.length && this.searchTerm === "") ? "Error: All fullfil orders can not be processed at once." : "",
            showClose: false
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {
                const result = await axios.post(app.data.config.apiUrl + "fulfillment/" + this.actionType + "/create", idArray)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Shipping records created" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();

                const locations = await axios.get(app.data.config.apiUrl + 'fulfillment/' + this.actionType);
                this.data = locations.data;
                this.currentPageNumber = 1;

                this.buildControls();

            }
        });

        confirm.ShowConfirm("# of Items", idArray.length.toString(), "Creating orders, please wait...");
    }
}
