
class ShipmentsSearch {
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
                headerName: "Name",
                field: "name",
                width: 300
            },
            {
                headerName: "Last Run",
                field: "lastRunDate",
                suppressMenu: true,
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit', hour: '2-digit', minute: '2-digit', second: '2-digit' }).replace(',', '') : '';
                },
                suppressSizeToFit: true,
                width: 160
            },
            {
                headerName: "Homepage",
                field: "showOnHomepage",
                suppressSizeToFit: true,
                suppressMenu: true,
                width: 100,
                cellStyle: { 'text-align': 'center' },
                cellRenderer: function (params) {
                    if (params.value === true) {
                        return '<svg class="table-icon green"><use xlink:href="/images/icons.svg#check"></use></svg>'
                    }
                    else {
                        return null;
                    }
                }
            },
            {
                headerName: "Email Sent",
                field: "emailSent",
                suppressSizeToFit: true,
                suppressMenu: true,
                width: 100,
                cellStyle: { 'text-align': 'center' },
                cellRenderer: function (params) {
                    if (params.value === true) {
                        return '<svg class="table-icon orange"><use xlink:href="/images/icons.svg#envelope"></use></svg>'
                    }
                    else {
                        return null;
                    }
                }
            },
            {
                headerName: "Email Template",
                field: "emailTemplate",
                suppressSizeToFit: true,
                suppressMenu: true,
                width: 120,
                cellStyle: { 'text-align': 'center' },
                cellRenderer: (params) => {
                    var btn = document.createElement('button');
                    btn.dataset.id = params.data.shipmentId;
                    btn.classList.add("icon-button");
                    btn.innerHTML = '<div><span><svg class="table-icon grey"><use xlink:href="/images/icons.svg#envelope"></use></svg></span><span class="text">Manage</span></div>';
                    btn.addEventListener('click', (evt) => {
                        let button = evt.currentTarget as HTMLButtonElement;

                        let id = button.dataset.id;

                        this.manageEmail(id);
                    });

                    return btn;
                }
            },
            {
                headerName: "Item Groups",
                field: "itemGroupCount",
                suppressMenu: true,
                suppressSizeToFit: true,
                width: 100,
                cellStyle: { 'text-align': 'center' }
            },
            {
                headerName: "Items",
                field: "itemCount",
                suppressMenu: true,
                suppressSizeToFit: true,
                width: 100,
                cellStyle: { 'text-align': 'center' }
            },
            {
                headerName: "Send To Queue",
                field: "queue",
                suppressSizeToFit: true,
                suppressMenu: true,
                width: 140,
                cellStyle: { 'text-align': 'center' },
                cellRenderer: (params) => {
                    var btn = document.createElement('button');
                    btn.dataset.id = params.data.shipmentId;
                    btn.dataset.name = params.data.name;
                    btn.classList.add("icon-button");
                    btn.innerHTML = '<div><span><svg class="table-icon"><use xlink:href="/images/icons.svg#share-square"></use></svg></span><span class="text">Push</span></div>';
                    btn.addEventListener('click', (evt) => {
                        let button = evt.currentTarget as HTMLButtonElement;

                        let id = button.dataset.id;
                        let name = button.dataset.name;
                        this.promptUser(id, name);
                    });

                    return btn;
                }
            },
        ];

        this.gridOptions = app.common.GetDefaultGridOptions();
        this.gridOptions.columnDefs = columnDefs;

        new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.onRowDoubleClicked = (row) => {
            window.location.href = "/shipments/" + row.data.shipmentId + "/edit";
        };

        this.gridOptions.onRowClicked = (row) => {
            if (row.event.ctrlKey) {
                window.open("/shipments/" + row.data.shipmentId + "/edit", "_blank");
            }
        }


        if (app.data.routing.action === "index") {
            this.gridOptions.api.setRowData(this.data);
        }

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            width: 600,
            placeholder: "Find by Name...",
            minInput: 2
        });

        this.searchInput.onReset((evt) => {
            this.gridOptions.api.setRowData(this.data);
        });

        this.searchInput.onSearchRequested(async event => {
            this.searchInput.Spin(true);

            const shipments = await axios.post(app.data.config.apiUrl + 'shipments/search', {
                query: event.search
            });

            this.gridOptions.api.setRowData(shipments.data);

            this.searchInput.Spin(false);
        });
    }


    private manageEmail(shipmentId: string) {
        window.location.href = "/shipments/" + shipmentId + "/email";
    }

    private promptUser(shipmentId: string, shipmentName: string): void {

        let confirm = new Modals.ConfirmModal({
            heading: "Are you sure?",
            message: "This will move all active orders that match this shipment's items to the Shipping Queue.",
            okButtonMessage: "Yes, send to queue",
            showClose: false
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {

                let item = {
                    id: shipmentId
                };

                const result = await axios.post(app.data.config.apiUrl + "shipments/move-to-queue/", item)
                                            .then((response) => {
                                                if (response.status == 200) {
                                                    app.notifications.Show({ type: Notifications.Type.Success, text: "Shipment added to queue" });
                                                }
                                                else {
                                                    console.log("bad request");
                                                }
                                            })
                                            .catch((error) => {
                                                console.log("error");
                                            });

                confirm.destroy();

                this.gridOptions.api.setRowData([]);
                const items = await axios.get(app.data.config.apiUrl + 'shipments');
                this.gridOptions.api.setRowData(items.data);
            }
        });

        confirm.ShowConfirm("Shipment", shipmentName, "Creating orders...");
    }
}


class ShipmentDetail {
    private data: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        //this.common.raiseDirtyEvent();
    }
}


class ShipmentEdit {
    private data: any;

    private select: HTMLSelectElement;
    private selectGroups: HTMLSelectElement;

    private multiSelect: any;
    private multiSelectGroups: any;

    private itemsInput: HTMLInputElement;
    private itemGroupsInput: HTMLInputElement;
    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        app.common.editors.Enable();
        app.common.SaveEventCallback = () => this.save();

        app.common.EnableGlobalHandling("Shipment", "shipmentId", "name", "shipments");
        app.common.HandleDeletions();
        app.common.HandleAdditions();
        app.common.HandleEdits();

        this.select = document.getElementById("itemsSelect") as HTMLSelectElement;
        this.selectGroups = document.getElementById("itemGroupsSelect") as HTMLSelectElement;

        this.itemsInput = document.getElementById("itemIDs") as HTMLInputElement;
        this.itemGroupsInput = document.getElementById("itemGroupIDs") as HTMLInputElement;

        if (typeof this.data.itemIDs !== 'undefined') {
            let items = this.data.itemIDs.split("|");

            for (let i = 0; i < this.select.options.length; i++) {
                let opt = this.select.options[i] as HTMLOptionElement;

                for (let z = 0; z < items.length; z++) {
                    if (items[z] === opt.value) {
                        opt.selected = true;
                        break;
                    }
                }
            }
        }

        if (typeof this.data.itemGroupIDs !== 'undefined') {
            let itemGroups = this.data.itemGroupIDs.split("|");

            for (let i = 0; i < this.selectGroups.options.length; i++) {
                let opt = this.selectGroups.options[i] as HTMLOptionElement;

                for (let z = 0; z < itemGroups.length; z++) {
                    if (itemGroups[z] === opt.value) {
                        opt.selected = true;
                        break;
                    }
                }
            }
        }


        this.multiSelect = multi(this.select, {
            enable_search: true,
            non_selected_header: "Available Items",
            selected_header: "Selected Items"
        });

        this.multiSelectGroups = multi(this.selectGroups, {
            enable_search: true,
            non_selected_header: "Available Item Groups",
            selected_header: "Selected Item Groups"
        });


        this.select.addEventListener("change", (evt) => {
            let selectedItems = [...this.select.options].filter(option => option.selected).map(o => o.value).join("|");
            this.itemsInput.value = selectedItems;
            this.itemsInput.dispatchEvent(new Event('input', { bubbles: true }))
        });

        this.selectGroups.addEventListener("change", (evt) => {
            let selectedItemGroups = [...this.selectGroups.options].filter(option => option.selected).map(o => o.value).join("|");
            this.itemGroupsInput.value = selectedItemGroups;
            this.itemGroupsInput.dispatchEvent(new Event('input', { bubbles: true }))
        });

    }

    private async save(): Promise<void> {
        const refreshCache = await axios.get(app.data.config.baseUrl + 'update-cache/shipments');
    }
}


class ShipmentEmail {
    private data: any;
    private quill: any;
    private Delta: any;

    private previewButton: HTMLButtonElement;
    private sendButton: HTMLButtonElement;
    private exportEmailResultsButton: HTMLButtonElement;

    private change: any;
    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        app.common.SaveEventCallback = () => this.save();

        this.previewButton = document.getElementById("preview-button") as HTMLButtonElement;
        this.sendButton = document.getElementById("send-button") as HTMLButtonElement;
        this.exportEmailResultsButton = document.getElementById("export-email-results-button") as HTMLButtonElement;

        this.buildControls();

        this.Delta = Quill.import('delta');
        let SizeStyle = Quill.import('attributors/style/size');
        let ColorClass = Quill.import('attributors/class/color');

        Quill.register("modules/htmlEditButton", htmlEditButton);
        Quill.register(SizeStyle, true);
        Quill.register(ColorClass, true);

        this.quill = new Quill('#editor', {
            modules: {
                toolbar: '#toolbar-container',
                htmlEditButton: {}
            },
            placeholder: 'Compose your email here...',
            theme: 'snow'  // or 'bubble'
        });

        this.change = new this.Delta();
        this.quill.on('text-change', (delta) => {

            app.common.HideButton("goback");
            app.common.ShowButton("cancel");

            app.common.RaiseDirtyEvent();
            this.change = this.change.compose(delta);
        });

        this.previewButton.addEventListener("click", (evt) => {
            let form = document.getElementsByName("previewForm")[0] as HTMLFormElement;
            let data = document.getElementById("previewHTML") as HTMLInputElement;
            data.value = this.quill.root.innerHTML;
            form.submit();
        });

        this.sendButton.addEventListener("click", (evt) => {
            if (this.change.length() > 0) {
                alert("You have unsaved changes.  Please save your template or cancel the changes before sending the email.")
            }
            else {
                this.promptUser(this.data.shipmentId, this.data.name);

            }
        });

        if (this.exportEmailResultsButton) {
            this.exportEmailResultsButton.addEventListener('click', (evt) => {
                document.body.style.cursor = "wait";

                this.exportEmailResultsButton.disabled = true;
                this.onExportEmailResultsButtonClicked();
            });
        }
    }

    private async save(): Promise<void> {
        app.common.messages.Hide("errors");

        let patch = [];
        let op = {} as any;
        op.op = "replace";
        op.path = "/emailTemplate";
        op.value = this.quill.root.innerHTML;

        patch.push(op);


        const result =
            await axios.patch(app.data.config.apiUrl + "shipments/" + this.data.shipmentId, patch)
                .then((response) => {
                    if (response.status === 204) {
                        let message = "Shipment Email Template successfully UPDATED";
                        app.notifications.Show({ type: Notifications.Type.Success, text: message });

                        this.saveSuccess();
                        this.change = new this.Delta();
                    }
                    else {
                        app.notifications.Show({ type: Notifications.Type.Error, text: "Error saving email template" });
                    }
                })
                .catch((error) => {
                    console.log("error");
                });
    }


    private async saveSuccess(): Promise<void> {
        this.buildControls();
    }

    private buildControls() {
        app.common.ResetDirtyState();
        app.common.OverrideButton("edit");
        app.common.OverrideButton("save");
        app.common.OverrideButton("cancel");
        app.common.HideButton("cancel");
    }



    private promptUser(shipmentId: string, shipmentName: string): void {

        let confirm = new Modals.ConfirmModal({
            heading: "Are you sure?",
            message: "This will send an email to all customers for this shipment.",
            okButtonMessage: "Yes, send email",
            showClose: false
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {

                let item = {
                    id: shipmentId
                };

                const result = await axios.post(app.data.config.apiUrl + "shipments/send-email/", item)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Shipment email requested" });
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

        confirm.ShowConfirm("Shipment Email", shipmentName, "Sending emails...");
    }

    private async onExportEmailResultsButtonClicked() {
        Utilities.SaveDownload(
            app.data.config.apiUrl + 'exports/shipments/' + this.data.shipmentId + "/email-results",
            "ShipmentEmailResults" + this.data.shipmentId + ".csv");

        document.body.style.cursor = "default";

        this.exportEmailResultsButton.disabled = false;
    }
}



class ShipmentQueue {
    private data: any;
    private gridOptions: any;

    private createButton: HTMLButtonElement;
    private deleteButton: HTMLButtonElement;
    private exportButton: HTMLButtonElement;
    private excludeButton: HTMLButtonElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        this.createButton = document.getElementById("create-orders-button") as HTMLButtonElement;
        this.deleteButton = document.getElementById("delete-queue-button") as HTMLButtonElement;
        this.exportButton = document.getElementById("export-queue-button") as HTMLButtonElement;
        this.excludeButton = document.getElementById("exclude-button") as HTMLButtonElement;

        let columnDefs = [
            {
                headerName: 'Location ID',
                field: 'locationId',
                headerCheckboxSelection: true,
                headerCheckboxSelectionFilteredOnly: true,
                checkboxSelection: true,
                suppressSizeToFit: true,
                width: 120
            },
            {
                headerName: "Expires",
                field: "locationEndDate",
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                },
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Shipment",
                field: "shipmentName"
            },
            {
                headerName: "Item",
                field: "item",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Invoice #",
                field: "invoice",
                suppressSizeToFit: true,
                width: 100
            },
            //{
            //    headerName: "Status",
            //    field: "status"
            //},
            {
                headerName: "Customer",
                field: "customerName"
            },
            {
                headerName: "Name",
                field: "name"
            },
            {
                headerName: "Attention",
                field: "attention"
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
                width: 60
            },
            {
                headerName: "Zip",
                field: "zip",
                suppressSizeToFit: true,
                width: 60
            },
            {
                headerName: "Verified",
                field: "isVerified",
                suppressSizeToFit: true,
                width: 90,
                cellStyle: { 'text-align': 'center' },
                cellRenderer: function (params) {
                    if (params.value === true) {
                        return '<svg class="table-icon green"><use xlink:href="/images/icons.svg#check"></use></svg>';
                    }
                    else {
                        return null;
                    }
                }
            },
            {
                headerName: "Expired",
                field: "isExpired",
                filter: true,
                hide: true,
                lockVisible: true,

            },
            {
                headerName: "Email",
                field: "email",
                suppressSizeToFit: true,
                width: 100
            },
        ];
        this.gridOptions = app.common.GetDefaultGridOptions();
        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.suppressRowClickSelection = true;
        this.gridOptions.rowSelection = 'multiple';
        this.gridOptions.rowDeselection = true;
        this.gridOptions.onSelectionChanged = () => { this.onSelectionChanged(); }

        let today = new Date();
        this.gridOptions.getRowClass = (params) => {
            if (params.data.isExpired) {
                return 'expired-record';
            }

            if (params.data.isOnHold) {
                return 'on-hold-record';
            }
        };


        new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);


        //this.gridOptions.api.setRowData(this.data);

        let rad = document.getElementsByName("statusToggle");
        let prevFilterValue = 0;

        for (let i = 0; i < rad.length; i++) {
            rad[i].addEventListener('change', (evt) => {
                let target = evt.target as HTMLInputElement;

                if (+target.value !== prevFilterValue) {
                    prevFilterValue = +target.value;
                    console.log(+target.value);

                    if (+target.value === 1) {
                        this.currentStatusRecords();
                    }
                    else if (+target.value === 2) {
                        this.expiredStatusRecords();
                    }
                    else {
                        this.clearStatusFilter();
                    }
                }
            });
        };

        app.common.HideButton("goback");


        this.deleteButton.addEventListener('click', (evt) => {
            this.onDeleteClicked();
        });

        this.createButton.addEventListener('click', (evt) => {
            this.onCreateClicked();
        });

        this.exportButton.addEventListener('click', (evt) => {
            this.onExportClicked();
        });

        let quickFilter = document.getElementById("quick-filter-input") as HTMLInputElement;
        quickFilter.addEventListener("input", (evt) => {
            let tb = evt.target as HTMLInputElement;

            this.gridOptions.api.setQuickFilter(tb.value);
        });

        this.excludeButton.addEventListener('click', (evt) => {
            this.onExcludeClicked();
        });

        this.loadData();
    }

    private async loadData() {
        this.gridOptions.api.showLoadingOverlay();
        const items = await axios.get(app.data.config.apiUrl + 'shipments/queue');
        this.gridOptions.api.setRowData(items.data);
    }

    private onExportClicked() {
        let form = document.getElementsByName("exportform")[0] as HTMLFormElement;
        form.action = app.data.config.apiUrl + "exports/shipment-queue/";
        form.submit();
    }

    private async onExcludeClicked() {
        let excludeFilter = document.getElementById("exclude-input") as HTMLInputElement;

        this.gridOptions.api.showLoadingOverlay();
        const items = await axios.get(app.data.config.apiUrl + 'shipments/queue?exclude=' + excludeFilter.value);
        this.gridOptions.api.setRowData(items.data);
    }


    private onDeleteClicked() {
        let confirm = new Modals.ConfirmModal({
            heading: "Are you sure?",
            message: "This will remove all selected orders from the shipping queue",
            okButtonMessage: "Yes, delete orders",
            showClose: false
        });

        let selectedRows = this.gridOptions.api.getSelectedRows();

        let idArray = [];

        selectedRows.forEach(function (selectedRow, index) {
            let item = {
                id: selectedRow.shipmentQueueId
            };

            idArray.push(item);
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {
                const result = await axios.post(app.data.config.apiUrl + "shipments/queue/delete", idArray)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Records deleted from queue" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();

                this.gridOptions.api.setRowData([]);
                this.resetButtons();

                const items = await axios.get(app.data.config.apiUrl + 'shipments/queue');
                this.gridOptions.api.setRowData(items.data);
            }
        });

        confirm.ShowConfirm("# of Items", selectedRows.length, "Deleting orders from queue...");
    }

    private onCreateClicked() {
        let confirm = new Modals.ConfirmModal({
            heading: "Are you sure?",
            message: "This will create new shipping orders and remove the selected items from the queue",
            okButtonMessage: "Yes, create orders",
            showClose: false
        });

        let selectedRows = this.gridOptions.api.getSelectedRows();
        let queuedItems = [];

        selectedRows.forEach(function (selectedRow, index) {
            let item = {
                shipmentQueueId: selectedRow.shipmentQueueId,
                locationId: selectedRow.locationId,
                item: selectedRow.item,
                quantity: selectedRow.quantity,
                description: selectedRow.description,
                shipmentName: selectedRow.shipmentName,
                complianceCode: selectedRow.complianceCode
            };

            queuedItems.push(item);
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {
                const result = await axios.post(app.data.config.apiUrl + "shipments/queue/create", queuedItems)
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
                        console.log(error);
                    });

                confirm.destroy();

                this.gridOptions.api.setRowData([]);
                this.resetButtons();

                const items = await axios.get(app.data.config.apiUrl + 'shipments/queue');
                this.gridOptions.api.setRowData(items.data);
            }
        });

        confirm.ShowConfirm("# of Items", selectedRows.length, "Creating orders, please wait...");
    }


    private onSelectionChanged() {
        this.resetButtons();
    }

    private resetButtons() {
        var selectedRows = this.gridOptions.api.getSelectedRows();

        if (selectedRows.length === 0) {
            this.createButton.disabled = true;
            this.deleteButton.disabled = true;
        }
        else {
            this.createButton.disabled = false;
            this.deleteButton.disabled = false;
        }
    }

    private currentStatusRecords() {
        let fc = this.gridOptions.api.getFilterInstance("isExpired");
        fc.selectNothing();
        fc.selectValue("false");
        fc.applyModel;
        this.gridOptions.api.onFilterChanged();
    }

    private expiredStatusRecords() {
        let fc = this.gridOptions.api.getFilterInstance("isExpired");
        fc.selectNothing();
        fc.selectValue("true");
        fc.applyModel;
        this.gridOptions.api.onFilterChanged();
    }

    private clearStatusFilter() {
        let fc = this.gridOptions.api.getFilterInstance("isExpired");
        fc.setModel(null);
        this.gridOptions.api.onFilterChanged();
    }
}



class PrintCounts {
    private data: any;
    private customerSelect: HTMLSelectElement;
    private shipmentSelect: HTMLSelectElement;
    private itemSelect: HTMLSelectElement;
    private itemGroupSelect: HTMLSelectElement;

    private printButton: HTMLButtonElement;
    private exportButton: HTMLButtonElement;

    private gridOptions: any;
    private columnDefsPrint: any;

    private gridPlaceholder: HTMLDivElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        this.customerSelect = document.getElementById("customerId") as HTMLSelectElement;
        this.shipmentSelect = document.getElementById("shipmentId") as HTMLSelectElement;
        this.itemSelect = document.getElementById("itemId") as HTMLSelectElement;
        this.itemGroupSelect = document.getElementById("itemGroupId") as HTMLSelectElement;

        this.printButton = document.getElementById("print-count-button") as HTMLButtonElement;
        this.exportButton = document.getElementById("export-button") as HTMLButtonElement;

        this.customerSelect.setAttribute("value", "");
        this.customerSelect.setAttribute("data-old-value", "");

        this.shipmentSelect.setAttribute("value", "");
        this.shipmentSelect.setAttribute("data-old-value", "");

        this.itemSelect.setAttribute("value", "");
        this.itemSelect.setAttribute("data-old-value", "");

        this.itemGroupSelect.setAttribute("value", "");
        this.itemGroupSelect.setAttribute("data-old-value", "");

        let select = new SlimSelect({
            select: this.customerSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });


        let select2 = new SlimSelect({
            select: this.shipmentSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        let select3 = new SlimSelect({
            select: this.itemGroupSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        let select4 = new SlimSelect({
            select: this.itemSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        this.customerSelect.addEventListener('change', (evt) => {
            if (this.customerSelect.value === "") {
                this.printButton.disabled = true;
                this.gridPlaceholder.style.display = "none";
            }
            else {
                select2.set("");
                select3.set("");
                select4.set("");

                this.printButton.disabled = false;
            }

            this.exportButton.disabled = true;

        });

        this.shipmentSelect.addEventListener('change', (evt) => {
            if (this.shipmentSelect.value === "") {
                this.printButton.disabled = true;
                this.gridPlaceholder.style.display = "none";
            }
            else {
                select.set("");
                select3.set("");
                select4.set("");

                this.printButton.disabled = false;
            }
            this.exportButton.disabled = true;
        });


        this.itemGroupSelect.addEventListener('change', (evt) => {
            if (this.itemGroupSelect.value === "") {
                this.printButton.disabled = true;
                this.gridPlaceholder.style.display = "none";
            }
            else {
                select.set("");
                select2.set("");
                select4.set("");

                this.printButton.disabled = false;
            }
            this.exportButton.disabled = true;
        });

        this.itemSelect.addEventListener('change', (evt) => {
            if (this.itemSelect.value === "") {
                this.printButton.disabled = true;
                this.gridPlaceholder.style.display = "none";
            }
            else {
                select.set("");
                select2.set("");
                select3.set("");

                this.printButton.disabled = false;
            }
            this.exportButton.disabled = true;
        });


        this.printButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.printButton.disabled = true;
            this.exportButton.disabled = true;

            this.getPrintCounts();
        });

        this.exportButton.addEventListener('click', (evt) => {
            document.body.style.cursor = "wait";

            this.exportButton.disabled = true;
            this.getExport();
        });

        app.common.HideButton("goback");


        //setup results table
        this.columnDefsPrint = [
            {
                headerName: "Item",
                field: "item",
                suppressSizeToFit: true,
                width: 200,
            },
            {
                headerName: "Custom Code",
                field: "description"
            },
            {
                headerName: "Quantity",
                field: "quantity",
                suppressSizeToFit: true,
                width: 150
            }
        ];


        this.gridOptions = app.common.GetDefaultGridOptions();
        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);
        this.gridPlaceholder = document.querySelector(".grid-placeholder")
    }


    private async getPrintCounts() {
        this.gridPlaceholder.style.display = "flex";

        this.gridOptions.api.setRowData([]);
        this.gridOptions.api.showLoadingOverlay()

        this.gridOptions.api.setColumnDefs(this.columnDefsPrint);

        let vals = this.getSelectedType();

        const counts = await axios.post(app.data.config.apiUrl + 'shipments/print-counts', {
            type: vals.selectedType,
            id: vals.selectedId
        });

        this.gridOptions.api.setRowData(counts.data);

        this.printButton.disabled = false;
        this.exportButton.disabled = false;
    }


    private async getExport() {

        let vals = this.getSelectedType();

        Utilities.SaveDownload(app.data.config.apiUrl + 'exports/print-counts/' + vals.selectedType + "/" + vals.selectedId, "PrintCount.csv");

        document.body.style.cursor = "default";

        this.printButton.disabled = false;
        this.exportButton.disabled = false;
    }

    private getSelectedType(): any {

        let selectedType = 0;
        let selectedId = "";

        if (this.customerSelect.value !== "") {
            selectedType = 0;
            selectedId = this.customerSelect.value;
        }
        else if (this.shipmentSelect.value !== "") {
            selectedType = 1;
            selectedId = this.shipmentSelect.value;
        }
        else if (this.itemGroupSelect.value !== "") {
            selectedType = 2;
            selectedId = this.itemGroupSelect.value;
        }
        else if (this.itemSelect.value !== "") {
            selectedType = 3;
            selectedId = this.itemSelect.value;
        }

        return {
            selectedType: selectedType,
            selectedId: selectedId
        }
    }
}



class EmailLists {
    private data: any;
    private customerSelect: HTMLSelectElement;
    private shipmentSelect: HTMLSelectElement;
    private itemSelect: HTMLSelectElement;
    private itemGroupSelect: HTMLSelectElement;

    private emailButton: HTMLButtonElement;
    private exportButton: HTMLButtonElement;

    private gridOptions: any;
    private columnDefsEmail: any;

    private gridPlaceholder: HTMLDivElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        this.customerSelect = document.getElementById("customerId") as HTMLSelectElement;
        this.shipmentSelect = document.getElementById("shipmentId") as HTMLSelectElement;
        this.itemSelect = document.getElementById("itemId") as HTMLSelectElement;
        this.itemGroupSelect = document.getElementById("itemGroupId") as HTMLSelectElement;

        this.emailButton = document.getElementById("email-list-button") as HTMLButtonElement;
        this.exportButton = document.getElementById("export-button") as HTMLButtonElement;

        this.customerSelect.setAttribute("value", "");
        this.customerSelect.setAttribute("data-old-value", "");

        this.shipmentSelect.setAttribute("value", "");
        this.shipmentSelect.setAttribute("data-old-value", "");

        this.itemSelect.setAttribute("value", "");
        this.itemSelect.setAttribute("data-old-value", "");

        this.itemGroupSelect.setAttribute("value", "");
        this.itemGroupSelect.setAttribute("data-old-value", "");

        let select = new SlimSelect({
            select: this.customerSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });


        let select2 = new SlimSelect({
            select: this.shipmentSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        let select3 = new SlimSelect({
            select: this.itemGroupSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        let select4 = new SlimSelect({
            select: this.itemSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        this.customerSelect.addEventListener('change', (evt) => {
            if (this.customerSelect.value === "") {
                this.emailButton.disabled = true;
                this.gridPlaceholder.style.display = "none";
            }
            else {
                select2.set("");
                select3.set("");
                select4.set("");

                this.emailButton.disabled = false;
            }

            this.exportButton.disabled = true;

        });

        this.shipmentSelect.addEventListener('change', (evt) => {
            if (this.shipmentSelect.value === "") {
                this.emailButton.disabled = true;
                this.gridPlaceholder.style.display = "none";
            }
            else {
                select.set("");
                select3.set("");
                select4.set("");

                this.emailButton.disabled = false;
            }
            this.exportButton.disabled = true;
        });


        this.itemGroupSelect.addEventListener('change', (evt) => {
            if (this.itemGroupSelect.value === "") {
                this.emailButton.disabled = true;
                this.gridPlaceholder.style.display = "none";
            }
            else {
                select.set("");
                select2.set("");
                select4.set("");

                this.emailButton.disabled = false;
            }
            this.exportButton.disabled = true;
        });

        this.itemSelect.addEventListener('change', (evt) => {
            if (this.itemSelect.value === "") {
                this.emailButton.disabled = true;
                this.gridPlaceholder.style.display = "none";
            }
            else {
                select.set("");
                select2.set("");
                select3.set("");

                this.emailButton.disabled = false;
            }
            this.exportButton.disabled = true;
        });


        this.emailButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.emailButton.disabled = true;
            this.exportButton.disabled = true;

            this.getEmailLists();
        });

        this.exportButton.addEventListener('click', (evt) => {
            document.body.style.cursor = "wait";

            this.exportButton.disabled = true;
            this.getExport();
        });

        app.common.HideButton("goback");


        //setup results table

        this.columnDefsEmail = [
            {
                headerName: "Name",
                field: "name",
                suppressSizeToFit: true,
                width: 200,
            },
            {
                headerName: "Email",
                field: "email"
            }
        ];

        this.gridOptions = app.common.GetDefaultGridOptions();
        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);
        this.gridPlaceholder = document.querySelector(".grid-placeholder")
    }


    private async getEmailLists() {
        this.gridPlaceholder.style.display = "flex";

        this.gridOptions.api.setRowData([]);
        this.gridOptions.api.showLoadingOverlay()

        this.gridOptions.api.setColumnDefs(this.columnDefsEmail);

        let vals = this.getSelectedType();

        const counts = await axios.post(app.data.config.apiUrl + 'shipments/email-lists', {
            type: vals.selectedType,
            id: vals.selectedId
        });

        this.gridOptions.api.setRowData(counts.data);

        this.emailButton.disabled = false;
        this.exportButton.disabled = false;
    }



    private async getExport() {

        let vals = this.getSelectedType();

        Utilities.SaveDownload(app.data.config.apiUrl + 'exports/email-lists/' + vals.selectedType + "/" + vals.selectedId, "EmailList.csv");

        document.body.style.cursor = "default";

        this.emailButton.disabled = false;
        this.exportButton.disabled = false;
    }

    private getSelectedType(): any {

        let selectedType = 0;
        let selectedId = "";

        if (this.customerSelect.value !== "") {
            selectedType = 0;
            selectedId = this.customerSelect.value;
        }
        else if (this.shipmentSelect.value !== "") {
            selectedType = 1;
            selectedId = this.shipmentSelect.value;
        }
        else if (this.itemGroupSelect.value !== "") {
            selectedType = 2;
            selectedId = this.itemGroupSelect.value;
        }
        else if (this.itemSelect.value !== "") {
            selectedType = 3;
            selectedId = this.itemSelect.value;
        }

        return {
            selectedType: selectedType,
            selectedId: selectedId
        }
    }
}




class Returns {
    private data: any;
    private gridOptions: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {

        let columnDefs = [
            {
                headerName: "Order Number",
                field: "orderNumber",
                suppressSizeToFit: true,
                width: 100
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
                headerName: "Customer",
                field: "company"
            },
            {
                headerName: "Email",
                field: "email"
            },
            {
                headerName: "Status Date",
                field: "statusDate",
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                },
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Status",
                field: "status",
            },
            {
                headerName: "Processed",
                field: "isProcessed",
                suppressSizeToFit: true,
                width: 90,
                cellStyle: { 'text-align': 'center' },
                cellRenderer: function (params) {
                    if (params.value === true) {
                        return '<svg class="table-icon green"><use xlink:href="/images/icons.svg#check"></use></svg>';
                    }
                    else {
                        return null;
                    }
                }
            },
            {
                headerName: "Expired",
                field: "isExpired",
                filter: true,
                hide: true,
                lockVisible: true,

            },
        ];

        this.gridOptions = app.common.GetDefaultGridOptions();
        this.gridOptions.columnDefs = columnDefs;

        let today = new Date();

        new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        app.common.HideButton("goback");

        //let quickFilter = document.getElementById("quick-filter-input") as HTMLInputElement;
        //quickFilter.addEventListener("input", (evt) => {
        //    let tb = evt.target as HTMLInputElement;

        //    this.gridOptions.api.setQuickFilter(tb.value);
        //});


        this.loadData();
    }

    private async loadData() {
        this.gridOptions.api.showLoadingOverlay();
        const items = await axios.get(app.data.config.apiUrl + 'shipments/returns');
        this.gridOptions.api.setRowData(items.data);
    }

}