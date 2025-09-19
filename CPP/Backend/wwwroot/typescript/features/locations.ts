
class LocationSearch {
    private searchInput: PixComponents.SearchInput;
    private data: any;
    private gridOptions: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        let columnDefs = [
            {
                headerName: "Location Id",
                field: "locationId",
                suppressSizeToFit: true,
                width: 110
            },
            {
                headerName: "Invoice",
                field: "invoiceNumber",
                suppressSizeToFit: true,
                width: 90
            },
            {
                headerName: "Name",
                field: "name"
            },
            {
                headerName: "Status",
                field: "status",
                suppressSizeToFit: true,
                width: 100,
                valueGetter: (params) => {
                    if (params.data.isBadAddress) {
                        return 4;
                    }
                    else if (params.data.isRenewalRequested) {
                        return 5;
                    }
                    else {
                        return params.data.status;
                    }
                },
                valueFormatter: (params) => {
                    switch (params.value) {
                        case 0:
                            return "Inactive";

                        case 1:
                            return "New";

                        case 2:
                            return "Active";

                        case 4:
                            return "Bad Address";

                        case 5:
                            return "Renewal Requested";
                    }
                },
            },
            {
                headerName: "Attention",
                field: "attention",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Address 1",
                field: "address1",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Address 2",
                field: "address2",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "City",
                field: "city",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "State",
                field: "state",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Zip",
                field: "zip",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Expires",
                field: "endDate",
                suppressSizeToFit: true,
                width: 100,
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                }
            }
        ];

        this.gridOptions = app.common.GetDefaultGridOptions();
        this.gridOptions.columnDefs = columnDefs;

        new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.onRowDoubleClicked = (row) => {
            window.location.href = "/locations/" + row.data.locationId;
        };

        this.gridOptions.onRowClicked = (row) => {
            if (row.event.ctrlKey) {
                window.open("/locations/" + row.data.locationId, "_blank");
            }
        }

        this.gridOptions.getRowClass = (params) => {
            if (params.data.isBadAddress) {
                return 'bad-address-record';
            }

            if (params.data.isRenewalRequested) {
                return 'renewal-request-record';
            }
        };

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            placeholder: "Find by Location Name or Invoice..."
        });

        this.searchInput.onSearchRequested(async event => {
            this.executeSearch(event.search, (document.querySelector('input[name="statusToggle"]:checked') as HTMLInputElement).value);
        });

        if (this.data !== null) {
            this.searchInput.SetInputValue(this.data.query);
            this.executeSearch(this.data.query, "2");
        }
    }

    private async executeSearch(query: string, status: string) {
        this.searchInput.Spin(true);
        const customers = await axios.post(app.data.config.apiUrl + 'locations/search', {
            query: query,
            status: status
        });

        this.gridOptions.api.setRowData(customers.data);

        this.searchInput.Spin(false);
    }
}



class LocationDetail {
    private data: any;   
    private itemGrid: CustomComponents.ItemGrid;
    private billOnlyOrdersOptions: any;
    private recentShipmentOptions: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        this.itemGrid = new CustomComponents.ItemGrid(
            document.getElementById("item-grid-container") as HTMLDivElement,
            {
                mode: "readonly",
                title: "Items"
            }
        );

        this.itemGrid.items = this.data.items;

        let recentShipmentOptionsColumnDefs = [
            {
                headerName: "Ship Date",
                field: "dateProcessed",
                valueFormatter: (data) => app.common.FormatDate(data.value),
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Shipment",
                field: "shipmentDescription",
                width: 300,
            },
            {
                headerName: "Tracking #",
                field: "trackingNumber",
                width: 200,
                cellRenderer: (params) => {
                    if (typeof params.value != 'undefined') {
                        const courier = TNV.getCourier(params.value).toString();

                        if (courier) {
                            const url = TNV.getTrackingUrl(params.value, courier);

                            return "<a href='" + url + "' target='_blank'>" + params.value + "</a>";
                        }
                        else {
                            return "";
                        }
                    }
                },
            },
            {
                headerName: "Tracking Status",
                field: "trackingStatusString",
                width: 150,
                cellStyle: (params) => app.common.GetTrackingStatusStyles(params.value),
            },
            {
                headerName: "Tracking Updated At",
                field: "trackingUpdatedAt",
                valueFormatter: (data) => app.common.FormatDate(data.value),
                width: 175,
            },
            {
                headerName: "Delivery Date",
                field: "dateDelivered",
                valueFormatter: (data) => app.common.FormatDate(data.value),
                width: 150
            },
            {
                headerName: "Carrier",
                field: "carrier",
                width: 125
            },
        ];

        this.recentShipmentOptions = app.common.GetDefaultGridOptions();
        this.recentShipmentOptions.columnDefs = recentShipmentOptionsColumnDefs;
        this.recentShipmentOptions.rowData = null;

        new agGrid.Grid(document.querySelector(".grid-placeholder.shipments > .grid"), this.recentShipmentOptions);

        this.getRecentShipments();

        let billOnlyOrdersOptionsColumnDefs = [
            {
                headerName: "Date",
                field: "dateProcessed",
                valueFormatter: (data) => app.common.FormatDate(data.value),
                suppressSizeToFit: true,
                width: 100,
            },
            {
                headerName: "Order",
                field: "shipmentDescription",
                width: 300,
            },
            {
                headerName: "ID",
                field: "shippedOrderId",
                width: 100,
            },
            {
                headerName: "Invoice",
                field: "invoiceNumber",
                width: 100,
            },
        ];

        this.billOnlyOrdersOptions = app.common.GetDefaultGridOptions();
        this.billOnlyOrdersOptions.columnDefs = billOnlyOrdersOptionsColumnDefs;
        this.billOnlyOrdersOptions.rowData = null;

        new agGrid.Grid(document.querySelector(".grid-placeholder.billOnly-orders > .grid"), this.billOnlyOrdersOptions);

        this.getBillOnlyOrders();

        const tableTabs = document.querySelector(".tabs-container")
        new PixComponents.Tabs(tableTabs);
    }

    private async getRecentShipments() {
        const shipments = await axios.get(app.data.config.apiUrl + 'customers/' + this.data.customerId + '/location-shipments/' + this.data.locationId);
        this.recentShipmentOptions.api.setRowData(shipments.data);
    }

    private async getBillOnlyOrders() {
        const orders = await axios.get(app.data.config.apiUrl + 'customers/' + this.data.customerId + '/location-billOnly-orders/' + this.data.locationId);
        this.billOnlyOrdersOptions.api.setRowData(orders.data);
    }
}



class LocationEdit {
    private data: any;
    private selectList: any;
    private startDate: HTMLInputElement;
    private endDate: HTMLInputElement;
    private dateToShip: HTMLInputElement;
    private itemGrid: CustomComponents.ItemGrid;
    private recentShipmentOptions: any;
    private billOnlyOrdersOptions: any;

    private locationId: number;

    private extraAddressSelect: HTMLSelectElement;
    private extraAddressPanel: HTMLDivElement;

    constructor(data: any, selectList: any) {
        this.data = data;
        this.selectList = selectList;
        this.init();
    }

    private init(): void {

        let customerSelect = document.getElementById("customerId") as HTMLSelectElement;

        this.startDate = document.getElementById("startDate") as HTMLInputElement;
        this.endDate = document.getElementById("endDate") as HTMLInputElement;
        this.dateToShip = document.getElementById("dateToShip") as HTMLInputElement;

        let d = new Date();

        flatpickr(this.startDate, {
            //defaultDate: d.toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }),
            dateFormat: "m/d/Y",
            monthSelectorType: "static",
            allowInput: true
        });

        flatpickr(this.endDate, {
            //defaultDate: d.fp_incr(365).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }),
            dateFormat: "m/d/Y",
            monthSelectorType: "static",
            allowInput: true
        });

        flatpickr(this.dateToShip, {
            //defaultDate: d.fp_incr(365).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }),
            dateFormat: "m/d/Y",
            monthSelectorType: "static",
            allowInput: true
        });

        if (app.data.routing.action === "create") {
            if (this.data.customerId > 0) {
                customerSelect.disabled = true;
            }
            else {
                customerSelect.setAttribute("value", "");
                customerSelect.setAttribute("data-old-value", "");
            }

            this.extraAddressSelect = document.getElementById("hasInitialAddress") as HTMLSelectElement;
            this.extraAddressPanel = document.getElementById("extra-address-panel") as HTMLDivElement;

            this.extraAddressSelect.addEventListener("change", (evt) => {
                if (this.extraAddressSelect.value === "True") {
                    this.extraAddressPanel.style.display = "none";
                }
                else {
                    this.extraAddressPanel.style.display = "block";
                }
            });
        }
        else if (app.data.routing.action === "edit") {
            customerSelect.disabled = true;
            this.dateToShip.disabled = true;

            let renewButton = document.getElementById("renew-button") as HTMLButtonElement;
            renewButton.addEventListener('click', (evt) => {
                evt.preventDefault();

                this.createRenewal();
            });
        }

        app.common.editors.Enable();
        app.common.SaveSuccessEventCallback = () => this.saveSuccess();

        app.common.EnableGlobalHandling("Location", "locationId", "name", "locations");
        app.common.HandleDeletions();
        app.common.HandleAdditions();
        app.common.HandleEdits();

        this.itemGrid = new CustomComponents.ItemGrid(
            document.getElementById("item-grid-container") as HTMLDivElement,
            {
                mode: "editable",
                title: "Items"
            }
        );

        let locationInput = document.getElementById("locationId") as HTMLInputElement;
        this.locationId = parseInt(locationInput.value);

        if (app.data.routing.action === "edit") {
            this.itemGrid.showReplacement = true;
            this.itemGrid.showUpdate = true;
        }

        this.itemGrid.selectItems = this.selectList;
        this.itemGrid.locationId = this.locationId;
        this.itemGrid.items = this.data.items;

        this.itemGrid.onItemsChanged(action => {
            app.common.OtherEditorsChangingState = true;
            this.itemGrid.showReplacement = false;
            this.itemGrid.showUpdate = false;
            app.common.RaiseDirtyEvent();
        });

        this.itemGrid.onReplacementRequested(action => {
            //alert(this.itemGrid.items);
            this.onReplacementClicked();
        });

        this.itemGrid.onUpdateRequested(action => {
            this.onUpdateClicked();
        })

        let recentShipmentOptionsColumnDefs = [
            {
                headerName: "Ship Date",
                field: "dateProcessed",
                valueFormatter: (data) => app.common.FormatDate(data.value),
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Shipment",
                field: "shipmentDescription",
                width: 300,
            },
            {
                headerName: "Tracking #",
                field: "trackingNumber",
                width: 200,
                cellRenderer: (params) => {
                    if (typeof params.value != 'undefined') {
                        const courier = TNV.getCourier(params.value).toString();

                        if (courier) {
                            const url = TNV.getTrackingUrl(params.value, courier);

                            return "<a href='" + url + "' target='_blank'>" + params.value + "</a>";
                        }
                        else {
                            return "";
                        }
                    }
                },
            },
            {
                headerName: "Tracking Status",
                field: "trackingStatusString",
                width: 150,
                cellStyle: (params) => app.common.GetTrackingStatusStyles(params.value),
            },
            {
                headerName: "Tracking Updated At",
                field: "trackingUpdatedAt",
                valueFormatter: (data) => app.common.FormatDate(data.value),
                width: 175,
            },
            {
                headerName: "Delivery Date",
                field: "dateDelivered",
                valueFormatter: (data) => app.common.FormatDate(data.value),
                width: 150
            },
            {
                headerName: "Carrier",
                field: "carrier",
                width: 125
            },
        ];

        this.recentShipmentOptions = app.common.GetDefaultGridOptions();
        this.recentShipmentOptions.columnDefs = recentShipmentOptionsColumnDefs;
        this.recentShipmentOptions.rowData = null;

        new agGrid.Grid(document.querySelector(".grid-placeholder.shipments > .grid"), this.recentShipmentOptions);

        this.getRecentShipments();

        let billOnlyOrdersOptionsColumnDefs = [
            {
                headerName: "Date",
                field: "dateProcessed",
                valueFormatter: (data) => app.common.FormatDate(data.value),
                suppressSizeToFit: true,
                width: 100,
            },
            {
                headerName: "Order",
                field: "shipmentDescription",
                width: 300,
            },
            {
                headerName: "ID",
                field: "shippedOrderId",
                width: 100,
            },
            {
                headerName: "Invoice",
                field: "invoiceNumber",
                width: 100,
            },
        ];

        this.billOnlyOrdersOptions = app.common.GetDefaultGridOptions();
        this.billOnlyOrdersOptions.columnDefs = billOnlyOrdersOptionsColumnDefs;
        this.billOnlyOrdersOptions.rowData = null;

        new agGrid.Grid(document.querySelector(".grid-placeholder.billOnly-orders > .grid"), this.billOnlyOrdersOptions);

        this.getBillOnlyOrders();

        const tableTabs = document.querySelector(".tabs-container")
        new PixComponents.Tabs(tableTabs);

        app.common.CustomValidationCallback = () => {
            if (!this.itemGrid.hasRows) {
                app.common.messages.Add("errors", "Items", "You must enter at least one item for this location");
                return false;
            }

            if (!this.itemGrid.isEditing) {
                app.common.messages.Add("errors", "Items", "You must finish entering your item before saving this record");
                return false;
            }

            return true;
        }

        app.common.AppendDataToSubmitCallback = (entity) => {
            if (app.data.routing.action === "create") {
                let json = this.itemGrid.getCreateJSON();

                if (json.length > 0)
                    entity.items = json;
            }
            else if (app.data.routing.action === "edit") {
                let json = this.itemGrid.getEditJSON();

                for (const item of json) {
                    entity.push(item);
                }
            }

            return entity;
        }
    }

    private async createRenewal() {
        await axios
            .post(`${app.data.config.apiUrl}locations/${this.data.locationId}/create-renewal`)
            .then((response) => {
                if (response.status == 200) {
                    app.notifications.Show({ type: Notifications.Type.Success, text: "Renewal Order Created" });
                }
                else {
                    console.log("bad request");
                }
            })
            .catch(() => {
                console.log("error");
            });
    }

    private async getRecentShipments() {
        const shipments = await axios.get(app.data.config.apiUrl + 'customers/' + this.data.customerId + '/location-shipments/' + this.data.locationId);
        this.recentShipmentOptions.api.setRowData(shipments.data);
    }

    private async getBillOnlyOrders() {
        const orders = await axios.get(app.data.config.apiUrl + 'customers/' + this.data.customerId + '/location-billOnly-orders/' + this.data.locationId);
        this.billOnlyOrdersOptions.api.setRowData(orders.data);
    }

    private async saveSuccess(): Promise<void> {
        app.notifications.Queue({ type: Notifications.Type.Success, text: "Location Updated Successfully" });

        location.reload(); 
    }

    private onReplacementClicked() {
        //alert(JSON.stringify(this.itemGrid.items));

        let heading = "Confirm Replacement Order";

        if (this.data.noBill != undefined && this.data.noBill == true) {
            heading = "Confirm Replacement Order **NO BILL**";
        }

        let confirm = new Modals.ReplacementModal({
            heading: heading,
            message: "Please select the items and quantity to replace",
            okButtonMessage: "Create replacement",
            originalItems: this.itemGrid.items,
            showClose: false
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {
                let replacementObject = {} as any;
                let itemsArray = [];

                replacementObject.locationId = this.locationId;
                replacementObject.items = action.items;
                replacementObject.noBill = this.data.noBill;

                const result = await axios.post(app.data.config.apiUrl + "locations/create-replacement", replacementObject)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Replacement Order Created" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();
            }
        });

        confirm.showConfirm("Creating Replacement Order...");
    }

    private onUpdateClicked() {
        //alert(JSON.stringify(this.itemGrid.items));

        let heading = "Confirm Quantity Update Order";

        if (this.data.noBill != undefined && this.data.noBill == true) {
            heading = "Confirm Quantity Update Order **NO BILL**";
        }

        let confirm = new Modals.UpdateOrderModal({
            heading: heading,
            message: "Please select the items and quantity to update",
            okButtonMessage: "Create quantity update",
            originalItems: this.itemGrid.items,
            showClose: false
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {
                let updateObject = {} as any;
                let itemsArray = [];

                updateObject.locationId = this.locationId;
                updateObject.items = action.items;
                updateObject.noBill = this.data.noBill;

                const result = await axios.post(app.data.config.apiUrl + "locations/create-update", updateObject)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Quantity Update Order Created" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();
            }
        });

        confirm.showConfirm("Creating Quantity Update Order...");
    }
}



class BulkEdit {
    private searchInput: PixComponents.SearchInput;
    private data: any;
    private shippingMethodsList: any;
    private gridOptions: any;

    private inactivateButton: HTMLButtonElement;
    private doNotRenewButton: HTMLButtonElement;
    private shippingButton: HTMLButtonElement;
    private shipDateButton: HTMLButtonElement;
    private renewButton: HTMLButtonElement;
    private replaceButton: HTMLButtonElement;
    private summaryButton: HTMLButtonElement;
    private exportButton: HTMLButtonElement;
    private onHoldButton: HTMLButtonElement;

    private customerId: any;
    private customerSelect: HTMLSelectElement;
    private expireDateStart: HTMLInputElement;
    private expireDateEnd: HTMLInputElement;

    private city: HTMLInputElement;
    private stateSelect: HTMLSelectElement;
    private zip: HTMLInputElement;
    private itemSelect: HTMLSelectElement;
    private customCode: HTMLInputElement;

    constructor(data: any, shippingMethods: any) {
        this.data = data;
        this.shippingMethodsList = shippingMethods;
        this.init();
    }

    private init(): void {

        this.renewButton = document.getElementById("renew-button") as HTMLButtonElement;
        this.summaryButton = document.getElementById("summary-button") as HTMLButtonElement;

        this.inactivateButton = document.getElementById("inactivate-button") as HTMLButtonElement;
        this.doNotRenewButton = document.getElementById("did-not-renew-button") as HTMLButtonElement;
        this.shippingButton = document.getElementById("set-shipping-carrier-button") as HTMLButtonElement;
        this.replaceButton = document.getElementById("replace-button") as HTMLButtonElement;
        this.exportButton = document.getElementById("export-button") as HTMLButtonElement;
        this.shipDateButton = document.getElementById("set-ship-date-button") as HTMLButtonElement;
        this.onHoldButton = document.getElementById("remove-on-hold-button") as HTMLButtonElement;



        this.customerSelect = document.getElementById("customerId") as HTMLSelectElement;
        this.customerSelect.setAttribute("value", "");
        this.customerSelect.setAttribute("data-old-value", "");


        this.stateSelect = document.getElementById("state") as HTMLSelectElement;
        this.stateSelect.setAttribute("value", "");
        this.stateSelect.setAttribute("data-old-value", "");


        this.itemSelect = document.getElementById("itemId") as HTMLSelectElement;
        this.itemSelect.setAttribute("value", "");
        this.itemSelect.setAttribute("data-old-value", "");

        let select = new SlimSelect({
            select: this.customerSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        let select2 = new SlimSelect({
            select: this.stateSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        let select3 = new SlimSelect({
            select: this.itemSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        this.expireDateStart = document.getElementById("expireDateStart") as HTMLInputElement;
        this.expireDateEnd = document.getElementById("expireDateEnd") as HTMLInputElement;

        let d = new Date();

        flatpickr(this.expireDateStart, {
            dateFormat: "m/d/Y",
            monthSelectorType: "static",
            allowInput: true
        });

        flatpickr(this.expireDateEnd, {
            dateFormat: "m/d/Y",
            monthSelectorType: "static",
            allowInput: true
        });

        this.city = document.getElementById("city") as HTMLInputElement;
        this.zip = document.getElementById("zip") as HTMLInputElement;
        this.customCode = document.getElementById("customCode") as HTMLInputElement;




        let columnDefs = [
            {
                headerName: 'Customer ID',
                field: 'customerId',
                headerCheckboxSelection: true,
                headerCheckboxSelectionFilteredOnly: true,
                checkboxSelection: true,
                suppressSizeToFit: true,
                width: 120
            },
            {
                headerName: "Location Id",
                field: "locationId",
                suppressSizeToFit: true,
                width: 110
            },
            {
                headerName: "Expires",
                field: "endDate",
                suppressSizeToFit: true,
                width: 100,
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                }
            },
            {
                headerName: "Invoice #",
                field: "invoiceNumber",
                suppressSizeToFit: true,
                width: 110
            },
            {
                headerName: "Name",
                field: "name"
            },
            {
                headerName: "Status",
                field: "status",
                suppressSizeToFit: true,
                width: 80,
                valueGetter: (params) => {
                    if (params.data.isBadAddress) {
                        return 4;
                    }
                    else if (params.data.isRenewalRequested) {
                        return 5;
                    }
                    else {
                        return params.data.status;
                    }
                },
                valueFormatter: (params) => {
                    switch (params.value) {
                        case 0:
                            return "Inactive";

                        case 1:
                            return "New";

                        case 2:
                            return "Active";

                        case 4:
                            return "Bad Address";

                        case 5:
                            return "Renewal Requested";
                    }
                },
            },
            {
                headerName: "Attention",
                field: "attention",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Address 1",
                field: "address1",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "City",
                field: "city",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "State",
                field: "state",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Zip",
                field: "zip",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Custom Code",
                field: "customCode",
                suppressSizeToFit: true,
                width: 125
            }
        ];

        this.gridOptions = app.common.GetDefaultGridOptions();
        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.rowSelection = 'multiple';
        this.gridOptions.rowDeselection = true;
        this.gridOptions.onSelectionChanged = () => { this.onSelectionChanged(); }
        this.gridOptions.onGridReady = () => { }
        this.gridOptions.onFirstDataRendered = (params) => { this.resizeColumns(); }

        new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.onRowDoubleClicked = (row) => {
            //if (row.event.ctrlKey) {
            window.open("/locations/" + row.data.locationId + "/edit", "_blank");
            //}
        };

        this.gridOptions.getRowClass = (params) => {
            if (params.data.isBadAddress) {
                return 'bad-address-record';
            }

            if (params.data.isRenewalRequested) {
                return 'renewal-request-record';
            }
        };

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            minInput: 0,
            placeholder: "Find by customer email address..."
        });

        this.searchInput.onSearchRequested(async event => {
            this.renewButton.disabled = true;
            this.summaryButton.disabled = true;
            this.inactivateButton.disabled = true;
            this.doNotRenewButton.disabled = true;
            this.shippingButton.disabled = true;
            this.replaceButton.disabled = true;
            this.exportButton.disabled = true;
            this.shipDateButton.disabled = true;
            this.onHoldButton.disabled = true;

            this.customerId = 0;

            this.executeSearch();
        });

        //if (this.data !== null) {
        //    this.searchInput.SetInputValue(this.data.query);
        //    this.executeSearch(this.data.query, "1");
        //}

        this.renewButton.addEventListener('click', (evt) => {
            this.onRenewClicked();
        });

        this.summaryButton.addEventListener('click', (evt) => {
            this.onSummaryClicked();
        });

        this.inactivateButton.addEventListener('click', (evt) => {
            this.onInactivateClicked();
        });

        this.replaceButton.addEventListener('click', (evt) => {
            this.onReplaceClicked();
        });

        this.exportButton.addEventListener('click', (evt) => {
            this.onExportClicked();
        });

        this.doNotRenewButton.addEventListener('click', (evt) => {
            this.onDoNotRenewClicked();
        });

        this.shippingButton.addEventListener('click', (evt) => {
            this.onShippingClicked();
        });

        this.shipDateButton.addEventListener('click', (evt) => {
            this.onShipDateClicked();
        });

        this.onHoldButton.addEventListener('click', (evt) => {
            this.onHoldButtonClicked();
        });

        app.common.HideButton("goback");

        let quickFilter = document.getElementById("quick-filter-input") as HTMLInputElement;
        quickFilter.addEventListener("input", (evt) => {
            let tb = evt.target as HTMLInputElement;

            this.gridOptions.api.setQuickFilter(tb.value);
        });
    }


    private resizeColumns() {
        var allColumnIds = [];
        this.gridOptions.columnApi.getAllColumns().forEach(function (column) {
            allColumnIds.push(column.colId);
        });
        this.gridOptions.columnApi.autoSizeColumns(allColumnIds, true);
    }

    private onSummaryClicked() {
        this.summaryButton.disabled = true;
        this.summaryButton.innerHTML = "Loading, please wait..."

        //window.location.href = app.data.config.apiUrl + 'exports/account-summary/' + this.customerId;

        Utilities.SaveDownload(app.data.config.apiUrl + 'exports/account-summary/' + this.customerId, "AccountSummary.csv");

        this.summaryButton.innerHTML = "Account Summary";
        this.summaryButton.disabled = false;
    }


    private onExportClicked() {

        let idArray = [];
        let selectedRows = this.gridOptions.api.getSelectedRows();

        selectedRows.forEach(function (selectedRow, index) {
            idArray.push(selectedRow.locationId);
        });


        let ids = document.getElementById("locationIds") as HTMLInputElement;
        ids.value = idArray.toString();

        let form = document.getElementsByName("exportform")[0] as HTMLFormElement;
        form.action = app.data.config.apiUrl + "exports/bulk-edit/";
        form.submit();
    }

    private onRenewClicked() {
        let confirm = new Modals.RenewalModal({
            heading: "Confirm Renewal",
            message: "This will set all selected locations to a new invoice # and expiration date.",
            okButtonMessage: "Yes, renew locations",
            showClose: false
        });

        let selectedRows = this.gridOptions.api.getSelectedRows();

        confirm.onActionFired(async action => {
            if (action.confirm) {
                let renewObject = {} as any;
                let idArray = [];

                renewObject.customerId = this.customerId;
                renewObject.invoice = action.invoice;
                renewObject.renewalDate = new Date(Date.parse(action.renewalDate));
                renewObject.locations = idArray;

                selectedRows.forEach(function (selectedRow, index) {
                    let item = {
                        id: selectedRow.locationId
                    };

                    idArray.push(item);
                });

                console.log(renewObject);

                const result = await axios.post(app.data.config.apiUrl + "locations/renew", renewObject)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Locations renewed" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();

                this.executeSearch();
            }
        });

        confirm.ShowConfirm("# of Locations", selectedRows.length, "Renewing locations...");
    }

    private onReplaceClicked() {
        let confirm = new Modals.ConfirmModal({
            heading: "Are you sure?",
            message: "This will create replacement orders for all selected locations",
            okButtonMessage: "Create replacements",
            showClose: false
        });

        let selectedRows = this.gridOptions.api.getSelectedRows();

        let idArray = [];

        selectedRows.forEach(function (selectedRow, index) {
            let item = {
                id: selectedRow.locationId
            };

            idArray.push(item);
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {
                const result = await axios.post(app.data.config.apiUrl + "locations/quick-replace", idArray)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Replacements Created" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();

                this.executeSearch();
            }
        });

        confirm.ShowConfirm("# of Items", selectedRows.length, "Creating replacements...");
    }

    private onInactivateClicked() {
        let confirm = new Modals.ConfirmModal({
            heading: "Are you sure?",
            message: "This will set all selected locations to inactive",
            okButtonMessage: "Yes, inactivate",
            showClose: false
        });

        let selectedRows = this.gridOptions.api.getSelectedRows();

        let idArray = [];

        selectedRows.forEach(function (selectedRow, index) {
            let item = {
                id: selectedRow.locationId
            };

            idArray.push(item);
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {
                const result = await axios.post(app.data.config.apiUrl + "locations/inactivate", idArray)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Locations inactivated" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();

                this.executeSearch();
            }
        });

        confirm.ShowConfirm("# of Items", selectedRows.length, "Setting locations to inactive...");
    }

    private onHoldButtonClicked() {
        let confirm = new Modals.ConfirmModal({
            heading: "Are you sure?",
            message: "This will set all selected locations to no longer be On Hold",
            okButtonMessage: "Yes, turn off hold",
            showClose: false
        });

        let selectedRows = this.gridOptions.api.getSelectedRows();

        let idArray = [];

        selectedRows.forEach(function (selectedRow, index) {
            let item = {
                id: selectedRow.locationId
            };

            idArray.push(item);
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {
                const result = await axios.post(app.data.config.apiUrl + "locations/on-hold", idArray)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Location statuses updated" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();

                this.executeSearch();
            }
        });

        confirm.ShowConfirm("# of Items", selectedRows.length, "Setting locations to not on hold...");
    }

    private onDoNotRenewClicked() {
        let confirm = new Modals.ConfirmModal({
            heading: "Are you sure?",
            message: "This will set all selected locations to do not renew",
            okButtonMessage: "Yes, do not renew",
            showClose: false
        });

        let selectedRows = this.gridOptions.api.getSelectedRows();

        let idArray = [];

        selectedRows.forEach(function (selectedRow, index) {
            let item = {
                id: selectedRow.locationId
            };

            idArray.push(item);
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {
                const result = await axios.post(app.data.config.apiUrl + "locations/donotrenew", idArray)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Locations not renewed" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();

                this.executeSearch();
            }
        });

        confirm.ShowConfirm("# of Items", selectedRows.length, "Setting locations to do not renew...");
    }


    private onShippingClicked() {
        let confirm = new Modals.SetShippingModal({
            heading: "Confirm Shipping Method",
            message: "This will set all selected locations to the below shipping method",
            okButtonMessage: "Yes, set shipping",
            shippingMethods: this.shippingMethodsList,
            showClose: false
        });

        let selectedRows = this.gridOptions.api.getSelectedRows();

        confirm.onActionFired(async action => {
            if (action.confirm) {
                let shippingObject = {} as any;
                let idArray = [];

                shippingObject.shippingCarrier = action.shippingProvider;
                shippingObject.locations = idArray;

                selectedRows.forEach(function (selectedRow, index) {
                    let item = {
                        id: selectedRow.locationId
                    };

                    idArray.push(item);
                });

                console.log(shippingObject);

                const result = await axios.post(app.data.config.apiUrl + "locations/set-shipping", shippingObject)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Shipping provider set" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();

                this.executeSearch();
            }
        });

        confirm.ShowConfirm("# of Locations", selectedRows.length, "Setting shipping for locations...");
    }

    private onShipDateClicked() {
        let confirm = new Modals.SetShipDateModal({
            heading: "Set Ship Date",
            message: "This will set all selected locations to the below ship date",
            okButtonMessage: "Yes, set ship date",
            showClose: false
        });

        let selectedRows = this.gridOptions.api.getSelectedRows();

        confirm.onActionFired(async action => {
            if (action.confirm) {
                let shippingObject = {} as any;
                let idArray = [];

                shippingObject.shipDate = action.shipDate;
                shippingObject.locations = idArray;

                selectedRows.forEach(function (selectedRow, index) {
                    let item = {
                        id: selectedRow.locationId
                    };

                    idArray.push(item);
                });

                console.log(shippingObject);

                const result = await axios.post(app.data.config.apiUrl + "locations/set-ship-date", shippingObject)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "New ship date set" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();

                this.executeSearch();
            }
        });

        confirm.ShowConfirm("# of Locations", selectedRows.length, "Setting ship date for locations...");
    }

    private resetButtons() {
        var selectedRows = this.gridOptions.api.getSelectedRows();

        if (selectedRows.length === 0) {
            this.renewButton.disabled = true;
            this.inactivateButton.disabled = true;
            this.doNotRenewButton.disabled = true;
            this.shippingButton.disabled = true;
            this.replaceButton.disabled = true;
            this.exportButton.disabled = true;
            this.shipDateButton.disabled = true;
            this.onHoldButton.disabled = true;
        }
        else {
            this.renewButton.disabled = false;
            this.inactivateButton.disabled = false;
            this.doNotRenewButton.disabled = false;
            this.shippingButton.disabled = false;
            this.replaceButton.disabled = false;
            this.exportButton.disabled = false;
            this.shipDateButton.disabled = false;
            this.onHoldButton.disabled = false;
        }
    }

    private onSelectionChanged() {
        this.resetButtons();
    }

    private async executeSearch() {
        this.searchInput.Spin(true);

        this.gridOptions.api.setRowData([]);
        this.resetButtons();
        this.summaryButton.disabled = true;

        const customers = await axios.post(app.data.config.apiUrl + 'locations/search-bulk-edit', {
            query: this.searchInput.value,
            customerId: this.customerSelect.selectedOptions[0].value,
            expireDateStart: this.expireDateStart.value,
            expireDateEnd: this.expireDateEnd.value,
            city: this.city.value,
            state: this.stateSelect.selectedOptions[0].value,
            zip: this.zip.value,
            itemId: this.itemSelect.selectedOptions[0].value,
            customCode: this.customCode.value,
            status: (document.querySelector('input[name="statusToggle"]:checked') as HTMLInputElement).value,
            badAddress: (document.getElementById("isBadAddress") as HTMLInputElement).checked,
            renewalRequested: (document.getElementById("isRenewalRequested") as HTMLInputElement).checked,
            onHold: (document.getElementById("isOnHold") as HTMLInputElement).checked,
        });

        this.gridOptions.api.setRowData(customers.data);
        this.resizeColumns();


        if (customers.data.length > 0) {
            const customerIds = [...new Set(customers.data.map(x => x.customerId))];

            if (customerIds.length > 1) {
                this.summaryButton.disabled = true;
            }
            else if (customerIds.length == 0) {
                this.customerId = 0;
                this.summaryButton.disabled = true;
            }
            else {
                this.customerId = customerIds[0];
                this.summaryButton.disabled = false;
            }

        }

        this.searchInput.Spin(false);
    }
}



class Renewals {
    private searchInput: PixComponents.SearchInput;
    private data: any;
    private shippingMethodsList: any;
    private gridOptions: any;

    private inactivateButton: HTMLButtonElement;
    private doNotRenewButton: HTMLButtonElement;
    private shippingButton: HTMLButtonElement;
    private shipDateButton: HTMLButtonElement;
    private renewButton: HTMLButtonElement;
    private replaceButton: HTMLButtonElement;
    private summaryButton: HTMLButtonElement;
    private exportButton: HTMLButtonElement;

    private customerId: any;
    private customerSelect: HTMLSelectElement;
    private expireDateStart: HTMLInputElement;
    private expireDateEnd: HTMLInputElement;

    private city: HTMLInputElement;
    private stateSelect: HTMLSelectElement;
    private zip: HTMLInputElement;

    private itemSelect: HTMLSelectElement;

    constructor(data: any, shippingMethods: any) {
        this.data = data;
        this.shippingMethodsList = shippingMethods;
        this.init();
    }

    private init(): void {

        this.renewButton = document.getElementById("renew-button") as HTMLButtonElement;
        this.summaryButton = document.getElementById("summary-button") as HTMLButtonElement;

        this.inactivateButton = document.getElementById("inactivate-button") as HTMLButtonElement;
        this.doNotRenewButton = document.getElementById("did-not-renew-button") as HTMLButtonElement;
        this.shippingButton = document.getElementById("set-shipping-carrier-button") as HTMLButtonElement;
        this.replaceButton = document.getElementById("replace-button") as HTMLButtonElement;
        this.exportButton = document.getElementById("export-button") as HTMLButtonElement;
        this.shipDateButton = document.getElementById("set-ship-date-button") as HTMLButtonElement;



        this.customerSelect = document.getElementById("customerId") as HTMLSelectElement;
        this.customerSelect.setAttribute("value", "");
        this.customerSelect.setAttribute("data-old-value", "");


        this.stateSelect = document.getElementById("state") as HTMLSelectElement;
        this.stateSelect.setAttribute("value", "");
        this.stateSelect.setAttribute("data-old-value", "");


        this.itemSelect = document.getElementById("itemId") as HTMLSelectElement;
        this.itemSelect.setAttribute("value", "");
        this.itemSelect.setAttribute("data-old-value", "");

        let select = new SlimSelect({
            select: this.customerSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        let select2 = new SlimSelect({
            select: this.stateSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        let select3 = new SlimSelect({
            select: this.itemSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        this.expireDateStart = document.getElementById("expireDateStart") as HTMLInputElement;
        this.expireDateEnd = document.getElementById("expireDateEnd") as HTMLInputElement;

        let d = new Date();

        flatpickr(this.expireDateStart, {
            dateFormat: "m/d/Y",
            monthSelectorType: "static",
            allowInput: true
        });

        flatpickr(this.expireDateEnd, {
            dateFormat: "m/d/Y",
            monthSelectorType: "static",
            allowInput: true
        });

        this.city = document.getElementById("city") as HTMLInputElement;
        this.zip = document.getElementById("zip") as HTMLInputElement;





        let columnDefs = [
            {
                headerName: 'Customer ID',
                field: 'customerId',
                headerCheckboxSelection: true,
                headerCheckboxSelectionFilteredOnly: true,
                checkboxSelection: true,
                suppressSizeToFit: true,
                width: 120
            },
            {
                headerName: "Location Id",
                field: "locationId",
                suppressSizeToFit: true,
                width: 110
            },
            {
                headerName: "Expires",
                field: "endDate",
                suppressSizeToFit: true,
                width: 100,
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                }
            },
            {
                headerName: "Invoice #",
                field: "invoiceNumber",
                suppressSizeToFit: true,
                width: 110
            },
            {
                headerName: "Name",
                field: "name"
            },
            {
                headerName: "Status",
                field: "status",
                suppressSizeToFit: true,
                width: 80,
                valueGetter: (params) => {
                    if (params.data.isBadAddress) {
                        return 4;
                    }
                    else if (params.data.isRenewalRequested) {
                        return 5;
                    }
                    else {
                        return params.data.status;
                    }
                },
                valueFormatter: (params) => {
                    switch (params.value) {
                        case 0:
                            return "Inactive";

                        case 1:
                            return "New";

                        case 2:
                            return "Active";

                        case 4:
                            return "Bad Address";

                        case 5:
                            return "Renewal Requested";
                    }
                },
            },
            {
                headerName: "Attention",
                field: "attention",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Address 1",
                field: "address1",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "City",
                field: "city",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "State",
                field: "state",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Zip",
                field: "zip",
                suppressSizeToFit: true,
                width: 100
            },

        ];

        this.gridOptions = app.common.GetDefaultGridOptions();
        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.rowSelection = 'multiple';
        this.gridOptions.rowDeselection = true;
        this.gridOptions.onSelectionChanged = () => { this.onSelectionChanged(); }
        this.gridOptions.onGridReady = () => { }
        this.gridOptions.onFirstDataRendered = (params) => { this.resizeColumns(); }

        new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.onRowDoubleClicked = (row) => {
            //if (row.event.ctrlKey) {
            window.open("/locations/" + row.data.locationId + "/edit", "_blank");
            //}
        };

        this.gridOptions.getRowClass = (params) => {
            if (params.data.isBadAddress) {
                return 'bad-address-record';
            }

            if (params.data.isRenewalRequested) {
                return 'renewal-request-record';
            }
        };

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            minInput: 0,
            placeholder: "Find by customer email address..."
        });

        this.searchInput.onSearchRequested(async event => {
            this.renewButton.disabled = true;
            this.summaryButton.disabled = true;
            this.inactivateButton.disabled = true;
            this.doNotRenewButton.disabled = true;
            this.shippingButton.disabled = true;
            this.replaceButton.disabled = true;
            this.exportButton.disabled = true;
            this.shipDateButton.disabled = true;

            this.customerId = 0;

            this.executeSearch();
        });

        //if (this.data !== null) {
        //    this.searchInput.SetInputValue(this.data.query);
        //    this.executeSearch(this.data.query, "1");
        //}

        this.renewButton.addEventListener('click', (evt) => {
            this.onRenewClicked();
        });

        this.summaryButton.addEventListener('click', (evt) => {
            this.onSummaryClicked();
        });

        this.inactivateButton.addEventListener('click', (evt) => {
            this.onInactivateClicked();
        });

        this.replaceButton.addEventListener('click', (evt) => {
            this.onReplaceClicked();
        });

        this.exportButton.addEventListener('click', (evt) => {
            this.onExportClicked();
        });

        this.doNotRenewButton.addEventListener('click', (evt) => {
            this.onDoNotRenewClicked();
        });

        this.shippingButton.addEventListener('click', (evt) => {
            this.onShippingClicked();
        });

        this.shipDateButton.addEventListener('click', (evt) => {
            this.onShipDateClicked();
        });


        app.common.HideButton("goback");

        let quickFilter = document.getElementById("quick-filter-input") as HTMLInputElement;
        quickFilter.addEventListener("input", (evt) => {
            let tb = evt.target as HTMLInputElement;

            this.gridOptions.api.setQuickFilter(tb.value);
        });
    }


    private resizeColumns() {
        var allColumnIds = [];
        this.gridOptions.columnApi.getAllColumns().forEach(function (column) {
            allColumnIds.push(column.colId);
        });
        this.gridOptions.columnApi.autoSizeColumns(allColumnIds, true);
    }

    private onSummaryClicked() {
        this.summaryButton.disabled = true;
        this.summaryButton.innerHTML = "Loading, please wait..."

        //window.location.href = app.data.config.apiUrl + 'exports/account-summary/' + this.customerId;

        Utilities.SaveDownload(app.data.config.apiUrl + 'exports/account-summary/' + this.customerId, "AccountSummary.csv");

        this.summaryButton.innerHTML = "Account Summary";
        this.summaryButton.disabled = false;
    }


    private onExportClicked() {

        let idArray = [];
        let selectedRows = this.gridOptions.api.getSelectedRows();

        selectedRows.forEach(function (selectedRow, index) {
            idArray.push(selectedRow.locationId);
        });


        let ids = document.getElementById("locationIds") as HTMLInputElement;
        ids.value = idArray.toString();

        let form = document.getElementsByName("exportform")[0] as HTMLFormElement;
        form.action = app.data.config.apiUrl + "exports/locations-list-with-customer/";
        form.submit();
    }

    private onRenewClicked() {
        let confirm = new Modals.RenewalModal({
            heading: "Confirm Renewal",
            message: "This will set all selected locations to a new invoice # and expiration date.",
            okButtonMessage: "Yes, renew locations",
            showClose: false
        });

        let selectedRows = this.gridOptions.api.getSelectedRows();

        confirm.onActionFired(async action => {
            if (action.confirm) {
                let renewObject = {} as any;
                let idArray = [];

                renewObject.customerId = this.customerId;
                renewObject.invoice = action.invoice;
                renewObject.renewalDate = new Date(Date.parse(action.renewalDate));
                renewObject.locations = idArray;

                selectedRows.forEach(function (selectedRow, index) {
                    let item = {
                        id: selectedRow.locationId
                    };

                    idArray.push(item);
                });

                console.log(renewObject);

                const result = await axios.post(app.data.config.apiUrl + "locations/renew", renewObject)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Locations renewed" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();

                this.executeSearch();
            }
        });

        confirm.ShowConfirm("# of Locations", selectedRows.length, "Renewing locations...");
    }

    private onReplaceClicked() {
        let confirm = new Modals.ConfirmModal({
            heading: "Are you sure?",
            message: "This will create replacement orders for all selected locations",
            okButtonMessage: "Create replacements",
            showClose: false
        });

        let selectedRows = this.gridOptions.api.getSelectedRows();

        let idArray = [];

        selectedRows.forEach(function (selectedRow, index) {
            let item = {
                id: selectedRow.locationId
            };

            idArray.push(item);
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {
                const result = await axios.post(app.data.config.apiUrl + "locations/quick-replace", idArray)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Replacements Created" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();

                this.executeSearch();
            }
        });

        confirm.ShowConfirm("# of Items", selectedRows.length, "Creating replacements...");
    }

    private onInactivateClicked() {
        let confirm = new Modals.ConfirmModal({
            heading: "Are you sure?",
            message: "This will set all selected locations to inactive",
            okButtonMessage: "Yes, inactivate",
            showClose: false
        });

        let selectedRows = this.gridOptions.api.getSelectedRows();

        let idArray = [];

        selectedRows.forEach(function (selectedRow, index) {
            let item = {
                id: selectedRow.locationId
            };

            idArray.push(item);
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {
                const result = await axios.post(app.data.config.apiUrl + "locations/inactivate", idArray)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Locations inactivated" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();

                this.executeSearch();
            }
        });

        confirm.ShowConfirm("# of Items", selectedRows.length, "Setting locations to inactive...");
    }

    private onDoNotRenewClicked() {
        let confirm = new Modals.ConfirmModal({
            heading: "Are you sure?",
            message: "This will set all selected locations to do not renew",
            okButtonMessage: "Yes, do not renew",
            showClose: false
        });

        let selectedRows = this.gridOptions.api.getSelectedRows();

        let idArray = [];

        selectedRows.forEach(function (selectedRow, index) {
            let item = {
                id: selectedRow.locationId
            };

            idArray.push(item);
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {
                const result = await axios.post(app.data.config.apiUrl + "locations/donotrenew", idArray)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Locations not renewed" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();

                this.executeSearch();
            }
        });

        confirm.ShowConfirm("# of Items", selectedRows.length, "Setting locations to do not renew...");
    }


    private onShippingClicked() {
        let confirm = new Modals.SetShippingModal({
            heading: "Confirm Shipping Method",
            message: "This will set all selected locations to the below shipping method",
            okButtonMessage: "Yes, set shipping",
            shippingMethods: this.shippingMethodsList,
            showClose: false
        });

        let selectedRows = this.gridOptions.api.getSelectedRows();

        confirm.onActionFired(async action => {
            if (action.confirm) {
                let shippingObject = {} as any;
                let idArray = [];

                shippingObject.shippingCarrier = action.shippingProvider;
                shippingObject.locations = idArray;

                selectedRows.forEach(function (selectedRow, index) {
                    let item = {
                        id: selectedRow.locationId
                    };

                    idArray.push(item);
                });

                console.log(shippingObject);

                const result = await axios.post(app.data.config.apiUrl + "locations/set-shipping", shippingObject)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Shipping provider set" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();

                this.executeSearch();
            }
        });

        confirm.ShowConfirm("# of Locations", selectedRows.length, "Setting shipping for locations...");
    }

    private onShipDateClicked() {
        let confirm = new Modals.SetShipDateModal({
            heading: "Set Ship Date",
            message: "This will set all selected locations to the below ship date",
            okButtonMessage: "Yes, set ship date",
            showClose: false
        });

        let selectedRows = this.gridOptions.api.getSelectedRows();

        confirm.onActionFired(async action => {
            if (action.confirm) {
                let shippingObject = {} as any;
                let idArray = [];

                shippingObject.shipDate = action.shipDate;
                shippingObject.locations = idArray;

                selectedRows.forEach(function (selectedRow, index) {
                    let item = {
                        id: selectedRow.locationId
                    };

                    idArray.push(item);
                });

                console.log(shippingObject);

                const result = await axios.post(app.data.config.apiUrl + "locations/set-ship-date", shippingObject)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "New ship date set" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();

                this.executeSearch();
            }
        });

        confirm.ShowConfirm("# of Locations", selectedRows.length, "Setting ship date for locations...");
    }

    private resetButtons() {
        var selectedRows = this.gridOptions.api.getSelectedRows();

        if (selectedRows.length === 0) {
            this.renewButton.disabled = true;
            this.inactivateButton.disabled = true;
            this.doNotRenewButton.disabled = true;
            this.shippingButton.disabled = true;
            this.replaceButton.disabled = true;
            this.exportButton.disabled = true;
            this.shipDateButton.disabled = true;
        }
        else {
            this.renewButton.disabled = false;
            this.inactivateButton.disabled = false;
            this.doNotRenewButton.disabled = false;
            this.shippingButton.disabled = false;
            this.replaceButton.disabled = false;
            this.exportButton.disabled = false;
            this.shipDateButton.disabled = false;
        }
    }

    private onSelectionChanged() {
        this.resetButtons();
    }

    private async executeSearch() {
        this.searchInput.Spin(true);

        this.gridOptions.api.setRowData([]);
        this.resetButtons();
        this.summaryButton.disabled = true;

        const customers = await axios.post(app.data.config.apiUrl + 'locations/search-bulk-edit', {
            query: this.searchInput.value,
            customerId: this.customerSelect.selectedOptions[0].value,
            expireDateStart: this.expireDateStart.value,
            expireDateEnd: this.expireDateEnd.value,
            city: this.city.value,
            state: this.stateSelect.selectedOptions[0].value,
            zip: this.zip.value,
            itemId: this.itemSelect.selectedOptions[0].value,
            status: (document.querySelector('input[name="statusToggle"]:checked') as HTMLInputElement).value,
            badAddress: (document.getElementById("isBadAddress") as HTMLInputElement).checked,
            renewalRequested: (document.getElementById("isRenewalRequested") as HTMLInputElement).checked,
        });

        this.gridOptions.api.setRowData(customers.data);
        this.resizeColumns();


        if (customers.data.length > 0) {
            const customerIds = [...new Set(customers.data.map(x => x.customerId))];

            if (customerIds.length > 1) {
                this.summaryButton.disabled = true;
            }
            else if (customerIds.length == 0) {
                this.customerId = 0;
                this.summaryButton.disabled = true;
            }
            else {
                this.customerId = customerIds[0];
                this.summaryButton.disabled = false;
            }

        }

        this.searchInput.Spin(false);
    }
}