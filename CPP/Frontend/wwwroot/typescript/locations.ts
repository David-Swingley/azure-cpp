
class ViewLocations {

    private data: any;
    private gridOptions: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        this.gridOptions = app.common.grid.CreateDefaultGridOptions();

        let excludedColumns = app.data.user.loginType !== 3 ? new Array("select", "replace") : new Array("select", "replace", "edit", "inactivate");
        this.gridOptions.columnDefs = app.common.grid.GetAddressGridColumns(excludedColumns);

        this.gridOptions.overlayLoadingTemplate = "<span class='custom-overlay loading'><span class='loadingAnimation'></span>Loading Locations...</span>";
        this.gridOptions.overlayNoRowsTemplate = "<span class='custom-overlay'>You have no active locations.  Please call 800-745-9970 for assistance getting setup.</span>";

        new agGrid.Grid(document.querySelector(".grid-placeholder  > .grid"), this.gridOptions);

        app.common.grid.TurnOnQuickSearch(document.getElementById("quick-search-input") as HTMLInputElement);
        app.common.grid.SetupExportButtonWithStatus(
            document.getElementById("export-button") as HTMLButtonElement,
            "input[name=\"statusToggle\"]:checked",
            "exports/locations-list-{exportType}/" + app.data.user.customerId,
            "active",
            true,
            "Locations.csv"
        );


        app.common.grid.DeleteCallback = (locationId) => {
            Swal.fire({
                title: 'Are you sure?',
                text: "This location will no longer receive poster updates",
                icon: 'question',
                showCancelButton: true,
                confirmButtonColor: '#df8080',
                cancelButtonColor: '#999',
                confirmButtonText: 'Yes, remove it!'
            }).then(async (result) => {
                if (result.value) {
                    
                    const res =
                        await axios.post(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/locations/' + locationId + '/inactivate')
                            .then((response) => {
                                if (response.status == 204) {
                                    app.notifications.Show({ type: Notifications.Type.Success, text: "Location Removed Successfully" });
                                    this.getLocations();
                                }
                                else {
                                    app.notifications.Show({ type: Notifications.Type.Error, text: "Error Removing Location" });
                                }
                            })
                            .catch((error) => {
                                app.notifications.Show({ type: Notifications.Type.Error, text: "Error Removing Location" });

                            });


                }
            })
        }

        let rad = document.getElementsByName("statusToggle");
        let prevFilterValue = 2;

        for (let i = 0; i < rad.length; i++) {
            rad[i].addEventListener('change', (evt) => {
                let target = evt.target as HTMLInputElement;

                if (+target.value !== prevFilterValue) {
                    prevFilterValue = +target.value;

                    if (+target.value === 2) {
                        this.getLocations();
                    }
                    else if (+target.value === 0) {
                        this.getInactiveLocations();
                    }
                }
            });
        };

        var quickSort = document.querySelector("#sortSelect");

        quickSort.addEventListener("change", (evt) => {
            var select = evt.currentTarget as HTMLSelectElement;

            let col = "";
            let dir = "";


            switch (select.value) {
                case "SA":
                    col = "state";
                    dir = "asc";
                    break;

                case "SD":
                    col = "state";
                    dir = "desc";
                    break;

                case "":
                    col = "";
                    dir = "";
                    break;
            }

            if (col != "") {
                this.gridOptions.api.setSortModel([{
                    colId: col,
                    sort: dir
                }]);
            }
            else {
                this.gridOptions.api.setSortModel({
                    defaultState: { sort: null }
                });
            }

        });

        this.getLocations();
    }

    private async getLocations() {
        this.gridOptions.api.showLoadingOverlay()

        this.gridOptions.columnApi.setColumnVisible("edit", true);
        this.gridOptions.columnApi.setColumnVisible("inactivate", true);
        this.gridOptions.api.sizeColumnsToFit();

        const locations = await axios.get(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/locations');

        this.gridOptions.api.setRowData(locations.data);
    }

    private async getInactiveLocations() {
        this.gridOptions.api.showLoadingOverlay()

        this.gridOptions.columnApi.setColumnVisible("edit", false);
        this.gridOptions.columnApi.setColumnVisible("inactivate", false);
        this.gridOptions.api.sizeColumnsToFit();

        const locations = await axios.get(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/locations/inactive');

        this.gridOptions.api.setRowData(locations.data);
    }
}


class Verify {

    private data: any;
    private gridOptions: any;
    private verifyMessage: HTMLParagraphElement;

    private verifyButton: HTMLButtonElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        this.gridOptions = app.common.grid.CreateDefaultGridOptions();

        let excludedColumns = new Array("inactivate", "replace");
        this.gridOptions.columnDefs = app.common.grid.GetAddressGridColumns(excludedColumns);

        this.gridOptions.rowSelection = 'multiple';
        this.gridOptions.rowDeselection = true;
        this.gridOptions.onSelectionChanged = () => { this.onSelectionChanged(); }
        this.gridOptions.overlayLoadingTemplate = "<span class='custom-overlay loading'><span class='loadingAnimation'></span>Loading Locations...</span>";
        this.gridOptions.overlayNoRowsTemplate = "<span class='custom-overlay'>No locations need to be verified at this time</span>";

        new agGrid.Grid(document.querySelector(".grid-placeholder  > .grid"), this.gridOptions);

        app.common.grid.TurnOnQuickSearch(document.getElementById("quick-search-input") as HTMLInputElement);
        app.common.grid.SetupExportButton(
            document.getElementById("export-button") as HTMLButtonElement,
            "exports/locations-list-verify/" + app.data.user.customerId,
            "Locations.csv"
        );

        this.verifyButton = document.getElementById("verify-button") as HTMLButtonElement;
        this.verifyButton.addEventListener("click", (evt) => {
            this.verifyLocations();
        });

        this.verifyMessage = document.querySelector(".page-messages > .verify-message");
        this.verifyMessage.style.display = "none";


        var quickSort = document.querySelector("#sortSelect");

        quickSort.addEventListener("change", (evt) => {
            var select = evt.currentTarget as HTMLSelectElement;

            let col = "";
            let dir = "";


            switch (select.value) {
                case "SA":
                    col = "state";
                    dir = "asc";
                    break;

                case "SD":
                    col = "state";
                    dir = "desc";
                    break;

                case "":
                    col = "";
                    dir = "";
                    break;
            }

            if (col != "") {
                this.gridOptions.api.setSortModel([{
                    colId: col,
                    sort: dir
                }]);
            }
            else {
                this.gridOptions.api.setSortModel({
                    defaultState: { sort: null }
                });
            }

        });

        this.getLocations();
    }

    private async getLocations() {
        this.gridOptions.api.showLoadingOverlay()

        const locations = await axios.get(app.data.config.apiUrl + "customer/" + app.data.user.customerId + "/shipment-queue");

        if (locations.data && locations.data.length > 0) {
            this.verifyMessage.style.display = "flex";
        }
        else {
            this.verifyMessage.style.display = "none";
        }

        this.gridOptions.api.setRowData(locations.data);
    }

    private async verifyLocations() {
        this.verifyButton.disabled = true;
        this.gridOptions.api.showLoadingOverlay()

        let selectedRows = this.gridOptions.api.getSelectedRows();
        let ids = [];

        for (let row of selectedRows) {
            let item = {} as any;
            item.id = row.locationId;

            ids.push(item);
        }

        const result = await axios.post(app.data.config.apiUrl + "customer/" + app.data.user.customerId + "/verify-locations", ids)
            .then((response) => {
                if (response.status == 204) {
                    app.notifications.Show({ type: Notifications.Type.Success, text: "Locations Verified... Thank You!" });

                    this.getLocations();
                }
                else {
                    app.notifications.Show({ type: Notifications.Type.Error, text: "Error Verifying Locations" });
                }
            });
    }


    private onSelectionChanged() {
        this.resetButtons();
    }

    private resetButtons() {
        let selectedRows = this.gridOptions.api.getSelectedRows();

        if (selectedRows.length === 0) {
            this.verifyButton.disabled = true;
        }
        else {
            this.verifyButton.disabled = false;
        }
    }
}


class Renewals {

    private data: any;
    private gridOptions: any;
    private renewalMessage: HTMLParagraphElement;

    private renewButton: HTMLButtonElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        this.gridOptions = app.common.grid.CreateDefaultGridOptions();

        let excludedColumns = new Array("inactivate", "replace");
        this.gridOptions.columnDefs = app.common.grid.GetAddressGridColumns(excludedColumns);

        this.gridOptions.rowSelection = 'multiple';
        this.gridOptions.rowDeselection = true;
        this.gridOptions.onSelectionChanged = () => { this.onSelectionChanged(); }
        this.gridOptions.overlayLoadingTemplate = "<span class='custom-overlay loading'><span class='loadingAnimation'></span>Loading Locations...</span>";
        this.gridOptions.overlayNoRowsTemplate = "<span class='custom-overlay'>You have no upcoming renewals at this time</span>";

        new agGrid.Grid(document.querySelector(".grid-placeholder  > .grid"), this.gridOptions);

        app.common.grid.TurnOnQuickSearch(document.getElementById("quick-search-input") as HTMLInputElement);
        app.common.grid.SetupExportButton(
            document.getElementById("export-button") as HTMLButtonElement,
            "exports/locations-list-renewals/" + app.data.user.customerId,
            "Locations.csv"
        );

        this.renewButton = document.getElementById("renew-button") as HTMLButtonElement;
        this.renewButton.addEventListener("click", (evt) => {
            this.renewLocations();
        });

        this.renewalMessage = document.querySelector(".page-messages > .renewal-message");
        this.renewalMessage.style.display = "none";

        var quickSort = document.querySelector("#sortSelect");

        quickSort.addEventListener("change", (evt) => {
            var select = evt.currentTarget as HTMLSelectElement;

            let col = "";
            let dir = "";


            switch (select.value) {
                case "SA":
                    col = "state";
                    dir = "asc";
                    break;

                case "SD":
                    col = "state";
                    dir = "desc";
                    break;

                case "":
                    col = "";
                    dir = "";
                    break;
            }

            if (col != "") {
                this.gridOptions.api.setSortModel([{
                    colId: col,
                    sort: dir
                }]);
            }
            else {
                this.gridOptions.api.setSortModel({
                    defaultState: { sort: null }
                });
            }

        });


        this.getLocations();
    }

    private async getLocations() {
        this.gridOptions.api.showLoadingOverlay()

        const locations = await axios.get(app.data.config.apiUrl + "customer/" + app.data.user.customerId + "/upcoming-renewals");

        if (locations.data && locations.data.length > 0) {
            this.renewalMessage.style.display = "flex";
        }
        else {
            this.renewalMessage.style.display = "none";
        }

        this.gridOptions.api.setRowData(locations.data);
    }

    private async renewLocations() {
        this.renewButton.disabled = true;
        this.gridOptions.api.showLoadingOverlay()

        let selectedRows = this.gridOptions.api.getSelectedRows();
        let ids = [];

        for (let row of selectedRows) {
            let item = {} as any;
            item.id = row.locationId;

            ids.push(item);
        }

        const result = await axios.post(app.data.config.apiUrl + "customer/" + app.data.user.customerId + "/renew-locations", ids)
            .then((response) => {
                if (response.status == 204) {
                    app.notifications.Show({ type: Notifications.Type.Success, text: "Renewal Request Received... Thank You!" });

                    this.getLocations();
                }
                else {
                    app.notifications.Show({ type: Notifications.Type.Error, text: "Error Requesting Renewal" });
                }
            });
    }


    private onSelectionChanged() {
        this.resetButtons();
    }

    private resetButtons() {
        let selectedRows = this.gridOptions.api.getSelectedRows();

        if (selectedRows.length === 0) {
            this.renewButton.disabled = true;
        }
        else {
            this.renewButton.disabled = false;
        }
    }
}


class Replacements {

    private data: any;
    private gridOptions: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        this.gridOptions = app.common.grid.CreateDefaultGridOptions();

        let excludedColumns = app.data.user.loginType !== 3 ? new Array() : new Array("edit", "replace");
        this.gridOptions.columnDefs = app.common.grid.GetReplacementGridColumns(excludedColumns);

        this.gridOptions.overlayLoadingTemplate = "<span class='custom-overlay loading'><span class='loadingAnimation'></span>Loading Locations...</span>";
        this.gridOptions.overlayNoRowsTemplate = "<span class='custom-overlay'>You have no active locations.  Please call 800-745-9970 for assistance getting setup.</span>";

        new agGrid.Grid(document.querySelector(".grid-placeholder  > .grid"), this.gridOptions);

        app.common.grid.TurnOnQuickSearch(document.getElementById("quick-search-input") as HTMLInputElement);
        app.common.grid.SetupExportButton(
            document.getElementById("export-button") as HTMLButtonElement,
            "exports/locations-list-active/" + app.data.user.customerId,
            "Locations.csv"
        );

        var quickSort = document.querySelector("#sortSelect");

        quickSort.addEventListener("change", (evt) => {
            var select = evt.currentTarget as HTMLSelectElement;

            let col = "";
            let dir = "";


            switch (select.value) {
                case "SA":
                    col = "state";
                    dir = "asc";
                    break;

                case "SD":
                    col = "state";
                    dir = "desc";
                    break;

                case "":
                    col = "";
                    dir = "";
                    break;
            }

            if (col != "") {
                this.gridOptions.api.setSortModel([{
                    colId: col,
                    sort: dir
                }]);
            }
            else {
                this.gridOptions.api.setSortModel({
                    defaultState: { sort: null }
                });
            }

        });


        this.getLocations();
    }

    private async getLocations() {
        this.gridOptions.api.showLoadingOverlay()

        const locations = await axios.get(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/locations/replacements');

        let filteredDate = locations.data.filter(x => x.status === 2);  //only show active locations, not new

        this.gridOptions.api.setRowData(filteredDate);
    }
}


class ShipmentHistory {

    private data: any;
    private grid: any;
    private gridOptions: any;
    private viewButton: HTMLButtonElement;

    private extraFilters = new Map<string, HTMLSelectElement>();
    private orders: any[];

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        this.viewButton = document.getElementById("shipment-view-button") as HTMLButtonElement;
        this.viewButton.addEventListener("click", () => {
            this.viewButton.disabled = true;

            if (this.viewByLocation()) {
                this.getShipmentHistoryByLatest();
            }
            else {
                this.getShipmentHistoryByLocation();
            }
        });

        var quickSort = document.querySelector("#sortSelect");
        quickSort.addEventListener("change", (evt) => {
            var select = evt.currentTarget as HTMLSelectElement;

            let col = "";
            let dir = "";


            switch (select.value) {
                case "SA":
                    col = "state";
                    dir = "asc";
                    break;

                case "SD":
                    col = "state";
                    dir = "desc";
                    break;

                case "":
                    col = "";
                    dir = "";
                    break;
            }

            if (col != "") {
                this.gridOptions.api.setSortModel([{
                    colId: col,
                    sort: dir
                }]);
            }
            else {
                this.gridOptions.api.setSortModel({
                    defaultState: { sort: null }
                });
            }

        });

        this.extraFilters.set('trackingStatusString', document.getElementById('filterByStatus') as HTMLSelectElement);
        this.extraFilters.set('shipmentDescription', document.getElementById('filterByDescription') as HTMLSelectElement);
        this.extraFilters.forEach((v, k) => {
            this.setSelectorFilter(k, v);
        })

        this.getShipmentHistoryByLocation();
    }

    private viewByLocation() {
        return this.viewButton.innerText === "View By Recent Shipments";
    }

    private setSelectorFilter(propertyName, element) {
        element.addEventListener("change", (e) => {
            if (this.viewByLocation()) {
                let orders = this.orders;
                this.extraFilters.forEach((v, k) => {
                    orders = orders.filter(o => v.value === '' || o[k] === v.value);
                });

                this.gridOptions.api.setRowData(this.groupOrders(orders));
            } else {
                const select = e.currentTarget as HTMLSelectElement;
                const value = select.value;

                let filter = this.gridOptions.api.getFilterModel() || {};
                if (value !== '') {
                    filter[propertyName] = { type: 'equals', filter: value };
                } else {
                    filter[propertyName] = undefined;
                }

                this.gridOptions.api.setFilterModel(filter);
            }
        });
    }

    private groupOrders(orders: any[]) {
        let groups = [];

        orders.forEach(o => {
            if (groups.some(l => l.locationId === o.locationId)) {
                return;
            }

            groups.push(o);
        });

        return groups;
    }

    private async getShipmentHistoryByLocation() {

        if (this.gridOptions) {
            this.gridOptions.api.destroy();
        }

        this.gridOptions = null;
        this.gridOptions = app.common.grid.CreateDefaultGridOptions();

        this.gridOptions.columnDefs = app.common.grid.GetShipmentGridLocationColumns();
        this.gridOptions.detailCellRendererParams = app.common.grid.GetShipmentDetailGridParams();

        this.gridOptions.overlayLoadingTemplate = "<span class='custom-overlay loading'><span class='loadingAnimation'></span>Loading Shipment History...</span>";
        this.gridOptions.overlayNoRowsTemplate = "<span class='custom-overlay'>You have no shipping history to display.</span>";

        this.gridOptions.masterDetail = true;

        new agGrid.Grid(document.querySelector(".grid-placeholder  > .grid"), this.gridOptions);

        app.common.grid.TurnOnQuickSearch(document.getElementById("quick-search-input") as HTMLInputElement);
        app.common.grid.SetupExportButtonForShipmentHistory(
            document.getElementById("export-button") as HTMLButtonElement,
            "locationId",
            "exports/shipment-history/" + app.data.user.customerId,
            "selectedLocationIds",
            "Locations.csv"
        );

        this.gridOptions.onRowClicked = (row) => {
            row.node.setExpanded(!row.node.expanded);
        }

        app.common.grid.ConfirmShipmentCallback = (orderId) => {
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
                        .post(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/orders/' + orderId + '/confirm-shipment')
                        .then(async (response) => {
                            if (response.status == 200) {
                                app.notifications.Show({ type: Notifications.Type.Success, text: "Shipment Confirmed Successfully" });
                                await this.getShipmentHistoryByLocation();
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

        this.gridOptions.api.showLoadingOverlay()

        const orders = await axios.get(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/shipment-history/by-location');
        this.orders = orders.data;

        this.setFilterByDescription(this.orders);
        this.gridOptions.api.setRowData(this.groupOrders(this.orders));

        this.viewButton.innerText = "View By Recent Shipments";
        this.viewButton.disabled = false;
    }


    private async getShipmentHistoryByLatest() {

        if (this.gridOptions) {
            this.gridOptions.api.destroy();
        }

        this.gridOptions = null;
        this.gridOptions = app.common.grid.CreateDefaultGridOptions();

        this.gridOptions.columnDefs = app.common.grid.GetShipmentGridLatestColumns();

        this.gridOptions.overlayLoadingTemplate = "<span class='custom-overlay loading'><span class='loadingAnimation'></span>Loading Shipment History...</span>";
        this.gridOptions.overlayNoRowsTemplate = "<span class='custom-overlay'>You have no shipping history to display.</span>";

        new agGrid.Grid(document.querySelector(".grid-placeholder  > .grid"), this.gridOptions);

        app.common.grid.TurnOnQuickSearch(document.getElementById("quick-search-input") as HTMLInputElement);
        app.common.grid.SetupExportButtonForShipmentHistory(
            document.getElementById("export-button") as HTMLButtonElement,
            "shippedOrderId",
            "exports/shipment-history/" + app.data.user.customerId,
            "selectedOrderIds",
            "Locations.csv"
        );

        this.gridOptions.onRowClicked = (row) => {
            row.node.setExpanded(!row.node.expanded);
        }

        app.common.grid.ConfirmShipmentCallback = (orderId) => {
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
                        .post(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/orders/' + orderId + '/confirm-shipment')
                        .then(async (response) => {
                            if (response.status == 200) {
                                app.notifications.Show({ type: Notifications.Type.Success, text: "Shipment Confirmed Successfully" });
                                await this.getShipmentHistoryByLatest();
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

        this.gridOptions.api.showLoadingOverlay()

        const orders = await axios.get(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/shipment-history/by-shipment');
        this.orders = orders.data;

        this.setFilterByDescription(this.orders);
        this.gridOptions.api.setRowData(this.orders);
        
        this.viewButton.innerText = "View By Location";
        this.viewButton.disabled = false;
    }

    private setFilterByDescription(orders: any[]) {
        let filterByDescription = document.querySelector("#filterByDescription") as HTMLSelectElement;
        let optionsCount = filterByDescription.options.length;
        for (let i = optionsCount - 1; i > 0; i--) {
            filterByDescription.remove(i);
        }

        orders
            .map(o => o.shipmentDescription)
            .filter((d, index, array) => array.indexOf(d) === index)
            .forEach(d => {
                let newOption = document.createElement("option") as HTMLOptionElement;
                newOption.value = d;
                newOption.text = d;
                filterByDescription.add(newOption);
            });
    }
}


class Create {

    private data: any;
    private createButton: HTMLButtonElement;
    private loadingMessage: HTMLSpanElement;
    private errorMessage: HTMLElement;

    private name: HTMLInputElement;
    private attention: HTMLInputElement;
    private phone: HTMLInputElement;
    private address1: HTMLInputElement;
    private address2: HTMLInputElement;
    private city: HTMLInputElement;
    private stateSelect: HTMLSelectElement;
    private zip: HTMLInputElement;
    private planYearSelect: HTMLSelectElement;
    private shipDate: HTMLInputElement;
    private englishSelect: HTMLSelectElement;
    private englishQty: HTMLInputElement;
    private spanishSelect: HTMLSelectElement;
    private spanishQty: HTMLInputElement;
    private specialInstructions: HTMLInputElement;


    private extraAddressSelect: HTMLSelectElement;
    private extraAddressPanel: HTMLDivElement;

    private nameextra: HTMLInputElement;
    private attentionextra: HTMLInputElement;
    private address1extra: HTMLInputElement;
    private address2extra: HTMLInputElement;
    private cityextra: HTMLInputElement;
    private stateextraSelect: HTMLSelectElement;
    private zipextra: HTMLInputElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {

        this.loadingMessage = document.querySelector(".loading-message") as HTMLSpanElement;
        this.errorMessage = document.querySelector(".page-messages > .validation-message");
        app.common.setupValidation(this.errorMessage);

        this.createButton = document.getElementById("create-button") as HTMLButtonElement;
        this.createButton.addEventListener("click", (evt) => {
            if (this.validateInputs()) {
                this.saveLocation();
            }
        });


        this.name = document.getElementById("name") as HTMLInputElement;
        this.attention = document.getElementById("attention") as HTMLInputElement;
        this.phone = document.getElementById("phone") as HTMLInputElement;
        this.address1 = document.getElementById("address1") as HTMLInputElement;
        this.address2 = document.getElementById("address2") as HTMLInputElement;
        this.city = document.getElementById("city") as HTMLInputElement;
        this.stateSelect = document.getElementById("state") as HTMLSelectElement;
        this.zip = document.getElementById("zip") as HTMLInputElement;

        this.planYearSelect = document.getElementById("planYear") as HTMLSelectElement;
        if (app.data.user.customerIsDistributor && !app.data.user.customerDefaultPlanYear) {
            this.planYearSelect.disabled = false;
        }

        this.shipDate = document.getElementById("desiredShipDate") as HTMLInputElement;
        this.englishSelect = document.getElementById("englishProduct") as HTMLSelectElement;
        this.englishQty = document.getElementById("englishQuantity") as HTMLInputElement;
        this.spanishSelect = document.getElementById("spanishProduct") as HTMLSelectElement;
        this.spanishQty = document.getElementById("spanishQuantity") as HTMLInputElement;
        this.specialInstructions = document.getElementById("specialInstructions") as HTMLInputElement;


        this.extraAddressSelect = document.getElementById("extraaddress") as HTMLSelectElement;
        this.extraAddressPanel = document.getElementById("extra-address-panel") as HTMLDivElement;

        this.nameextra = document.getElementById("nameextra") as HTMLInputElement;
        this.attentionextra = document.getElementById("attentionextra") as HTMLInputElement;
        this.address1extra = document.getElementById("address1extra") as HTMLInputElement;
        this.address2extra = document.getElementById("address2extra") as HTMLInputElement;
        this.cityextra = document.getElementById("cityextra") as HTMLInputElement;
        this.stateextraSelect = document.getElementById("stateextra") as HTMLSelectElement;
        this.zipextra = document.getElementById("zipextra") as HTMLInputElement;

        let today = new Date();
        flatpickr(this.shipDate, {
            defaultDate: today.toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }),
            dateFormat: "m/d/Y",
            maxDate: today.fp_incr(365),
            minDate: "today",
            monthSelectorType: "static",
            allowInput: true
        });

        this.englishSelect.addEventListener("change", (evt) => {
            if (this.englishSelect.selectedIndex === 0) {
                this.englishQty.value = "";
                this.englishQty.disabled = true;
            }
            else {
                this.englishQty.disabled = false;
                //this.englishQty.select();
            }
        });

        this.spanishSelect.addEventListener("change", (evt) => {
            if (this.spanishSelect.selectedIndex === 0) {
                this.spanishQty.value = "";
                this.spanishQty.disabled = true;
            }
            else {
                this.spanishQty.disabled = false;
                //this.spanishQty.select();
            }
        });

        this.extraAddressSelect.addEventListener("change", (evt) => {
            if (this.extraAddressSelect.selectedIndex === 0) {
                this.extraAddressPanel.style.display = "none";
            }
            else {
                this.extraAddressPanel.style.display = "flex";
            }
        });

        this.zip.addEventListener("keypress", (evt: KeyboardEvent) => {
            let val = String.fromCharCode(evt.keyCode);
            var regex = /[A-Za-z0-9- ]/;
            if (!regex.test(val)) {
                evt.returnValue = false;
                evt.preventDefault();
            }
        });

        this.zipextra.addEventListener("keypress", (evt: KeyboardEvent) => {
            let val = String.fromCharCode(evt.keyCode);
            var regex = /[A-Za-z0-9- ]/;
            if (!regex.test(val)) {
                evt.returnValue = false;
                evt.preventDefault();
            }
        });

        this.englishQty.addEventListener("keypress", (evt: KeyboardEvent) => {
            let val = String.fromCharCode(evt.keyCode);
            var regex = /[0-9]/;
            if (!regex.test(val)) {
                evt.returnValue = false;
                evt.preventDefault();
            }
        });

        this.spanishQty.addEventListener("keypress", (evt: KeyboardEvent) => {
            let val = String.fromCharCode(evt.keyCode);
            var regex = /[0-9]/;
            if (!regex.test(val)) {
                evt.returnValue = false;
                evt.preventDefault();
            }
        });
    }


    private async saveLocation() {
        this.createButton.disabled = true;
        this.loadingMessage.style.display = "flex";

        let entity = {} as any;

        entity.customerId = app.data.user.customerId;
        entity.name = this.name.value;
        entity.attention = this.attention.value;
        entity.address1 = this.address1.value;
        entity.address2 = this.address2.value;
        entity.city = this.city.value;
        entity.state = this.stateSelect.selectedOptions[0].value;
        entity.zip = this.zip.value;
        entity.phone = this.phone.value;
        entity.planYear = this.planYearSelect.selectedOptions[0].value;
        entity.desiredShipDate = this.shipDate.value;
        entity.englishProduct = this.englishSelect.selectedOptions[0].value;
        entity.englishQuantity = this.englishQty.value;
        entity.spanishProduct = this.spanishSelect.selectedOptions[0].value;
        entity.spanishQuantity = this.spanishQty.value;
        entity.specialInstructions = this.specialInstructions.value;
        entity.hasInitialAddress = false;

        if (this.extraAddressSelect.selectedIndex == 1) {
            entity.hasInitialAddress = true;

            entity.nameExtra = this.nameextra.value;
            entity.attentionExtra = this.attentionextra.value;
            entity.address1Extra = this.address1extra.value;
            entity.address2Extra = this.address2extra.value;
            entity.cityExtra = this.cityextra.value;
            entity.stateExtra = this.stateextraSelect.selectedOptions[0].value;
            entity.zipExtra = this.zipextra.value;
        }

        const result =
            await axios.post(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/locations/create', entity)
                .then((response) => {
                    if (response.status == 204) {
                        app.notifications.Queue({ type: Notifications.Type.Success, text: "New Location Added Successfully" });

                        window.location.href = "/locations"
                    }
                    else {
                        app.notifications.Show({ type: Notifications.Type.Error, text: "Error Creating Location" });
                        this.createButton.disabled = false;
                        this.loadingMessage.style.display = "none";

                    }
                })
                .catch((error) => {
                    app.notifications.Show({ type: Notifications.Type.Error, text: "Error Creating Location" });
                    this.createButton.disabled = false;
                    this.loadingMessage.style.display = "none";

                });
    }


    private validateInputs(): boolean {
        let isValid = true;
        app.common.hideErrorMessage();


        let inputs = document.querySelectorAll(".form-panel input.pix-input") as unknown as HTMLInputElement[];
        for (let elem of inputs) {
            let valid = app.common.validateInput(elem);
            if (!valid)
                return false;
        }


        // custom page validations
        if (this.stateSelect.selectedIndex === 0) {
            app.common.createElementErrorMsg(this.stateSelect, "requiredSelect");
            return false;
        }


        if (this.zip.value.trim().length == 0) {
            app.common.createElementErrorMsg(this.zip, "required");
            return false;
        }
        
        if (!app.common.validateZipCode(this.zip)) {
            app.common.createElementErrorMsg(this.zip, "custom", 0, "The Zip code does not appear to be valid");
            return false;
        }


        if (this.englishSelect.selectedIndex === 0 && this.spanishSelect.selectedIndex === 0) {
            app.common.createElementErrorMsg(this.englishSelect, "custom", 0, "You must select an English Poster Set or Spanish Poster Set for this location");
            return false;
        }


        if (this.englishSelect.selectedIndex > 0) {
            if (this.englishQty.value.trim().length <= 0) {
                app.common.createElementErrorMsg(this.englishQty, "required");
                return false;
            }

            if (isNaN(parseInt(this.englishQty.value.trim()))) {
                app.common.createElementErrorMsg(this.englishQty, "custom", 0, "The Spanish Quantity must be a number between 1 and 9");
                return false;
            }

            if ((parseInt(this.englishQty.value.trim())) < 1) {
                app.common.createElementErrorMsg(this.englishQty, "custom", 0, "The Spanish Quantity must be a number between 1 and 9");
                return false;
            }
        }

        if (this.spanishSelect.selectedIndex > 0) {
            if (this.spanishQty.value.trim().length <= 0) {
                app.common.createElementErrorMsg(this.spanishQty, "required");
                return false;
            }

            if (isNaN(parseInt(this.spanishQty.value.trim()))) {
                app.common.createElementErrorMsg(this.spanishQty, "custom", 0, "The Spanish Quantity must be a number between 1 and 9");
                return false;
            }

            if ((parseInt(this.spanishQty.value.trim())) < 1) {
                app.common.createElementErrorMsg(this.spanishQty, "custom", 0, "The Spanish Quantity must be a number between 1 and 9");
                return false;
            }
        }

        //extra address
        if (this.extraAddressSelect.selectedIndex == 1) {
            if (this.nameextra.value.trim().length <= 0) {
                app.common.createElementErrorMsg(this.nameextra, "required");
                return false;
            }

            if (this.attentionextra.value.trim().length <= 0) {
                app.common.createElementErrorMsg(this.attentionextra, "required");
                return false;
            }

            if (this.address1extra.value.trim().length <= 0) {
                app.common.createElementErrorMsg(this.address1extra, "required");
                return false;
            }

            if (this.address1extra.value.trim().length > 100) {
                app.common.createElementErrorMsg(this.address1extra, "custom", 0, "The address cannot be longer than 100 characters");
                return false;
            }

            if (this.cityextra.value.trim().length <= 0) {
                app.common.createElementErrorMsg(this.cityextra, "required");
                return false;
            }

            if (this.cityextra.value.trim().length > 50) {
                app.common.createElementErrorMsg(this.cityextra, "custom", 0, "The city cannot be longer than 100 characters");
                return false;
            }

            if (this.stateextraSelect.selectedIndex === 0) {
                app.common.createElementErrorMsg(this.stateextraSelect, "requiredSelect");
                return false;
            }

            if (this.zipextra.value.trim().length == 0) {
                app.common.createElementErrorMsg(this.zipextra, "required");
                return false;
            }
            
            if (!app.common.validateZipCode(this.zipextra)) {
                app.common.createElementErrorMsg(this.zipextra, "custom", 0, "The Zip code does not appear to be valid");
                return false;
            }
        }

        return isValid;
    }

}


class Edit {

    private data: any;
    private createButton: HTMLButtonElement;
    private loadingMessage: HTMLSpanElement;
    private errorMessage: HTMLElement;

    private name: HTMLInputElement;
    private attention: HTMLInputElement;
    private phone: HTMLInputElement;
    private address1: HTMLInputElement;
    private address2: HTMLInputElement;
    private city: HTMLInputElement;
    private stateSelect: HTMLSelectElement;
    private zip: HTMLInputElement;
    private invoiceNumber: HTMLInputElement;
    private specialInstructions: HTMLInputElement;

    private referrer: string;
    private originalData: any;


    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void{
        this.loadingMessage = document.querySelector(".loading-message") as HTMLSpanElement;
        this.errorMessage = document.querySelector(".page-messages > .validation-message");
        app.common.setupValidation(this.errorMessage);

        this.createButton = document.getElementById("save-button") as HTMLButtonElement;
        this.createButton.addEventListener("click", (evt) => {
            if (this.validateInputs()) {
                this.saveLocation();
            }
        });

        this.name = document.getElementById("name") as HTMLInputElement;
        this.attention = document.getElementById("attention") as HTMLInputElement;
        this.phone = document.getElementById("phone") as HTMLInputElement;
        this.address1 = document.getElementById("address1") as HTMLInputElement;
        this.address2 = document.getElementById("address2") as HTMLInputElement;
        this.city = document.getElementById("city") as HTMLInputElement;
        this.stateSelect = document.getElementById("state") as HTMLSelectElement;
        this.zip = document.getElementById("zip") as HTMLInputElement;
        this.invoiceNumber = document.getElementById("invoiceNumber") as HTMLInputElement;
        this.specialInstructions = document.getElementById("specialInstructions") as HTMLInputElement;

        //this.stateSelect.value = this.data.state;

        this.zip.addEventListener("keypress", (evt: KeyboardEvent) => {
            let val = String.fromCharCode(evt.keyCode);
            var regex = /[0-9,-]/;
            if (!regex.test(val)) {
                evt.returnValue = false;
                evt.preventDefault();
            }
        });

        this.referrer = document.referrer;

        app.blockPageReady = true;
        this.getLocation();
    }


    private async getLocation() {
        const location = await axios.get(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/location/' + this.data)
            .then((response) => {
                this.bindLocation(response.data);
            })
            .catch((error) => {
                app.notifications.Show({ type: Notifications.Type.Error, text: "Error Getting Location" });
            })
            .finally(() => {
                document.getElementById("preloader").style.display = "none";
            });
    }

    private bindLocation(data: any) {
        this.originalData = data;

        let location = data;

        this.name.value = location.name;

        if (location.attention) {
            this.attention.value = location.attention;
        }

        if (location.phone) {
            this.phone.value = location.phone;
        }

        this.address1.value = location.address1;

        if (location.address2) {
            this.address2.value = location.address2;
        }

        this.city.value = location.city;
        this.stateSelect.value = location.state;
        this.zip.value = location.zip;

        if (location.invoiceNumber) {
            this.invoiceNumber.value = location.invoiceNumber;
        }

        if (location.specialInstructions) {
            this.specialInstructions.value = location.specialInstructions;
        }

        this.buildItemRows(location.items);
    }

    private buildItemRows(items: any[]) {
        let itemContainer = document.querySelector(".item-table .rows") as HTMLDivElement;

        for (let item of items) {
            let row = document.createElement("div");
            row.classList.add("row");

            let cell1 = document.createElement("div");
            cell1.classList.add("cell", "item");
            cell1.innerHTML = item.item;

            let cell2 = document.createElement("div");
            cell2.classList.add("cell", "desc");
            cell2.innerHTML = item.description;

            let cell3 = document.createElement("div");
            cell3.classList.add("cell", "qty");
            cell3.innerHTML = item.quantity;

            row.appendChild(cell1);
            row.appendChild(cell2);
            row.appendChild(cell3);

            itemContainer.appendChild(row);
        }
    }

    private validateInputs(): boolean {
        let isValid = true;
        app.common.hideErrorMessage();


        let inputs = document.querySelectorAll(".form-panel input.pix-input") as unknown as HTMLInputElement[];
        for (let elem of inputs) {
            let valid = app.common.validateInput(elem);
            if (!valid)
                return false;
        }

        // custom page validations
        if (this.stateSelect.selectedIndex === 0) {
            app.common.createElementErrorMsg(this.stateSelect, "requiredSelect");
            return false;
        }

        if (this.zip.value.trim().length == 0)  {
            app.common.createElementErrorMsg(this.zip, "required");
            return false;
        }

        if (!app.common.validateZipCode(this.zip)) {
            app.common.createElementErrorMsg(this.zip, "custom", 0, "The Zip code does not appear to be valid");
            return false;
        }


        return isValid;
    }


    private buildPatchItem(name: string, val: string): any {
        let patch = {} as any;
        patch.op = "replace";
        patch.path = "/" + name;
        patch.value = val;

        return patch;
    }

    private async saveLocation() {
        this.createButton.disabled = true;
        this.loadingMessage.style.display = "flex";

        let patchRequest = [];

        if (this.originalData.name != this.name.value) {
            patchRequest.push(this.buildPatchItem("name", this.name.value));
        }

        if (this.originalData.attention != this.attention.value) {
            patchRequest.push(this.buildPatchItem("attention", this.attention.value));
        }

        if (this.originalData.address1 != this.address1.value) {
            patchRequest.push(this.buildPatchItem("address1", this.address1.value));
        }

        if (this.originalData.address2 != this.address2.value) {
            patchRequest.push(this.buildPatchItem("address2", this.address2.value));
        }

        if (this.originalData.city != this.city.value) {
            patchRequest.push(this.buildPatchItem("city", this.city.value));
        }

        if (this.originalData.state != this.stateSelect.selectedOptions[0].value) {
            patchRequest.push(this.buildPatchItem("state", this.stateSelect.value));
        }

        if (this.originalData.zip != this.zip.value) {
            patchRequest.push(this.buildPatchItem("zip", this.zip.value));
        }

        if (this.originalData.phone != this.phone.value) {
            patchRequest.push(this.buildPatchItem("phone", this.phone.value));
        }

        if (this.originalData.specialInstructions != this.specialInstructions.value) {
            patchRequest.push(this.buildPatchItem("specialInstructions", this.specialInstructions.value));
        }


        if (patchRequest.length > 0) {

            const result =
                await axios.patch(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/locations/' + this.data + '/edit', patchRequest)
                    .then((response) => {
                        if (response.status == 204) {
                            app.notifications.Queue({ type: Notifications.Type.Success, text: "Location Updated Successfully" });

                            window.location.href = this.referrer;
                        }
                        else {
                            app.notifications.Show({ type: Notifications.Type.Error, text: "Error Updating Location" });
                            this.createButton.disabled = false;
                            this.loadingMessage.style.display = "none";

                        }
                    })
                    .catch((error) => {
                        app.notifications.Show({ type: Notifications.Type.Error, text: "Error Updating Location" });
                        this.createButton.disabled = false;
                        this.loadingMessage.style.display = "none";

                    });
        }
        else {
            this.createButton.disabled = false;
            this.loadingMessage.style.display = "none";
        }
    }
}


class Replace {

    private data: any;
    private replaceButton: HTMLButtonElement;
    private loadingMessage: HTMLSpanElement;
    private errorMessage: HTMLElement;

    private name: HTMLInputElement;
    private attention: HTMLInputElement;
    private phone: HTMLInputElement;
    private address1: HTMLInputElement;
    private address2: HTMLInputElement;
    private city: HTMLInputElement;
    private stateSelect: HTMLSelectElement;
    private zip: HTMLInputElement;
    private invoiceNumber: HTMLInputElement;
    private specialInstructions: HTMLInputElement;


    private checkboxAll: HTMLInputElement;
    private allInputs: any[];

    private referrer: string;
    private originalData: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        this.loadingMessage = document.querySelector(".loading-message") as HTMLSpanElement;
        this.errorMessage = document.querySelector(".page-messages > .validation-message");
        app.common.setupValidation(this.errorMessage);

        this.replaceButton = document.getElementById("save-button") as HTMLButtonElement;
        this.replaceButton.addEventListener("click", (evt) => {
            if (this.validateInputs()) {
                Swal.fire({
                    title: 'Are you sure you would like to submit this order request?',
                    html: "If you did not receive a previous shipment, please reach out to your account manager to receive a reshipment free of charge.",
                    icon: 'question',
                    showCancelButton: true,
                    confirmButtonColor: '#df8080',
                    cancelButtonColor: '#999',
                    confirmButtonText: 'Yes, submit order'
                }).then(async (result) => {
                    if (result.isConfirmed) {
                        this.createReplacement();
                    } 
                });
            }
        });

        this.name = document.getElementById("name") as HTMLInputElement;
        this.attention = document.getElementById("attention") as HTMLInputElement;
        this.phone = document.getElementById("phone") as HTMLInputElement;
        this.address1 = document.getElementById("address1") as HTMLInputElement;
        this.address2 = document.getElementById("address2") as HTMLInputElement;
        this.city = document.getElementById("city") as HTMLInputElement;
        this.stateSelect = document.getElementById("state") as HTMLSelectElement;
        this.zip = document.getElementById("zip") as HTMLInputElement;
        this.invoiceNumber = document.getElementById("invoiceNumber") as HTMLInputElement;
        this.specialInstructions = document.getElementById("specialInstructions") as HTMLInputElement;

        this.stateSelect.value = this.data.state;

        this.referrer = document.referrer;

        app.blockPageReady = true;
        this.getLocation();

        this.zip.addEventListener("keypress", (evt: KeyboardEvent) => {
            let val = String.fromCharCode(evt.keyCode);
            var regex = /[0-9,-]/;
            if (!regex.test(val)) {
                evt.returnValue = false;
                evt.preventDefault();
            }
        });
    }

    private async getLocation() {
        const location = await axios.get(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/location/' + this.data)
            .then((response) => {
                this.bindLocation(response.data);
            })
            .catch((error) => {
                app.notifications.Show({ type: Notifications.Type.Error, text: "Error Getting Location" });
            })
            .finally(() => {
                document.getElementById("preloader").style.display = "none";
            });
    }


    private bindLocation(data: any) {
        this.originalData = data;

        let location = data;
        this.name.value = location.name;

        if (location.attention) {
            this.attention.value = location.attention;
        }

        if (location.phone) {
            this.phone.value = location.phone;
        }

        this.address1.value = location.address1;

        if (location.address2) {
            this.address2.value = location.address2;
        }

        this.city.value = location.city;
        this.stateSelect.value = location.state;
        this.zip.value = location.zip;

        if (location.invoiceNumber) {
            this.invoiceNumber.value = location.invoiceNumber;
        }

        if (location.specialInstructions) {
            this.specialInstructions.value = location.specialInstructions;
        }

        this.buildItemRows(location.items);
        this.setupRowEvents();
    }


    private buildItemRows(items: any[]) {
        let itemContainer = document.querySelector(".item-table .rows") as HTMLDivElement;

        let i = 0;
        for (let item of items) {
            let row = document.createElement("div");
            row.classList.add("row");
            row.setAttribute("data-idx", i.toString());

            let cell0 = document.createElement("div");
            cell0.classList.add("cell", "ckbox");

            let fe1 = document.createElement("div");
            fe1.classList.add("form-element", "checkBox");

            let pixCB1 = document.createElement("div");
            pixCB1.classList.add("pix-checkbox");

            let cb1 = document.createElement("input");
            cb1.type = "checkbox";
            cb1.id = "checkbox-" + i;

            let lbl1 = document.createElement("label");
            lbl1.htmlFor = "checkbox-" + i;

            pixCB1.appendChild(cb1);
            pixCB1.appendChild(lbl1);

            fe1.appendChild(pixCB1);
            cell0.appendChild(fe1);


            let cell1 = document.createElement("div");
            cell1.classList.add("cell", "item");
            cell1.innerHTML = item.item;

            let cell2 = document.createElement("div");
            cell2.classList.add("cell", "desc");
            cell2.innerHTML = item.description;

            let cell3 = document.createElement("div");
            cell3.classList.add("cell", "qty");
            cell3.innerHTML = item.quantity;

            let cell4 = document.createElement("div");
            cell4.classList.add("cell", "qtyReplace");

            let fe2 = document.createElement("div");
            fe2.classList.add("form-element");

            let ip1 = document.createElement("input");
            ip1.type = "hidden";
            ip1.id = "item-id-" + i;
            ip1.value = item.locationItemId;

            let ip2 = document.createElement("input");
            ip2.classList.add("pix-input", "qtyToReplace");
            ip2.type = "text";
            ip2.id = "qty-input-" + i;
            ip2.value = "0";
            ip2.setAttribute("data-max", item.quantity);
            ip2.maxLength = 2;
            ip2.disabled = true;

            fe2.appendChild(ip1);
            fe2.appendChild(ip2);

            cell4.appendChild(fe2);




            row.appendChild(cell0);
            row.appendChild(cell1);
            row.appendChild(cell2);
            row.appendChild(cell3);
            row.appendChild(cell4);

            itemContainer.appendChild(row);

            i = i + 1;
        }
    }

    private setupRowEvents() {
        let allCheckBoxes = document.querySelectorAll(".item-table .rows input[type='checkbox']") as unknown as HTMLInputElement[];
        this.allInputs = document.querySelectorAll(".item-table .rows input[type='text']") as unknown as HTMLInputElement[];
        this.checkboxAll = document.getElementById("checkbox-header") as HTMLInputElement;

        for (const ck of allCheckBoxes) {
            ck.addEventListener("change", (evt) => {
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

            });
        }


        for (const tb of this.allInputs) {
            tb.addEventListener("keypress", (evt: KeyboardEvent) => {
                let val = String.fromCharCode(evt.keyCode);
                var regex = /[0-9]/;
                if (!regex.test(val)) {
                    evt.returnValue = false;
                    evt.preventDefault();
                }
            });
        }


        this.checkboxAll.addEventListener("change", (evt) => {
            for (var i = 0; i < allCheckBoxes.length; i++) {
                allCheckBoxes[i].checked = this.checkboxAll.checked;

                var evt = document.createEvent("HTMLEvents");
                evt.initEvent("change", false, true);
                allCheckBoxes[i].dispatchEvent(evt);
            }
        });
    }


    private validateInputs(): boolean {
        let isValid = true;
        app.common.hideErrorMessage();

        for (let tb of this.allInputs) {
            tb.classList.remove("invalid");
        }

        let inputs = document.querySelectorAll(".form-panel input.pix-input") as unknown as HTMLInputElement[];
        for (let elem of inputs) {
            let valid = app.common.validateInput(elem);
            if (!valid)
                return false;
        }

        // custom page validations
        if (this.stateSelect.selectedIndex === 0) {
            app.common.createElementErrorMsg(this.stateSelect, "requiredSelect");
            return false;
        }

        if (this.zip.value.trim().length == 0) {
            app.common.createElementErrorMsg(this.zip, "required");
            return false;
        }

        if (!app.common.validateZipCode(this.zip)) {
            app.common.createElementErrorMsg(this.zip, "custom", 0, "The Zip code does not appear to be valid");
            return false;
        }

        isValid = this.validateGridInputs();

        return isValid;
    }


    private validateGridInputs(): boolean {
        let anyFailed = false;

        let count = 0;

        for (let tb of this.allInputs) {
            if (tb.disabled === false) {
                if (tb.value.trim().length <= 0) {
                    tb.classList.add("invalid");
                    app.common.createElementErrorMsg(tb, "custom", 0, "The replacement quantity is required");
                    anyFailed = true;
                }

                if (isNaN(parseInt(tb.value.trim()))) {
                    tb.classList.add("invalid");
                    app.common.createElementErrorMsg(tb, "custom", 0, "The replacement quantity must be a number");
                    return false;
                }

                if (parseInt(tb.value.trim()) > parseInt(tb.getAttribute('data-max'))) {
                    tb.classList.add("invalid");
                    app.common.createElementErrorMsg(tb, "custom", 0, "The replacement quantity may not be greater than the original order quantity");
                    anyFailed = true;
                }

                if (parseInt(tb.value.trim()) <= 0) {
                    tb.classList.add("invalid");
                    app.common.createElementErrorMsg(tb, "custom", 0, "The replacement quantity must be greater than 0");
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



    private buildPatchItem(name: string, val: string): any {
        let patch = {} as any;
        patch.op = "replace";
        patch.path = "/" + name;
        patch.value = val;

        return patch;
    }


    private async createReplacement() {
        this.replaceButton.disabled = true;
        this.loadingMessage.style.display = "flex";

        let repRequest = {} as any;

        let patchRequest = [];

        if (this.originalData.name != this.name.value) {
            patchRequest.push(this.buildPatchItem("name", this.name.value));
        }

        if (this.originalData.attention != this.attention.value) {
            patchRequest.push(this.buildPatchItem("attention", this.attention.value));
        }

        if (this.originalData.address1 != this.address1.value) {
            patchRequest.push(this.buildPatchItem("address1", this.address1.value));
        }

        if (this.originalData.address2 != this.address2.value) {
            patchRequest.push(this.buildPatchItem("address2", this.address2.value));
        }

        if (this.originalData.city != this.city.value) {
            patchRequest.push(this.buildPatchItem("city", this.city.value));
        }

        if (this.originalData.state != this.stateSelect.selectedOptions[0].value) {
            patchRequest.push(this.buildPatchItem("state", this.stateSelect.value));
        }

        if (this.originalData.zip != this.zip.value) {
            patchRequest.push(this.buildPatchItem("zip", this.zip.value));
        }

        if (this.originalData.phone != this.phone.value) {
            patchRequest.push(this.buildPatchItem("phone", this.phone.value));
        }

        if (this.originalData.specialInstructions != this.specialInstructions.value) {
            patchRequest.push(this.buildPatchItem("specialInstructions", this.specialInstructions.value));
        }


        repRequest.editPatch = patchRequest;
        repRequest.items = [];

        for (let tb of this.allInputs) {
            if (tb.disabled === false) {
                let idx = tb.id.replace("qty-input-", "");
                let itemId = document.getElementById("item-id-" + idx) as HTMLInputElement;

                let item = {} as any;

                item.ItemId = itemId.value;
                item.Quantity = tb.value;

                repRequest.items.push(item);
            }
        }



        if (repRequest.items.length > 0) {

            const result =
                await axios.post(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/locations/' + this.data + '/replace', repRequest)
                    .then((response) => {
                        if (response.status == 204) {
                            app.notifications.Queue({ type: Notifications.Type.Success, text: "Replacement Order Created" });

                            window.location.href = this.referrer;
                        }
                        else {
                            app.notifications.Show({ type: Notifications.Type.Error, text: "Error Creating Replacement" });
                            this.replaceButton.disabled = false;
                            this.loadingMessage.style.display = "none";

                        }
                    })
                    .catch((error) => {
                        app.notifications.Show({ type: Notifications.Type.Error, text: "Error Creating Replacement" });
                        this.replaceButton.disabled = false;
                        this.loadingMessage.style.display = "none";

                    });
        }
        else {
            this.replaceButton.disabled = false;
            this.loadingMessage.style.display = "none";
        }
    }
}
