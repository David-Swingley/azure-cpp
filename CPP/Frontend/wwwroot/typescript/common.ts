class Common {

    grid: GridSetup;
    private errorMessage: HTMLElement;
    private lastErrorElement: HTMLElement;

    constructor() {
        this.init();
    }

    private init() {
        this.grid = new GridSetup();
    }



    public setupValidation(errorElem) {
        this.errorMessage = errorElem;
    }

    public validateZipCode(elem: HTMLInputElement): boolean {
        var zipCodePattern = /^(\d{5}(-\d{4})?)|([A-Za-z]\d[A-Za-z]\s?\d[A-Za-z]\d)$/;
        return zipCodePattern.test(elem.value);
    }

    public validateInput(elem: HTMLInputElement | HTMLSelectElement): boolean {
        if (elem.getAttribute("required") === "") {
            if (elem.value.trim().length <= 0) {
                this.createElementErrorMsg(elem, "required");
                return false;
            }
        }

        if (elem.getAttribute("maxlength") != null) {
            let len = parseInt(elem.getAttribute("maxlength"));
            if (elem.value.length > len) {
                this.createElementErrorMsg(elem, "maxlength", len);
                return false;
            }
        }

        if (elem.getAttribute("minlength") != null) {
            let len = parseInt(elem.getAttribute("minlength"));
            if (elem.value.length < len) {
                this.createElementErrorMsg(elem, "minlength", len);
                return false;
            }
        }

        if (elem.getAttribute("type") === "email" && elem.value.trim().length > 0) {
            let re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            if (!re.test(elem.value)) {
                this.createElementErrorMsg(elem, "email");
                return false;
            }
        }

        return true;
    }

    
    public createElementErrorMsg(elem: HTMLInputElement | HTMLSelectElement, errorType: string, num?: number, customMessage?: string): void {
        elem.classList.add("invalid");
        this.lastErrorElement = elem;

        let name = elem.name;
        let desc = "";

        if (elem.getAttribute("data-display-name") != null) {
            name = elem.getAttribute("data-display-name");
        }

        switch (errorType) {
            case "required":
                desc = "The " + name + " field is required and cannot be empty";
                break;

            case "requiredSelect":
                desc = "You must select a value for the " + name + " field.";
                break;

            case "email":
                desc = "The " + name + " field must be a valid email address format";
                break;

            case "maxlength":
                desc = "The " + name + " field cannot be longer than " + num + " characters";
                break;

            case "minlength":
                desc = "The " + name + " field must be at least " + num + " characters";
                break;

            case "custom":
                desc = customMessage;
                break;
        }

        this.showErrorMessage(desc);
    }

    public showErrorMessage(msg: string) {
        this.errorMessage.querySelector("p").innerHTML = msg;
        this.errorMessage.style.display = "flex";
    }

    public hideErrorMessage() {
        if (this.lastErrorElement) {
            this.lastErrorElement.classList.remove("invalid");
        }

        this.errorMessage.style.display = "none";
    }




}




class GridSetup {


    private gridOptions: any;

    private quickSearch: HTMLInputElement;
    private exportButton: HTMLButtonElement;

    public DeleteCallback: (id: any) => void;
    public ConfirmShipmentCallback: (id: any) => void;

    constructor() {
        this.init();
    }

    private init() {
    }

    public TurnOnQuickSearch(searchInput: HTMLInputElement) {
        this.quickSearch = searchInput;
        this.quickSearch.value = "";
        this.quickSearch.addEventListener("input", (evt) => {
            this.quickFilterGrid(this.quickSearch.value)
        });
    }

    private quickFilterGrid(val: string): void {
        this.gridOptions.api.setQuickFilter(val);
    }

    public SetupExportButton(buttonElement: HTMLButtonElement, route: string, exportFilename: string) {
        this.exportButton = buttonElement;
        this.exportButton.addEventListener("click", (evt) => {
            const apiPath = app.data.config.apiUrl.slice(0, -3);
            Utilities.SaveDownload(apiPath + route, exportFilename);
        });
    }

    public SetupExportButtonWithStatus(
        buttonElement: HTMLButtonElement,
        statusToggleSelector: string,
        route: string,
        defaultExportType: string,
        considerNewAsActive: boolean,
        exportFilename: string) {
        this.exportButton = buttonElement;
        this.exportButton.addEventListener("click", (evt) => {
            let exportType = defaultExportType || "all";

            if (statusToggleSelector) {
                const statusToggleElement = document.querySelector(statusToggleSelector) as HTMLInputElement;
                if (statusToggleElement) {
                    let status = statusToggleElement.value;

                    if (status === "0") {
                        exportType = "inactive";
                    } else if (status === "1") {
                        exportType = "new";
                    } else if (status === "2") {
                        exportType = "active";
                        if (considerNewAsActive) {
                            exportType += "-new";
                        }
                    } else if (status === "3") {
                        exportType = "didnotrenew";
                    }
                }
            }

            const apiPath = app.data.config.apiUrl.slice(0, -3);
            Utilities.SaveDownload(apiPath + route.replace("{exportType}", exportType), exportFilename);
        });
    }

    public SetupExportButtonForShipmentHistory(
        buttonElement: HTMLButtonElement,
        idProperty: string,
        route: string,
        selectedIdsQueryParam: string,
        exportFilename: string) {
        this.exportButton = buttonElement;
        this.exportButton.addEventListener("click", (evt) => {
            console.log(this.gridOptions)
            console.log(this.gridOptions.api.getFilterModel())

            let selectedIds = []
            this.gridOptions.api.forEachNodeAfterFilterAndSort((rowNode, index) => {
                selectedIds.push(rowNode.data[idProperty])
            });

            const apiPath = app.data.config.apiUrl.slice(0, -3);
            Utilities.SaveDownload(apiPath + route + `?${selectedIdsQueryParam}=${selectedIds.join(',')}`, exportFilename);
        });
    }

    public CreateDefaultGridOptions(): any {
        this.gridOptions = {
            defaultColDef: {
                sortable: true,
                resizable: true,
                filter: "agTextColumnFilter",
                suppressSizeToFit: true,
            },
            columnDefs: [],
            rowData: [],
            multiSortKey: 'ctrl',
            suppressCellSelection: true,
            animateRows: true,
            rowHeight: 30,
            detailRowHeight: 200,
            suppressContextMenu: true,
            sideBar: {
                toolPanels: [
                    {
                        id: 'columns',
                        labelDefault: 'Columns',
                        labelKey: 'columns',
                        iconKey: 'columns',
                        toolPanel: 'agColumnsToolPanel',
                        toolPanelParams: {
                            suppressRowGroups: true,
                            suppressValues: true,
                            suppressPivots: true,
                            suppressPivotMode: true,
                            suppressSideButtons: true,
                            suppressColumnFilter: true,
                            suppressColumnSelectAll: true,
                            suppressColumnExpandAll: true
                        }
                    },
                    {
                        id: 'filters',
                        labelDefault: 'Filters',
                        labelKey: 'filters',
                        iconKey: 'filter',
                        toolPanel: 'agFiltersToolPanel',
                    }]
            },
            statusBar: {
                statusPanels: [
                    { statusPanel: 'agTotalAndFilteredRowCountComponent' }
                ]
            },
            rowSelection: 'single',
            enableCellTextSelection: true,

        } as any;

        this.gridOptions.onFirstDataRendered = (params) => {
            params.api.sizeColumnsToFit();
        };

        this.gridOptions.getRowClass = (params) => {
            if (params.data.status == 1) {
                return 'new-record';
            }
        };

        return this.gridOptions;
    }



    public GetDashboardColumns(): any {
        let columnDefs = [
            {
                headerName: "Location",
                field: "state",
                width: 200,
                suppressMenu: true,
            },
            {
                headerName: "Arriving",
                width: 120,
                suppressMenu: true,
                valueGetter: function (params) {
                    return params.data.month + ' ' + params.data.year;
                },
            },
            {
                headerName: "Reason",
                field: "reason",
                width: 300,
                suppressMenu: true,
            },
            {
                headerName: "Description",
                field: "description",
                suppressSizeToFit: false,
                suppressMenu: true,
            },
        ];

        return columnDefs;
    }


    public GetShipmentGridLocationColumns(): any {
        let columnDefs = [
            {
                headerName: "ID",
                field: "locationId",
                cellRenderer: "agGroupCellRenderer",
                width: 120,
            },
            {
                headerName: "Name",
                field: "name",
                width: 200,
            },
            {
                headerName: "Attention",
                field: "attention",
                width: 200,
            },
            {
                headerName: "Address",
                field: "fullAddress",
                suppressSizeToFit: false,
                suppressFiltersToolPanel: true,
                valueGetter: (params) => {
                    if (params.data.address2) {
                        return params.data.address1 + ", " + params.data.address2 + ", " + params.data.city + ", " + params.data.state + ", " + params.data.zip;
                    }
                    else {
                        return params.data.address1 + ", " + params.data.city + ", " + params.data.state + ", " + params.data.zip;
                    }
                },
            },
            {
                headerName: "Address 1",
                field: "address1",
                suppressColumnsToolPanel: true,
                hide: true,
            },
            {
                headerName: "Address 2",
                field: "address2",
                suppressColumnsToolPanel: true,
                hide: true,
            },
            {
                headerName: "City",
                field: "city",
                hide: true,
                suppressColumnsToolPanel: true,
            },
            {
                headerName: "State",
                field: "state",
                hide: true,
                suppressColumnsToolPanel: true,
            },
            {
                headerName: "Zip",
                field: "zip",
                hide: true,
                suppressColumnsToolPanel: true,
            },
        ];

        return columnDefs;
    }


    public GetShipmentGridLatestColumns(): any {
        let columnDefs = [
            {
                headerName: "Order ID",
                field: "shippedOrderId",
                width: 100
            },
            {
                headerName: "Original Order ID",
                field: "originalShippedOrderId",
                width: 150,
            },
            {
                headerName: "Tracking Number",
                field: "trackingNumber",
                width: 175,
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
                cellStyle: (params) => this.GetTrackingStatusStyles(params.value),
            },
            {
                headerName: "Date Delivered",
                field: "dateDeliveredString",
                width: 150
            },
            {
                headerName: "Carrier",
                field: "carrier",
                width: 125
            },
            {
                headerName: "Date Shipped",
                field: "dateProcessedString",
                width: 125
            },
            {
                headerName: "Shipment Description",
                field: "shipmentDescription",
                width: 300
            },
            {
                headerName: "ID",
                field: "locationId",
                width: 120,
            },
            {
                headerName: "Name",
                field: "name",
                width: 200,
            },
            {
                headerName: "Compliance Code",
                field: "complianceCode",
                width: 200,
            },
            {
                headerName: "Address",
                field: "fullAddress",
                width: 300,
                suppressFiltersToolPanel: true,
                valueGetter: (params) => {
                    if (params.data.address2) {
                        return params.data.address1 + ", " + params.data.address2 + ", " + params.data.city + ", " + params.data.state + ", " + params.data.zip;
                    }
                    else {
                        return params.data.address1 + ", " + params.data.city + ", " + params.data.state + ", " + params.data.zip;
                    }
                },
            },
            {
                headerName: "Address 1",
                field: "address1",
                suppressColumnsToolPanel: true,
                hide: true,
            },
            {
                headerName: "Address 2",
                field: "address2",
                suppressColumnsToolPanel: true,
                hide: true,
            },
            {
                headerName: "City",
                field: "city",
                hide: true,
                suppressColumnsToolPanel: true,
            },
            {
                headerName: "State",
                field: "state",
                hide: true,
                suppressColumnsToolPanel: true,
            },
            {
                headerName: "Zip",
                field: "zip",
                hide: true,
                suppressColumnsToolPanel: true,
            },
            {
                headerName: "Confirm Shipment",
                field: "confirmShipment",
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
                    btn.classList.add("table-button");

                    if (params.data.shipmentConfirmationStatus === 1) {
                        btn.disabled = true;
                        btn.innerHTML = '<div><span><svg class="table-icon" style="fill: green;"><use xlink:href="/images/icons.svg#check"></use></svg></span></div>';
                    }
                    else {
                        btn.innerHTML = '<div><span><svg class="table-icon" style="fill: #9b0000;"><use xlink:href="/images/icons.svg#exclamation-triangle"></use></svg></span></div>';
                        btn.addEventListener('click', (evt) => {
                            evt.stopPropagation();
                            evt.preventDefault();

                            let button = evt.currentTarget as HTMLButtonElement;
                            let id = button.dataset.id;

                            if (this.ConfirmShipmentCallback != null) {
                                this.ConfirmShipmentCallback(id);
                            }
                        });
                    }

                    return btn;
                },
            },
        ];

        if (app.data.user.loginType !== 1) {
            columnDefs = columnDefs.filter(x => x.field !== "confirmShipment");
        }

        return columnDefs;
    }

    public GetShipmentDetailGridParams(): any {
        let columnDefs = [
            {
                headerName: "Order ID",
                field: "shippedOrderId",
                width: 100
            },
            {
                headerName: "Original Order ID",
                field: "originalShippedOrderId",
                width: 150,
            },
            {
                headerName: "Tracking Number",
                field: "trackingNumber",
                width: 175,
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
                cellStyle: (params) => this.GetTrackingStatusStyles(params.value),
            },
            {
                headerName: "Date Delivered",
                field: "dateDeliveredString",
                width: 150
            },
            {
                headerName: "Carrier",
                field: "carrier",
                width: 125
            },
            {
                headerName: "Date Shipped",
                field: "dateProcessedString",
                width: 125
            },
            {
                headerName: "Shipment Description",
                field: "shipmentDescription",
                width: 300
            },
            {
                headerName: "Shipment Items",
                field: "itemsString",
                width: 200
            },
            {
                headerName: "Confirm Shipment",
                field: "confirmShipment",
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
                    btn.classList.add("table-button");

                    if (params.data.shipmentConfirmationStatus === 1) {
                        btn.disabled = true;
                        btn.innerHTML = '<div><span><svg class="table-icon" style="fill: green;"><use xlink:href="/images/icons.svg#check"></use></svg></span></div>';
                    }
                    else {
                        btn.innerHTML = '<div><span><svg class="table-icon" style="fill: #9b0000;"><use xlink:href="/images/icons.svg#exclamation-triangle"></use></svg></span></div>';
                        btn.addEventListener('click', (evt) => {
                            evt.stopPropagation();
                            evt.preventDefault();

                            let button = evt.currentTarget as HTMLButtonElement;
                            let id = button.dataset.id;

                            if (this.ConfirmShipmentCallback != null) {
                                this.ConfirmShipmentCallback(id);
                            }
                        });
                    }

                    return btn;
                },
            },
        ];

        if (app.data.user.loginType !== 1) {
            columnDefs = columnDefs.filter(x => x.field !== "confirmShipment");
        }

        let detailParams = {
            detailGridOptions: {
                defaultColDef: {
                    sortable: true,
                    resizable: true,
                    filter: "agTextColumnFilter",
                    suppressSizeToFit: true,
                },
                multiSortKey: 'ctrl',
                suppressCellSelection: true,
                animateRows: true,
                rowHeight: 30,
                suppressContextMenu: true,
                columnDefs: columnDefs,
                onFirstDataRendered: (params) => {
                    params.api.sizeColumnsToFit();
                },
                enableCellTextSelection: true,
            },
            getDetailRowData: async (row) => {
                let shipments = await axios.get(app.data.config.apiUrl + "customer/" + app.data.user.customerId + "/shipment-history/details/" + row.data.locationId)
                    .then((response) => {
                        row.successCallback(response.data);
                    });
            }
                    
        };


        return detailParams;
    }



    public GetAddressGridColumns(exclude?: string[]): any {
        let columnDefs = [
            {
                headerName: '',
                field: 'select',
                headerCheckboxSelection: true,
                headerCheckboxSelectionFilteredOnly: true,
                checkboxSelection: true,
                suppressColumnsToolPanel: true,
                suppressFiltersToolPanel: true,
                suppressMenu: true,
                sortable: false,
                resizable: false,
                width: 40
            },
            {
                headerName: "ID",
                field: "locationId",
                width: 80,
            },
            {
                headerName: "Expires",
                field: "endDateString",
                width: 100,
            },
            {
                headerName: "Status",
                field: "statusString",
                width: 100,
            },
            {
                headerName: "Name",
                field: "name",
                width: 200,
            },
            {
                headerName: "Attention",
                field: "attention",
                width: 50,
            },
            {
                headerName: "Address",
                field: "fullAddress",
                width: 200,
                suppressSizeToFit: false,
                suppressFiltersToolPanel: true,
                valueGetter: (params) => {
                    if (params.data.address2) {
                        return params.data.address1 + ", " + params.data.address2 + ", " + params.data.city + ", " + params.data.state + ", " + params.data.zip;
                    }
                    else {
                        return params.data.address1 + ", " + params.data.city + ", " + params.data.state + ", " + params.data.zip;
                    }
                },
            },
            {
                headerName: "Address 1",
                field: "address1",
                suppressColumnsToolPanel: true,
                hide: true,
            },
            {
                headerName: "Address 2",
                field: "address2",
                suppressColumnsToolPanel: true,
                hide: true,
            },
            {
                headerName: "City",
                field: "city",
                hide: true,
                suppressColumnsToolPanel: true,
            },
            {
                headerName: "State",
                field: "state",
                hide: true,
                suppressColumnsToolPanel: true,
            },
            {
                headerName: "Zip",
                field: "zip",
                hide: true,
                suppressColumnsToolPanel: true,
            },
            {
                headerName: "Edit",
                field: "edit",
                suppressMenu: true,
                sortable: false,
                suppressColumnsToolPanel: true,
                suppressFiltersToolPanel: true,
                width: 60,
                cellStyle: {
                    'text-align': 'center',
                    'display': 'flex',
                    'justify-content': 'center'
                },
                cellRenderer: function (params) {
                    var btn = document.createElement('button');
                    btn.dataset.id = params.data.locationId;
                    btn.classList.add("table-button");
                    btn.innerHTML = '<div><span><svg class="table-icon"><use xlink:href="/images/icons.svg#pencil-alt"></use></svg></span></div>';
                    btn.addEventListener('click', (evt) => {
                        evt.stopPropagation();
                        evt.preventDefault();
                        
                        let button = evt.currentTarget as HTMLButtonElement;
                        location.href = "/locations/edit/" + button.dataset.id;
                    });

                    return btn;
                }
            },
            {
                headerName: "Remove",
                field: "inactivate",
                suppressMenu: true,
                sortable: false,
                suppressColumnsToolPanel: true,
                suppressFiltersToolPanel: true,
                width: 75,
                cellStyle: {
                    'text-align': 'center',
                    'display': 'flex',
                    'justify-content': 'center'
                },
                cellRenderer: (params) => {
                    var btn = document.createElement('button');
                    btn.dataset.id = params.data.locationId;
                    btn.classList.add("table-button");
                    btn.innerHTML = '<div><span><svg class="table-icon red"><use xlink:href="/images/icons.svg#times"></use></svg></span></div>';
                    btn.addEventListener('click', (evt) => {
                        evt.stopPropagation();
                        evt.preventDefault();

                        let button = evt.currentTarget as HTMLButtonElement;
                        let id = button.dataset.id;

                        if (this.DeleteCallback != null) {
                            this.DeleteCallback(id);
                        }
                    });

                    return btn;
                }
            },
            {
                headerName: "Replace",
                field: "replace",
                suppressMenu: true,
                sortable: false,
                suppressColumnsToolPanel: true,
                suppressFiltersToolPanel: true,
                width: 80,
                cellStyle: {
                    'text-align': 'center',
                    'display': 'flex',
                    'justify-content': 'center'
                },
                cellRenderer: (params) => {
                    var btn = document.createElement('button');
                    btn.dataset.id = params.data.locationId;
                    btn.classList.add("table-button");
                    btn.innerHTML = '<div><span><svg class="table-icon aqua"><use xlink:href="/images/icons.svg#sync-alt"></use></svg></span></div>';
                    btn.addEventListener('click', (evt) => {
                        evt.stopPropagation();
                        evt.preventDefault();

                        let button = evt.currentTarget as HTMLButtonElement;
                        location.href = "/locations/replace/" + button.dataset.id;
                    });

                    return btn;
                }
            },
        ];


        if (exclude) {
            columnDefs = this.removeColumns(columnDefs, exclude);
        }

        if (app.data.user.loginType === 2) {
            columnDefs = columnDefs.filter(x => x.field !== "inactivate");
        }

        return columnDefs;
    }



    public GetReplacementGridColumns(exclude?: string[]): any {
        let columnDefs = [
            {
                headerName: "ID",
                field: "locationId",
                width: 80,
            },
            {
                headerName: "Name",
                field: "name",
                width: 200,
            },
            {
                headerName: "Address",
                field: "fullAddress",
                width: 200,
                suppressSizeToFit: false,
                suppressFiltersToolPanel: true,
                valueGetter: (params) => {
                    if (params.data.address2) {
                        return params.data.address1 + ", " + params.data.address2 + ", " + params.data.city + ", " + params.data.state + ", " + params.data.zip;
                    }
                    else {
                        return params.data.address1 + ", " + params.data.city + ", " + params.data.state + ", " + params.data.zip;
                    }
                },
            },
            {
                headerName: "Address 1",
                field: "address1",
                suppressColumnsToolPanel: true,
                hide: true,
            },
            {
                headerName: "Address 2",
                field: "address2",
                suppressColumnsToolPanel: true,
                hide: true,
            },
            {
                headerName: "City",
                field: "city",
                hide: true,
                suppressColumnsToolPanel: true,
            },
            {
                headerName: "State",
                field: "state",
                hide: true,
                suppressColumnsToolPanel: true,
            },
            {
                headerName: "Zip",
                field: "zip",
                hide: true,
                suppressColumnsToolPanel: true,
            },
            {
                headerName: "# Requests",
                field: "replacementRequestCount",
                width: 120,
                cellStyle: {
                    'text-align': 'center',
                    'display': 'flex',
                    'justify-content': 'center'
                },
            },
            {
                headerName: "Last Request",
                field: "lastReplacementDateString",
                width: 120,
                cellStyle: {
                    'text-align': 'center',
                    'display': 'flex',
                    'justify-content': 'center'
                }
            },
            {
                headerName: "Edit",
                field: "edit",
                suppressMenu: true,
                sortable: false,
                suppressColumnsToolPanel: true,
                suppressFiltersToolPanel: true,
                width: 60,
                cellStyle: {
                    'text-align': 'center',
                    'display': 'flex',
                    'justify-content': 'center'
                },
                cellRenderer: function (params) {
                    var btn = document.createElement('button');
                    btn.dataset.id = params.data.locationId;

                    btn.classList.add("table-button");
                    btn.innerHTML = '<div><span><svg class="table-icon"><use xlink:href="/images/icons.svg#pencil-alt"></use></svg></span></div>';
                    btn.addEventListener('click', (evt) => {
                        evt.stopPropagation();
                        evt.preventDefault();

                        let button = evt.currentTarget as HTMLButtonElement;
                        location.href = "/locations/edit/" + button.dataset.id;
                    });

                    return btn;
                }
            },
            {
                headerName: "Replace",
                field: "replace",
                suppressMenu: true,
                sortable: false,
                suppressColumnsToolPanel: true,
                suppressFiltersToolPanel: true,
                width: 80,
                cellStyle: {
                    'text-align': 'center',
                    'display': 'flex',
                    'justify-content': 'center'
                },
                cellRenderer: (params) => {
                    var btn = document.createElement('button');
                    btn.dataset.id = params.data.locationId;
                    btn.classList.add("table-button");
                    btn.innerHTML = '<div><span><svg class="table-icon aqua"><use xlink:href="/images/icons.svg#sync-alt"></use></svg></span></div>';
                    btn.addEventListener('click', (evt) => {
                        evt.stopPropagation();
                        evt.preventDefault();

                        let button = evt.currentTarget as HTMLButtonElement;
                        location.href = "/locations/replace/" + button.dataset.id;
                    });

                    return btn;
                }
            },
        ];

        if (exclude) {
            columnDefs = this.removeColumns(columnDefs, exclude)
        }

        return columnDefs;
    }

    private removeColumns(colDefs: any[], excludedCols: string[]): any[] {
        for (let col of excludedCols) {
            colDefs = colDefs.filter(x => x.field !== col);
        }

        return colDefs;
    }

    private GetTrackingStatusStyles(status: string = null) {
        switch (status) {
            case "Shipment created":
            case "In transit":
                return { color: "#9c00ff" };
            case "Delivered":
                return { color: "green" };
            case "Lost/Damaged/Other":
                return { color: "#da8b99" };
            case "Expired":
                return { color: "grey" };
            case "Reshipment created":
                return { color: "#008da6" };
            case "Returned":
                return { color: "#9b0000" };
            default:
                return null;
        }
    }
}