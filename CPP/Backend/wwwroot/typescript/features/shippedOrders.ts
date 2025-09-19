class ShippedOrderSearch {
    private searchInput: PixComponents.SearchInput;
    private data: any;
    private statesList: any;
    private shippingMethodsList: any;
    private gridOptions: any;

    private startDate: HTMLInputElement;
    private endDate: HTMLInputElement;
    private location: HTMLInputElement;
    private address: HTMLInputElement;

    private customerSelect: HTMLSelectElement;
    private deleteButton: HTMLButtonElement;
    private exportButton: HTMLButtonElement;
    private reshipButton: HTMLButtonElement;
    private editReshipButton: HTMLButtonElement;


    constructor(data: any, states: any, shippingMethods: any) {
        this.data = data;
        this.statesList = states;
        this.shippingMethodsList = shippingMethods;
        this.init();
    }

    private init(): void {
        this.startDate = document.getElementById("startDate") as HTMLInputElement;
        this.endDate = document.getElementById("endDate") as HTMLInputElement;
        this.location = document.getElementById("location") as HTMLInputElement;
        this.address = document.getElementById("address") as HTMLInputElement; 

        let sd = new Date();
        let ed = new Date();

        if ((typeof this.data.startDate !== 'undefined')) {
            sd = new Date(this.data.startDate);
        }
        else {
            sd.setDate(ed.getDate() - 7);
        }

        flatpickr(this.endDate, {
            defaultDate: ed.toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }),
            dateFormat: "m/d/Y",
            maxDate: "today",
            minDate: new Date().fp_incr(-1824),
            monthSelectorType: "static",
            allowInput: true
        });

        
        flatpickr(this.startDate, {
            defaultDate: sd.toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }),
            dateFormat: "m/d/Y",
            maxDate: new Date().fp_incr(-1),
            minDate: new Date().fp_incr(-1825),
            monthSelectorType: "static",
            allowInput: true
        });


        this.customerSelect = document.getElementById("customerId") as HTMLSelectElement;
        this.customerSelect.setAttribute("value", "");
        this.customerSelect.setAttribute("data-old-value", "");

        let select = new SlimSelect({
            select: this.customerSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        this.deleteButton = document.getElementById("delete-orders-button") as HTMLButtonElement;
        this.exportButton = document.getElementById("export-orders-button") as HTMLButtonElement;
        this.reshipButton = document.getElementById("create-reshipment-button") as HTMLButtonElement;
        this.editReshipButton = document.getElementById("edit-reshipment-button") as HTMLButtonElement;


        let columnDefs = [
            {
                headerName: "Order ID",
                field: "shippedOrderId",
                suppressSizeToFit: true,
                width: 100,
                headerCheckboxSelection: true,
                headerCheckboxSelectionFilteredOnly: true,
                checkboxSelection: true,
            },
            {
                headerName: "Original Order ID",
                field: "originalShippedOrderId",
                suppressSizeToFit: true,
                width: 150,
            },
            {
                headerName: "Tracking #",
                field: "trackingNumber",
                suppressSizeToFit: true,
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
                suppressSizeToFit: true,
                width: 150,
                cellStyle: (params) => app.common.GetTrackingStatusStyles(params.value),
            },
            {
                headerName: "Tracking Updated At",
                field: "trackingUpdatedAt",
                valueFormatter: (data) => app.common.FormatDate(data.value),
                suppressSizeToFit: true,
                width: 175,
            },
            {
                headerName: "Delivery Date",
                field: "dateDelivered",
                valueFormatter: (data) => app.common.FormatDate(data.value),
                suppressSizeToFit: true,
                width: 150
            },
            {
                headerName: "Carrier",
                field: "carrier",
                suppressSizeToFit: true,
                width: 125
            },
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
                suppressSizeToFit: true,
                width: 200
            },
            {
                headerName: "Location ID",
                field: "locationId",
                suppressSizeToFit: true,
                width: 125
            },
            {
                headerName: "Name",
                field: "name",
                suppressSizeToFit: true,
                width: 200,
            },
            {
                headerName: "Address 1",
                field: "address1",
                suppressSizeToFit: true,
                width: 200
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
                headerName: "Special Instructions",
                field: "specialInstructions",
                suppressSizeToFit: true,
                width: 200
            },
            {
                headerName: "Confirm Shipment",
                field: "confirmShipment",
                suppressSizeToFit: true,
                suppressMenu: true,
                sortable: false,
                suppressColumnsToolPanel: true,
                suppressFiltersToolPanel: true,
                width: 150,
                cellStyle: {
                    'text-align': 'center',
                    'display': 'flex',
                    'justify-content': 'center'
                },
                cellRenderer: (params) => {
                    var btn = document.createElement('button');
                    btn.dataset.id = params.data.shippedOrderId;
                    btn.classList.add("icon-button");

                    if (params.data.shipmentConfirmationStatus === 1) {
                        btn.disabled = true;
                        btn.innerHTML = '<div><span><svg class="table-icon" style="fill: green;"><use xlink:href="/images/icons.svg#check"></use></svg></span></div>';
                    }
                    else {
                        btn.innerHTML = '<div><span><svg class="table-icon" style="fill: #9b0000;"><use xlink:href="/images/solid.svg#exclamation-triangle"></use></svg></span></div>';
                        btn.addEventListener('click', (evt) => {
                            let button = evt.currentTarget as HTMLButtonElement;
                            let id = button.dataset.id;

                            this.onConfirmShipmentClicked(id);
                        });
                    }

                    return btn;
                },
            },
        ];

        this.gridOptions = app.common.GetDefaultGridOptions();
        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.rowSelection = 'multiple';
        this.gridOptions.rowDeselection = true;
        this.gridOptions.onSelectionChanged = () => { this.onSelectionChanged(); }

        new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            minInput: 0,
            placeholder: "Find by Shipment Name..."
        });

        this.searchInput.onSearchRequested(async event => {
            this.executeSearch(
                event.search,
                (document.querySelector('input[name="activeToggle"]:checked') as HTMLInputElement).value,
                this.startDate.value,
                this.endDate.value,
                this.location.value,
                this.customerSelect.selectedOptions[0].value,
                this.address.value
            );
        });

        this.deleteButton.addEventListener('click', (evt) => {
            this.onDeleteClicked();
        });

        this.exportButton.addEventListener('click', (evt) => {
            this.onExportClicked();
        });

        this.reshipButton.addEventListener('click', async (evt) => {
            await this.onReshipClicked();
        });

        this.editReshipButton.addEventListener('click', async (evt) => {
            await this.onEditReshipClicked();
        });

        app.common.HideButton("create");

        this.executeSearch(
            "",
            (document.querySelector('input[name="activeToggle"]:checked') as HTMLInputElement).value,
            this.startDate.value,
            this.endDate.value,
            this.location.value,
            this.customerSelect.selectedOptions[0].value,
            this.address.value
        );
    }

    private onExportClicked() {

        let idArray = [];
        let selectedRows = this.gridOptions.api.getSelectedRows();

        selectedRows.forEach(function (selectedRow, index) {
            idArray.push(selectedRow.shippedOrderId);
        });


        let ids = document.getElementById("orderIds") as HTMLInputElement;
        ids.value = idArray.toString();

        let form = document.getElementsByName("exportform")[0] as HTMLFormElement;
        form.action = app.data.config.apiUrl + "exports/shipped-orders/";
        form.submit();
    }

    private async onEditReshipClicked() {
        let selectedRows = this.gridOptions.api.getSelectedRows()

        if (selectedRows && selectedRows.length > 0) {
            let heading = "Edit Bulk Reshipment";
            let rowsWithInstructions = selectedRows.filter(item => item.specialInstructions)

            let confirm = new Modals.EditBulkReshipmentModal({
                heading: heading,
                message: "Please update special instructions",
                okButtonMessage: "Edit bulk reshipment",
                shippedOrderIds: selectedRows.map((item) => item.shippedOrderId),
                specialInstructions: rowsWithInstructions.length > 0 ? rowsWithInstructions[0].specialInstructions : "",
                showClose: false
            });

            confirm.onActionFired(async action => {
                if (action.confirm) {

                    const result = await axios.post(app.data.config.apiUrl + "shipped-orders/bulk-edit", action.order)
                        .then((response) => {
                            if (response.status == 200) {
                                app.notifications.Show({ type: Notifications.Type.Success, text: "Bulk Reshipment Edited" });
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

            confirm.showConfirm("Editing Bulk Reshipment ...");
        }
    }


    private async onReshipClicked() {
        let selectedRows = this.gridOptions.api.getSelectedRows()

        if (selectedRows && selectedRows.length > 1) {
            let heading = "Confirm Bulk Reshipment";

            let confirm = new Modals.BulkReshipmentModal({
                heading: heading,
                message: "Please update shipping charge and special instructions",
                okButtonMessage: "Create bulk reshipment",
                shippedOrderIds: selectedRows.map((item) => item.shippedOrderId),
                showClose: false
            });

            confirm.onActionFired(async action => {
                if (action.confirm) {

                    const result = await axios.post(app.data.config.apiUrl + "locations/bulk-create-reshipment", action.order)
                        .then((response) => {
                            if (response.status == 200) {
                                app.notifications.Show({ type: Notifications.Type.Success, text: "Bulk Reshipment Created" });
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

            confirm.showConfirm("Creating Bulk Reshipment ...");
        }
        else {
            let heading = "Confirm Reshipment";
            let orderId = this.gridOptions.api.getSelectedRows()[0].shippedOrderId;

            const originalOrder = await axios.get(app.data.config.apiUrl + 'shipped-orders/' + orderId);

            let confirm = new Modals.ReshipmentModal({
                heading: heading,
                message: "Please update the original shipment with any changes",
                okButtonMessage: "Create reshipment",
                order: originalOrder.data,
                states: this.statesList,
                shippingMethods: this.shippingMethodsList,
                showClose: false
            });

            confirm.onActionFired(async action => {
                if (action.confirm) {

                    const result = await axios.post(app.data.config.apiUrl + "locations/create-reshipment", action.order)
                        .then((response) => {
                            if (response.status == 200) {
                                app.notifications.Show({ type: Notifications.Type.Success, text: "Reshipment Created" });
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

            confirm.showConfirm("Creating Reshipment ...");
        }
    }

    private onDeleteClicked() {
        let confirm = new Modals.ConfirmModal({
            heading: "Are you sure?",
            message: "This will remove all the selected shipped orders from the shipping history",
            okButtonMessage: "Yes, delete shipments",
            showClose: false
        });

        let selectedRows = this.gridOptions.api.getSelectedRows();

        let idArray = [];

        selectedRows.forEach(function (selectedRow, index) {
            let item = {
                id: selectedRow.shippedOrderId
            };

            idArray.push(item);
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {
                const result = await axios.post(app.data.config.apiUrl + "shipped-orders/delete", idArray)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Shipped orders deleted" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();

                this.resetButtons();

                this.executeSearch(
                    this.searchInput.value,
                    (document.querySelector('input[name="activeToggle"]:checked') as HTMLInputElement).value,
                    this.startDate.value,
                    this.endDate.value,
                    this.location.value,
                    this.customerSelect.selectedOptions[0].value,
                    this.address.value
                );
            }
        });

        confirm.ShowConfirm("# of Items", selectedRows.length, "Deleting orders from queue...");
    }

    private onSelectionChanged() {
        this.resetButtons();
    }

    private resetButtons() {
        var selectedRows = this.gridOptions.api.getSelectedRows();

        if (selectedRows.length === 0) {
            this.deleteButton.disabled = true;
            this.exportButton.disabled = true;
            this.reshipButton.disabled = true;
            this.editReshipButton.disabled = true;
        }
        else {
            this.deleteButton.disabled = false;
            this.exportButton.disabled = false;
        }

        if (selectedRows.length > 0) {
            this.reshipButton.disabled = false;
            this.editReshipButton.disabled = false;
        }
    }



    private async executeSearch(query: string, status: string, startDate: string, endDate: string, location: string, customerId: string, address: string = "") {
        this.searchInput.Spin(true);

        this.gridOptions.api.setRowData([]);
        
        let params = {
            query: query,
            status: status,
            startDate: startDate,
            endDate: endDate,
            location: location,
            customerId: customerId,
            address: address
        }

        const orders = await axios.post(app.data.config.apiUrl + 'shipped-orders/search', params);

        this.gridOptions.api.setRowData(orders.data);

        this.searchInput.Spin(false);
    }

    private async onConfirmShipmentClicked(orderId) {
        Swal.fire({
            title: 'Are you sure?',
            text: "This shipment will be marked as received",
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: '#df8080',
            cancelButtonColor: '#999',
            confirmButtonText: 'Yes, confirm shipment'
        }).then(async (result) => {
            if (result.value) {
                await axios
                    .post(app.data.config.apiUrl + 'shipped-orders/' + orderId + '/confirm-shipment')
                    .then(async (response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Shipment Confirmed Successfully" });

                            await this.executeSearch(
                                this.searchInput.value,
                                (document.querySelector('input[name="activeToggle"]:checked') as HTMLInputElement).value,
                                this.startDate.value,
                                this.endDate.value,
                                this.location.value,
                                this.customerSelect.selectedOptions[0].value,
                                this.address.value
                            );
                        }
                        else {
                            app.notifications.Show({ type: Notifications.Type.Error, text: "Error Confirming Shipment" });
                        }
                    })
                    .catch((error) => {
                        app.notifications.Show({ type: Notifications.Type.Error, text: "Error Confirming Shipment" });
                    });
            }
        })
    }
}

class ShippedOrderTracking {
    private searchInput: PixComponents.SearchInput;
    private data: any;
    private gridOptions: any;

    private startDate: HTMLInputElement;
    private endDate: HTMLInputElement;
    private location: HTMLInputElement;

    private customerSelect: HTMLSelectElement;
    private importButton: HTMLButtonElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        this.startDate = document.getElementById("startDate") as HTMLInputElement;
        this.endDate = document.getElementById("endDate") as HTMLInputElement;
        this.location = document.getElementById("location") as HTMLInputElement;

        let sd = new Date();
        let ed = new Date();

        if ((typeof this.data.startDate !== 'undefined')) {
            sd = new Date(this.data.startDate);
        }
        else {
            sd.setDate(ed.getDate() - 7);
        }

        flatpickr(this.endDate, {
            defaultDate: ed.toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }),
            dateFormat: "m/d/Y",
            maxDate: "today",
            minDate: new Date().fp_incr(-1824),
            monthSelectorType: "static",
            allowInput: true
        });

        flatpickr(this.startDate, {
            defaultDate: sd.toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }),
            dateFormat: "m/d/Y",
            maxDate: new Date().fp_incr(-1),
            minDate: new Date().fp_incr(-1825),
            monthSelectorType: "static",
            allowInput: true
        });

        this.customerSelect = document.getElementById("customerId") as HTMLSelectElement;
        this.customerSelect.setAttribute("value", "");
        this.customerSelect.setAttribute("data-old-value", "");

        let select = new SlimSelect({
            select: this.customerSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        this.importButton = document.getElementById("import-button") as HTMLButtonElement;

        let columnDefs = [
            {
                headerName: "Order ID",
                field: "shippedOrderId",
                headerCheckboxSelection: true,
                headerCheckboxSelectionFilteredOnly: true,
                checkboxSelection: true,
                suppressSizeToFit: true,
                width: 200
            },
            {
                headerName: "Ship Date",
                field: "dateProcessed",
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                },
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Shipment",
                field: "shipmentDescription",
                suppressSizeToFit: true,
                width: 200
            },
            {
                headerName: "Location ID",
                field: "locationId",
                suppressSizeToFit: true,
                width: 125
            },
            {
                headerName: "Name",
                field: "name"
            }
        ];

        this.gridOptions = app.common.GetDefaultGridOptions();
        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.rowSelection = 'multiple';
        this.gridOptions.rowDeselection = true;
        this.gridOptions.onSelectionChanged = () => { this.onSelectionChanged(); }

        new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            minInput: 0,
            placeholder: "Find by Shipment Name..."
        });

        this.searchInput.onSearchRequested(async event => {
            this.executeSearch(
                event.search,
                (document.querySelector('input[name="activeToggle"]:checked') as HTMLInputElement).value,
                this.startDate.value,
                this.endDate.value,
                this.location.value,
                this.customerSelect.selectedOptions[0].value
            );
        });

        this.importButton.addEventListener('click', (evt) => {
            this.onImportClicked();
        });

        app.common.HideButton("create");

        this.executeSearch(
            "",
            (document.querySelector('input[name="activeToggle"]:checked') as HTMLInputElement).value,
            this.startDate.value,
            this.endDate.value,
            this.location.value,
            this.customerSelect.selectedOptions[0].value
        );
    }

    private async onImportClicked() {
        this.importButton.disabled = true;

        let idArray = [];
        let selectedRows = this.gridOptions.api.getSelectedRows();

        selectedRows.forEach(function (selectedRow, index) {
            idArray.push(selectedRow.shippedOrderId);
        });


        this.executeSearch(
            this.searchInput.value,
            (document.querySelector('input[name="activeToggle"]:checked') as HTMLInputElement).value,
            this.startDate.value,
            this.endDate.value,
            this.location.value,
            this.customerSelect.selectedOptions[0].value
        );

        this.resetButtons();
    }

    private onSelectionChanged() {
        this.resetButtons();
    }

    private resetButtons() {
        var selectedRows = this.gridOptions.api.getSelectedRows();

        if (selectedRows.length === 0) {
            this.importButton.disabled = true;
        }
        else {
            this.importButton.disabled = false;
        }
    }

    private async executeSearch(query: string, status: string, startDate: string, endDate: string, location: string, customerId: string) {
        this.searchInput.Spin(true);

        this.gridOptions.api.setRowData([]);

        const orders = await axios.post(app.data.config.apiUrl + 'shipped-orders/search', {
            query: query,
            status: status,
            startDate: startDate,
            endDate: endDate,
            location: location,
            customerId: customerId,
            noTrackingNumber: true
        });

        this.gridOptions.api.setRowData(orders.data);

        this.searchInput.Spin(false);
    }
}

