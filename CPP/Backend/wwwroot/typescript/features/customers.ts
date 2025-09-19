
class CustomerSearch {
    private searchInput: PixComponents.SearchInput;
    private data: any;
    private isCpp: boolean;
    private gridOptions: any;

    private locationsNumber: HTMLInputElement;

    private exportButton: HTMLButtonElement;

    constructor(data: any, system: string) {
        this.data = data;
        this.isCpp = system === 'cpp';
        this.init();
    }

    private init(): void {
        let columnDefs = [
            {
                headerName: "Customer Id",
                field: "customerId",
                suppressSizeToFit: true,
                width: 120,
                headerCheckboxSelection: true,
                headerCheckboxSelectionFilteredOnly: true,
                checkboxSelection: true,
            },
            {
                headerName: "Name",
                field: "name"
            },
            {
                headerName: "Active",
                field: "active",
                suppressSizeToFit: true,
                width: 80,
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
                headerName: "Locations",
                field: "locationCount",
                suppressSizeToFit: true,
                width: 150,
                cellStyle: { 'text-align': 'center' },
                cellRenderer: function (params) {
                    return params.value
                }
            },
            {
                headerName: "Logins",
                field: "loginCount",
                suppressSizeToFit: true,
                width: 80,
                cellStyle: { 'text-align': 'center' },
                cellRenderer: function (params) {
                    return params.value
                    //return '<a href="https://www.google.com" target="_blank">' + params.value + '</a>'
                }
            },
            {
                headerName: "Memo",
                field: "memo"
            },
            {
                headerName: "Sales Rep",
                field: "salesRep",
                suppressSizeToFit: true,
                width: 150
            }
        ];

        if (!this.isCpp) {
            columnDefs.splice(6, 0, {
                headerName: "System Origin",
                field: "systemOrigin",
                suppressSizeToFit: true,
                width: 150,
            });
        }

        this.gridOptions = app.common.GetDefaultGridOptions();
        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.rowSelection = 'multiple';
        this.gridOptions.rowDeselection = true;
        this.gridOptions.onSelectionChanged = () => { this.onSelectionChanged(); }

        new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.onRowDoubleClicked = (row) => {
            window.location.href = (this.isCpp ? "" : "/multi-order") + "/customers/" + row.data.customerId;
        };
        this.gridOptions.onRowClicked = (row) => {
            if (row.event.ctrlKey) {
                window.open((this.isCpp ? "" : "/multi-order") + "/customers/" + row.data.customerId, "_blank");
            }
        }

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            placeholder: "Find by Company Name, Email Address or Invoice #...",
            minInput: 0
        });
        this.locationsNumber = document.getElementById("locationsNumber") as HTMLInputElement;

        this.searchInput.onSearchRequested(async event => {
            this.executeSearch(
                event.search,
                (document.querySelector('input[name="activeToggle"]:checked') as HTMLInputElement).value,
                this.locationsNumber.value);
        });

        this.exportButton = document.getElementById("export-button") as HTMLButtonElement;

        this.exportButton.addEventListener('click', (evt) => {
            this.onExportClicked();
        });

        if (this.data !== null) {
            this.searchInput.SetInputValue(this.data.query);
            this.executeSearch(this.data.query, "1");
        }
    }

    private async executeSearch(query: string, active: string, locationsNumber?: string) {
        this.searchInput.Spin(true);

        const body = {
            query: query,
            active: active,
            locationsNumber: locationsNumber,
            systemOrigin: null,
        };
        if (this.isCpp) {
            body.systemOrigin = 0;
        }

        const customers = await axios.post(app.data.config.apiUrl + 'customers/search', body);

        this.gridOptions.api.setRowData(customers.data);

        this.searchInput.Spin(false);
    }

    private onSelectionChanged() {
        this.resetButtons();
    }

    private resetButtons() {
        var selectedRows = this.gridOptions.api.getSelectedRows();

        if (selectedRows.length === 0) {
            this.exportButton.disabled = true;
        }
        else {
            this.exportButton.disabled = false;
        }
    }

    private onExportClicked() {
        let idArray = [];
        let selectedRows = this.gridOptions.api.getSelectedRows();

        selectedRows.forEach(function (selectedRow, index) {
            idArray.push(selectedRow.customerId);
        });

        let ids = document.getElementById("customerIds") as HTMLInputElement;
        ids.value = idArray.toString();

        let form = document.getElementsByName("exportform")[0] as HTMLFormElement;
        form.action = app.data.config.apiUrl + "exports/customers/";
        form.submit();
    }
}



class CustomerDetail {
    private data: any;
    private isCpp: boolean;
    private stateList: any;
    private provincesList: any;
    private locationGridOptions: any;
    private loginGridOptions: any;
    //private employeePDFGridOptions: any;
    private recentShipmentOptions: any;
    private newLocationButton: HTMLButtonElement;
    private newLoginButton: HTMLButtonElement;
    private editPricingButton: HTMLButtonElement;
    private editPricingButton2: HTMLButtonElement;
    private createEComplianceRenewalButton: HTMLButtonElement;
    private createEComplianceUpdateButton: HTMLButtonElement;
    private syncEComplianceItemsButton: HTMLButtonElement;
    private editCompanyPDFButton: HTMLButtonElement;
    private editEmployeePDFButton: HTMLButtonElement;
    private allShipmentsButton: HTMLButtonElement;
    private uploadEmployeesButton: HTMLButtonElement;
    private exportLocationsButton: HTMLButtonElement;
    private exportLocationsEmailsButton: HTMLButtonElement;
    private exportPricingButton: HTMLButtonElement;
    private exportShipmentsButton: HTMLButtonElement;
    private exportEmployeePDFsButton: HTMLButtonElement;
    private generateQuoteButton: HTMLButtonElement;
    private generateInvoiceButton: HTMLButtonElement;
    private editEmailButton: HTMLButtonElement;
    private addressGroupsGridOptions: any;
    private exportAddressGroupsButton: HTMLButtonElement;
    private newAddressGroupButton: HTMLButtonElement;

    constructor(data: any, system: string, stateList: any, provincesList: any) {
        this.data = data;
        this.isCpp = system === 'cpp';
        this.stateList = stateList;
        this.provincesList = provincesList;
        this.init();
    }

    private init(): void {
        let columnDefs = [
            {
                headerName: "ID",
                field: "locationId",
                suppressSizeToFit: true,
                width: 80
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
                headerName: "Invoice",
                field: "invoiceNumber",
                suppressSizeToFit: true,
                width: 100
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
                filter: true,
                valueFormatter: (params) => {
                    switch (params.value) {
                        case 0:
                            return "Inactive";

                        case 1:
                            return "New";

                        case 2:
                            if (params.data.isBadAddress) {
                                return "Bad Address";
                            }
                            else if (params.data.isOnHold) {
                                return "On Hold";
                            }
                            else {
                                return "Active";
                            }

                        case 3:
                            return "Did Not Renew";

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
                headerName: "Postal Code",
                field: "zip",
                suppressSizeToFit: true,
                width: 100
            },

            //{
            //    headerName: "Edit",
            //    field: "addressId",
            //    suppressSizeToFit: true,
            //    width: 80,
            //    cellStyle: { 'text-align': 'center' },
            //    cellRenderer: function (params) {
            //        return '<a href="/customers/' + params.value + '" target="_blank"><svg class="table-icon"><use xlink:href="/images/icons.svg#edit"></use></svg></a>'
            //    }
            //},
        ];

        let columnDefs2 = [
            {
                headerName: "Name",
                field: "name",
                width: 150,
            },
            {
                headerName: "Email",
                field: "email",
                width: 300,
            },
            {
                headerName: "Password",
                field: "oldPassword",
                width: 150,
            },
            {
                headerName: "Send Notifications",
                field: "sendNotifications",
                suppressSizeToFit: true,
                width: 160,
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
                headerName: "Login Type",
                field: "loginType",
                suppressSizeToFit: true,
                width: 120,
                valueFormatter: (params) => {
                    switch (params.value) {
                        case 1:
                            return "Admin";
                        case 2:
                            return "User";
                        case 3:
                            return "User | Read-Only";
                    }
                },
            }
        ];

        let columnDefs3 = [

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
                headerName: "ID",
                field: "locationId",
                suppressSizeToFit: true,
                width: 80
            },
            {
                headerName: "Invoice",
                field: "invoiceNumber",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Name",
                field: "name",
                suppressSizeToFit: true,
                width: 200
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


        let columnDefs4 = [
            {
                headerName: "Name",
                field: "name",
                width: 150,
            },
            {
                headerName: "Email",
                field: "email",
                width: 300,
            },
            {
                headerName: "English States",
                field: "pdfStates",
                width: 150,
            },
            {
                headerName: "Spanish States",
                field: "pdfStatesSpanish",
                width: 150,
            },
            {
                headerName: "Renewal Date",
                field: "renewalDate",
                width: 150,
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                },
            }
        ];

        this.locationGridOptions = app.common.GetDefaultGridOptions();
        this.locationGridOptions.columnDefs = columnDefs;
        this.locationGridOptions.rowData = null;

        if (this.isCpp) {
            this.locationGridOptions.onRowDoubleClicked = (row) => {
                window.location.href = "/locations/" + row.data.locationId + "/edit";
            };
            this.locationGridOptions.onRowClicked = (row) => {
                if (row.event.ctrlKey) {
                    window.open("/locations/" + row.data.locationId + "/edit", "_blank");
                }
            }
        }

        this.locationGridOptions.getRowClass = (params) => {
            if (params.data.isBadAddress) {
                return 'bad-address-record';
            }

            if (params.data.isOnHold) {
                return 'on-hold-record';
            }
        };

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder.locations  > .grid"), this.locationGridOptions);


        this.loginGridOptions = app.common.GetDefaultGridOptions();
        this.loginGridOptions.columnDefs = columnDefs2;
        this.loginGridOptions.rowData = null;

        if (this.isCpp) {
            this.loginGridOptions.onRowDoubleClicked = (row) => {
                window.location.href = "/logins/" + row.data.loginId + "/edit";
            };
            this.loginGridOptions.onRowClicked = (row) => {
                if (row.event.ctrlKey) {
                    window.open("/logins/" + row.data.loginId + "/edit", "_blank");
                }
            }
        }

        let grid2 = new agGrid.Grid(document.querySelector(".grid-placeholder.logins > .grid"), this.loginGridOptions);

        this.recentShipmentOptions = app.common.GetDefaultGridOptions();
        this.recentShipmentOptions.columnDefs = columnDefs3;
        this.recentShipmentOptions.rowData = null;

        let grid3 = new agGrid.Grid(document.querySelector(".grid-placeholder.shipments > .grid"), this.recentShipmentOptions);


        //this.employeePDFGridOptions = app.common.GetDefaultGridOptions();
        //this.employeePDFGridOptions.columnDefs = columnDefs4;
        //this.employeePDFGridOptions.rowData = null;

        //this.employeePDFGridOptions.onRowDoubleClicked = (row) => {
        //    window.location.href = "/employee-pdf/" + row.data.employeePDFId + "/edit";
        //};

        //this.employeePDFGridOptions.onRowClicked = (row) => {
        //    if (row.event.ctrlKey) {
        //        window.open("/employee-pdf/" + row.data.employeePDFId + "/edit", "_blank");
        //    }
        //}

        //let grid4 = new agGrid.Grid(document.querySelector(".grid-placeholder.employee-pdf > .grid"), this.employeePDFGridOptions);

        let columnDefs5 = [
            {
                headerName: "Name",
                field: "name",
                width: 200,
            },
            {
                headerName: "Bill-to email",
                field: "billToEmail",
                width: 200,
            },
            {
                headerName: "Bill-to email CC #1",
                field: "billToEmailCC1",
                width: 200,
            },
            {
                headerName: "Bill-to email CC #2",
                field: "billToEmailCC2",
                width: 200,
            },
            {
                headerName: "Bill-to email CC #3",
                field: "billToEmailCC3",
                width: 200,
            },
            {
                headerName: "Bill-to email CC #4",
                field: "billToEmailCC4",
                width: 200,
            },
            {
                headerName: "Bill-to email CC #5",
                field: "billToEmailCC5",
                width: 200,
            },
        ];

        this.addressGroupsGridOptions = app.common.GetDefaultGridOptions();
        this.addressGroupsGridOptions.columnDefs = columnDefs5;
        this.addressGroupsGridOptions.rowData = null;

        if (this.isCpp) {
            this.addressGroupsGridOptions.onRowDoubleClicked = (row) => {
                window.location.href = "/address-groups/" + row.data.addressGroupId + "/edit";
            };
            this.addressGroupsGridOptions.onRowClicked = (row) => {
                if (row.event.ctrlKey) {
                    window.open("/address-groups/" + row.data.addressGroupId + "/edit", "_blank");
                }
            }
        }

        let grid5 = new agGrid.Grid(document.querySelector(".grid-placeholder.js-address-groups > .grid"), this.addressGroupsGridOptions);

        this.exportAddressGroupsButton = document.getElementById("export-address-groups-button") as HTMLButtonElement;
        this.exportAddressGroupsButton.addEventListener("click", (evt) => {
            Utilities.SaveDownload(app.data.config.apiUrl + 'exports/address-groups/' + this.data.customerId, "AddressGroups.csv")
        })

        this.newAddressGroupButton = document.getElementById("new-address-group-button") as HTMLButtonElement;
        this.newAddressGroupButton.addEventListener("click", (evt) => {
            let form = document.getElementsByName("newaddressgroupform")[0] as HTMLFormElement;
            form.submit();
        });

        const tableTabs = document.querySelector(".tabs-container")
        const tab1 = new PixComponents.Tabs(tableTabs);
        tab1.onTabSelected(event => {
            //$("#" + event.SelectedTab + "-grid").data('kendoGrid').refresh();

            //if (event.SelectedTab !== 'portfolio' && this.LastSelectedTab === 'portfolio') {
            //    this.LoadHealthChartData("");
            //}

            //if (event.SelectedTab !== 'alerts') {
            //    document.querySelector(".alerts-panel-container").classList.remove("visible");
            //}

            //this.LastSelectedTab = event.SelectedTab;
        });

        this.getLocations();
        this.getLogins();
        this.getRecentShipments();
        this.setPricing();
        this.setProratedPricing();
        //this.getEmployeePDFs();
        this.setCompanyPDF();
        this.setAddressGroups();

        this.newLocationButton = document.getElementById("new-location-button") as HTMLButtonElement;
        this.newLocationButton.addEventListener("click", (evt) => {
            let form = document.getElementsByName("newlocationform")[0] as HTMLFormElement;
            form.submit();
        });


        this.newLoginButton = document.getElementById("new-login-button") as HTMLButtonElement;
        this.newLoginButton.addEventListener("click", (evt) => {
            let form = document.getElementsByName("newloginform")[0] as HTMLFormElement;
            form.submit();
        });


        this.allShipmentsButton = document.getElementById("all-shipments-button") as HTMLButtonElement;
        this.allShipmentsButton.addEventListener("click", (evt) => {
            let form = document.getElementsByName("allshipmentsform")[0] as HTMLFormElement;
            form.submit();
        });

        let quickFilterLocations = document.getElementById("quick-filter-locations-input") as HTMLInputElement;
        quickFilterLocations.addEventListener("input", (evt) => {
            let tb = evt.target as HTMLInputElement;
            this.filterLocations(tb.value)
        });

        let quickFilterShipments = document.getElementById("quick-filter-shipments-input") as HTMLInputElement;
        quickFilterShipments.addEventListener("input", (evt) => {
            let tb = evt.target as HTMLInputElement;
            this.filterShipments(tb.value)
        });

        //let quickFilterEmployeePDFs = document.getElementById("quick-filter-pdfs-input") as HTMLInputElement;
        //quickFilterEmployeePDFs.addEventListener("input", (evt) => {
        //    let tb = evt.target as HTMLInputElement;
        //    this.filterEmployees(tb.value)
        //});

        let quickFilterLogins = document.getElementById("quick-filter-logins-input") as HTMLInputElement;
        quickFilterLogins.addEventListener("input", (evt) => {
            let tb = evt.target as HTMLInputElement;
            this.filterLogins(tb.value)
        });

        this.exportLocationsButton = document.getElementById("export-locations-button") as HTMLButtonElement;
        this.exportLocationsButton.addEventListener("click", (evt) => {
            var xType = "all";

            var val = (document.querySelector('input[name="statusToggle"]:checked') as HTMLInputElement).value;

            if (val === "0") {
                xType = "inactive";
            }
            else if (val === "1") {
                xType = "new";
            }
            else if (val === "2") {
                xType = "active";
            }
            else if (val === "3") {
                xType = "didnotrenew";
            }

            Utilities.SaveDownload(app.data.config.apiUrl + 'exports/locations-list-' + xType + '/' + this.data.customerId, "Locations.csv")
        });

        this.exportLocationsEmailsButton = document.getElementById("export-locations-emails-button") as HTMLButtonElement;
        this.exportLocationsEmailsButton.addEventListener("click", (evt) => {
            var xType = "all";

            var val = (document.querySelector('input[name="statusToggle"]:checked') as HTMLInputElement).value;

            if (val === "0") {
                xType = "inactive";
            }
            else if (val === "1") {
                xType = "new";
            }
            else if (val === "2") {
                xType = "active";
            }
            else if (val === "3") {
                xType = "didnotrenew";
            }

            Utilities.SaveDownload(app.data.config.apiUrl + 'exports/locations-list-' + xType + '/' + this.data.customerId + '?exportEmails=true', "LocationsEmails.csv")
        });


        //this.exportPricingButton = document.getElementById("export-pricing-button") as HTMLButtonElement;
        //this.exportPricingButton.addEventListener("click", (evt) => {
        //    //Utilities.SaveDownload(app.data.config.apiUrl + 'exports/locations-with-pricing/' + this.data.customerId, "LocationsWithPricing.csv")
        //});


        this.exportShipmentsButton = document.getElementById("export-shipments-button") as HTMLButtonElement;
        this.exportShipmentsButton.addEventListener("click", (evt) => {
            Utilities.SaveDownload(app.data.config.apiUrl + 'exports/shipment-history/' + this.data.customerId, "RecentShipments.csv")
        });


        //this.exportEmployeePDFsButton = document.getElementById("export-employee-pdfs-button") as HTMLButtonElement;
        //this.exportEmployeePDFsButton.addEventListener("click", (evt) => {
        //    Utilities.SaveDownload(app.data.config.apiUrl + 'exports/employee-pdf/' + this.data.customerId, "EmployeeList.csv")
        //});

        let rad = document.getElementsByName("statusToggle");
        let prevFilterValue = 2;

        if (this.data.active == false) {
            prevFilterValue = 0;
        }

        for (let i = 0; i < rad.length; i++) {
            rad[i].addEventListener('change', (evt) => {
                let target = evt.target as HTMLInputElement;

                if (+target.value !== prevFilterValue) {
                    prevFilterValue = +target.value;
                    //console.log(+target.value);

                    if (+target.value === 2) {
                        this.activeRecords();
                    }
                    else if (+target.value === 0) {
                        this.inactiveRecords();
                    }
                    else if (+target.value === 1) {
                        this.newRecords();
                    }
                    else if (+target.value === 3) {
                        this.didNotRenewRecords();
                    }
                    else {
                        this.clearStatusFilter();
                    }
                }
            });
        };

        this.editPricingButton = document.getElementById("edit-pricing-button") as HTMLButtonElement;
        this.setEditPricingButtonRedirect(this.editPricingButton);
       
        this.editPricingButton2 = document.getElementById("edit-pricing-button2") as HTMLButtonElement;
        this.setEditPricingButtonRedirect(this.editPricingButton2);

        //this.editEmailButton = document.getElementById("edit-email-button") as HTMLButtonElement;
        //this.editEmailButton.addEventListener("click", (evt) => {
        //    window.location.href = "/customers/" + this.data.customerId + "/employee-pdf-email";
        //});

        this.createEComplianceRenewalButton = document.getElementById("create-ecompliance-renewal-button") as HTMLButtonElement;
        this.createEComplianceRenewalButton.addEventListener("click", async (e) => {
            const target = e.target as HTMLButtonElement;
            target.disabled = true;

            let requestObj = {} as any;
            requestObj.customerId = this.data.customerId;
            requestObj.renewal = true;

            const result = await axios.post(app.data.config.apiUrl + "locations/create-ecompliance-order", requestObj)
                .then((response) => {
                    if (response.status == 200) {
                        app.notifications.Show({ type: Notifications.Type.Success, text: "eCompliance Order Created" });
                    }
                    else {
                        console.log("bad request");
                    }
                })
                .catch((error) => {
                    console.log("error");
                });

            target.disabled = false;
        });

        this.createEComplianceUpdateButton = document.getElementById("create-ecompliance-update-button") as HTMLButtonElement;
        this.createEComplianceUpdateButton.addEventListener("click", async (e) => {
            const target = e.target as HTMLButtonElement;
            target.disabled = true;

            let requestObj = {} as any;
            requestObj.customerId = this.data.customerId;
            requestObj.renewal = false;

            const result = await axios.post(app.data.config.apiUrl + "locations/create-ecompliance-order", requestObj)
                .then((response) => {
                    if (response.status == 200) {
                        app.notifications.Show({ type: Notifications.Type.Success, text: "eCompliance Order Created" });
                    }
                    else {
                        console.log("bad request");
                    }
                })
                .catch((error) => {
                    console.log("error");
                });

            target.disabled = false;
        });

        this.syncEComplianceItemsButton = document.getElementById("sync-ecompliance-items-button") as HTMLButtonElement;
        this.syncEComplianceItemsButton.addEventListener("click", async (e) => {
            const target = e.target as HTMLButtonElement;
            target.disabled = true;

            const result = await axios.patch(app.data.config.apiUrl + "customers/" + this.data.customerId + "/ecompliance-items")
                .then((response) => {
                    if (response.status == 204) {
                        app.notifications.Show({ type: Notifications.Type.Success, text: "eCompliance Items Synched" });
                    }
                    else {
                        console.log("bad request");
                    }
                })
                .catch((error) => {
                    console.log("error");
                });

            target.disabled = false;
        });

        this.editCompanyPDFButton = document.getElementById("edit-company-pdf-button") as HTMLButtonElement;
        this.editCompanyPDFButton.addEventListener("click", (evt) => {
            window.location.href = "/customers/" + this.data.customerId + "/company-pdf";
        });

        //this.editEmployeePDFButton = document.getElementById("edit-employee-pdf-button") as HTMLButtonElement;
        //this.editEmployeePDFButton.addEventListener("click", (evt) => {
        //    let form = document.getElementsByName("newemployeepdfform")[0] as HTMLFormElement;
        //    form.submit();
        //});

        //this.uploadEmployeesButton = document.getElementById("upload-employees-button") as HTMLButtonElement;
        //this.uploadEmployeesButton.addEventListener("click", (evt) => {
        //    let form = document.getElementsByName("uploademployeepdfform")[0] as HTMLFormElement;
        //    form.submit();
        //});

        //this.generateQuoteButton = document.getElementById("generate-quote-button") as HTMLButtonElement;
        //this.generateQuoteButton.addEventListener("click", (evt) => {
        //    Utilities.SaveDownload(app.data.config.apiUrl + 'exports/generate-quote-ondemand/' + this.data.customerId, "Quote.pdf")
        //});

        //this.generateInvoiceButton = document.getElementById("generate-invoice-button") as HTMLButtonElement;
        //this.generateInvoiceButton.addEventListener("click", (evt) => {
        //    Utilities.SaveDownload(app.data.config.apiUrl + 'exports/generate-invoice-ondemand/' + this.data.customerId, "Invoice.pdf")
        //});
    }

    private activeRecords() {
        let fc = this.locationGridOptions.api.getFilterInstance("status");
        fc.selectNothing();
        fc.selectValue(2);
        fc.applyModel;
        this.locationGridOptions.api.onFilterChanged();
    }

    private inactiveRecords() {
        let fc = this.locationGridOptions.api.getFilterInstance("status");
        fc.selectNothing();
        fc.selectValue(0);
        fc.applyModel;
        this.locationGridOptions.api.onFilterChanged();
    }

    private newRecords() {
        let fc = this.locationGridOptions.api.getFilterInstance("status");
        fc.selectNothing();
        fc.selectValue(1);
        fc.applyModel;
        this.locationGridOptions.api.onFilterChanged();
    }

    private didNotRenewRecords() {
        let fc = this.locationGridOptions.api.getFilterInstance("status");
        fc.selectNothing();
        fc.selectValue(3);
        fc.applyModel;
        this.locationGridOptions.api.onFilterChanged();
    }

    private clearStatusFilter() {
        let fc = this.locationGridOptions.api.getFilterInstance("status");
        fc.setModel(null);
        this.locationGridOptions.api.onFilterChanged();
    }

    private filterLocations(val: string): void {
        this.locationGridOptions.api.setQuickFilter(val);
    }

    private filterShipments(val: string): void {
        this.recentShipmentOptions.api.setQuickFilter(val);
    }

    private filterLogins(val: string): void {
        this.loginGridOptions.api.setQuickFilter(val);
    }

    //private filterEmployees(val: string): void {
    //    this.employeePDFGridOptions.api.setQuickFilter(val);
    //}

    private async getLocations() {
        const locations = await axios.get(app.data.config.apiUrl + 'customers/' + this.data.customerId + '/locations');
        this.locationGridOptions.api.setRowData(locations.data);
        this.activeRecords();
    }

    private async getLogins() {
        const logins = await axios.get(app.data.config.apiUrl + 'customers/' + this.data.customerId + '/logins');
        this.loginGridOptions.api.setRowData(logins.data);
    }

    private async getRecentShipments() {
        const shipments = await axios.get(app.data.config.apiUrl + 'customers/' + this.data.customerId + '/recent-shipments');
        this.recentShipmentOptions.api.setRowData(shipments.data);
    }

    //private async getEmployeePDFs() {
    //    const pdfs = await axios.get(app.data.config.apiUrl + 'customers/' + this.data.customerId + '/employee-pdfs');
    //    this.employeePDFGridOptions.api.setRowData(pdfs.data);

    //    if (pdfs.data.length > 0) {
    //        document.querySelector(".entity-extra").innerHTML = "** E-Compliance Customer **";
    //    }
    //}

    private async setPricing() {
        //const pricingReq = await axios.get(app.data.config.apiUrl + 'customers/' + this.data.customerId + '/pricing');

        let pricing = this.data.pricing;

        let price1 = document.querySelector(".pix-display.FED1YR") as HTMLDivElement;
        price1.innerHTML = pricing.fed1yr.toFixed(2);

        let price2 = document.querySelector(".pix-display.CPP501YR") as HTMLDivElement;
        price2.innerHTML = pricing.cpp501yr.toFixed(2);

        let price3 = document.querySelector(".pix-display.CPP601YR") as HTMLDivElement;
        price3.innerHTML = pricing.cpp601yr.toFixed(2);

        let priceCpp801yr = document.querySelector(".pix-display.CPP801YR") as HTMLDivElement;
        priceCpp801yr.innerHTML = pricing.cpp801yr.toFixed(2);

        let price4 = document.querySelector(".pix-display.FED2YR") as HTMLDivElement;
        price4.innerHTML = pricing.fed2yr.toFixed(2);

        let price5 = document.querySelector(".pix-display.CPP502YR") as HTMLDivElement;
        price5.innerHTML = pricing.cpp502yr.toFixed(2);

        let price6 = document.querySelector(".pix-display.CPP602YR") as HTMLDivElement;
        price6.innerHTML = pricing.cpp602yr.toFixed(2);

        let priceCpp802yr = document.querySelector(".pix-display.CPP802YR") as HTMLDivElement;
        priceCpp802yr.innerHTML = pricing.cpp802yr.toFixed(2);

        let price7 = document.querySelector(".pix-display.FED3YR") as HTMLDivElement;
        price7.innerHTML = pricing.fed3yr.toFixed(2);

        let price8 = document.querySelector(".pix-display.CPP503YR") as HTMLDivElement;
        price8.innerHTML = pricing.cpp503yr.toFixed(2);

        let price9 = document.querySelector(".pix-display.CPP603YR") as HTMLDivElement;
        price9.innerHTML = pricing.cpp603yr.toFixed(2);

        let priceCpp803yr = document.querySelector(".pix-display.CPP803YR") as HTMLDivElement;
        priceCpp803yr.innerHTML = pricing.cpp803yr.toFixed(2);

        let price10 = document.querySelector(".pix-display.NewOrderShippingCost") as HTMLDivElement;
        price10.innerHTML = pricing.newOrderShippingCost.toFixed(2);

        let price11 = document.querySelector(".pix-display.ReplacementShippingCost") as HTMLDivElement;
        price11.innerHTML = pricing.replacementShippingCost.toFixed(2);

        let price12 = document.querySelector(".pix-display.Preorder") as HTMLDivElement;
        price12.innerHTML = pricing.preorder.toFixed(2);

        let price13 = document.querySelector(".pix-display.PreOrderShippingCost") as HTMLDivElement;
        price13.innerHTML = pricing.preOrderShippingCost.toFixed(2);

        let priceCanadianShippingCost = document.querySelector(".pix-display.CanadianShippingCost") as HTMLDivElement;
        priceCanadianShippingCost.innerHTML = pricing.canadianShippingCost.toFixed(2);

        let priceCanadianRevisionCost = document.querySelector(".pix-display.CanadianRevisionCost") as HTMLDivElement;
        priceCanadianRevisionCost.innerHTML = pricing.canadianRevisionCost.toFixed(2);

        let priceEComplianceSingle = document.querySelector(".pix-display.EComplianceSingle") as HTMLDivElement;
        priceEComplianceSingle.innerHTML = pricing.eComplianceSingle.toFixed(2);

        let priceEComplianceAllUS = document.querySelector(".pix-display.EComplianceAllUS") as HTMLDivElement;
        priceEComplianceAllUS.innerHTML = pricing.eComplianceAllUS.toFixed(2);

        let priceEComplianceAllCA = document.querySelector(".pix-display.EComplianceAllCA") as HTMLDivElement;
        priceEComplianceAllCA.innerHTML = pricing.eComplianceAllCA.toFixed(2);
        
        let replacement50 = document.querySelector(".pix-display.Replacement50") as HTMLDivElement;
        replacement50.innerHTML = pricing.replacement50.toFixed(2);

        let pricingGrid = new CustomComponents.PricingGrid(
            document.getElementById("pricing-grid-container") as HTMLDivElement,
            {
                mode: "readonly",
                title: "Custom Item Pricing"
            }
        );

        let pricingHistoryGrid = new CustomComponents.PricingHistoryGrid(
            document.getElementById("pricing-history-grid-container") as HTMLDivElement,
            {
                title: "Pricing History",
                emptyItems: "No pricing history found"
            }
        );

        pricingGrid.items = pricing.items;
        pricingHistoryGrid.items = [];
        if (pricing.pricingHistories)
        {
            pricingHistoryGrid.items = pricing.pricingHistories;
        }

        //this.recentShipmentOptions.api.setRowData(shipments.data);
    }

    private setProratedPricing() {
        const prices = this.data.pricing.proratedPrices;

        let container = document.querySelector(".js-prorated-prices") as HTMLDivElement;

        for (const key in prices) {
            let priceRow = document.createElement("div");
            priceRow.classList.add("row");
            container.appendChild(priceRow);

            let priceCol = document.createElement("div");
            priceCol.classList.add("col");
            priceRow.appendChild(priceCol);

            let priceContainer = document.createElement("div");
            priceContainer.classList.add("item-table");
            priceCol.appendChild(priceContainer);

            let header = document.createElement('div');
            header.classList.add("header");
            priceContainer.appendChild(header);

            let titleDiv = document.createElement("div");
            titleDiv.classList.add("title");
            let parsed = key.replace("Cpp", "").slice(0, -2);
            titleDiv.innerHTML = `${parsed.slice(-1)}CPP ${parsed.slice(0, -1).toUpperCase()}:`;
            header.appendChild(titleDiv);

            let table = document.createElement("div");
            table.classList.add("table");
            priceContainer.appendChild(table);

            let headingRow = document.createElement('div');
            headingRow.classList.add("heading");
            table.appendChild(headingRow);

            let quarterHeading = document.createElement("div");
            quarterHeading.classList.add("column");
            quarterHeading.innerHTML = "Quarter #";
            headingRow.appendChild(quarterHeading);

            let startDateHeading = document.createElement("div");
            startDateHeading.classList.add("column");
            startDateHeading.innerHTML = "Start Date";
            headingRow.appendChild(startDateHeading);

            let endDateHeading = document.createElement("div");
            endDateHeading.classList.add("column");
            endDateHeading.innerHTML = "End Date";
            headingRow.appendChild(endDateHeading);

            let priceHeading = document.createElement("div");
            priceHeading.classList.add("column");
            priceHeading.innerHTML = "Price";
            headingRow.appendChild(priceHeading);

            let tableRows = document.createElement("div");
            tableRows.classList.add("rows");
            table.appendChild(tableRows);

            prices[key].forEach(price => {
                let tableRow = document.createElement("div");
                tableRow.classList.add("row");
                tableRows.appendChild(tableRow);

                let quarterCol = document.createElement("div");
                quarterCol.classList.add("cell");
                quarterCol.innerHTML = price.quarter;
                tableRow.appendChild(quarterCol);

                let startDateCol = document.createElement("div");
                startDateCol.classList.add("cell");
                startDateCol.innerHTML = new Date(price.startDate).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' });
                tableRow.appendChild(startDateCol);

                let endDateCol = document.createElement("div");
                endDateCol.classList.add("cell");
                endDateCol.innerHTML = new Date(price.endDate).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' });
                tableRow.appendChild(endDateCol);

                let priceCol = document.createElement("div");
                priceCol.classList.add("cell");
                priceCol.innerHTML = `$ ${price.price.toFixed(2)}`;
                tableRow.appendChild(priceCol);
            })
        }
    }

    private async setCompanyPDF() {
        let name = document.querySelector(".pix-display.EComplianceLocationName") as HTMLDivElement;
        if (this.data.eComplianceLocationName != undefined) {
            name.innerHTML = this.data.eComplianceLocationName;
        }

        let attention = document.querySelector(".pix-display.EComplianceLocationAttention") as HTMLDivElement;
        if (this.data.eComplianceLocationAttention != undefined) {
            attention.innerHTML = this.data.eComplianceLocationAttention;
        }

        let phone = document.querySelector(".pix-display.EComplianceLocationPhone") as HTMLDivElement;
        if (this.data.eComplianceLocationPhone != undefined) {
            phone.innerHTML = this.data.eComplianceLocationPhone;
        }

        let address1 = document.querySelector(".pix-display.EComplianceLocationAddress1") as HTMLDivElement;
        if (this.data.eComplianceLocationAddress1 != undefined) {
            address1.innerHTML = this.data.eComplianceLocationAddress1;
        }

        let address2 = document.querySelector(".pix-display.EComplianceLocationAddress2") as HTMLDivElement;
        if (this.data.eComplianceLocationAddress2 != undefined) {
            address2.innerHTML = this.data.eComplianceLocationAddress2;
        }

        let city = document.querySelector(".pix-display.EComplianceLocationCity") as HTMLDivElement;
        if (this.data.eComplianceLocationCity != undefined) {
            city.innerHTML = this.data.eComplianceLocationCity;
        }

        let state = document.querySelector(".pix-display.EComplianceLocationState") as HTMLDivElement;
        if (this.data.eComplianceLocationState != undefined) {
            state.innerHTML = this.data.eComplianceLocationState;
        }

        let zip = document.querySelector(".pix-display.EComplianceLocationZip") as HTMLDivElement;
        if (this.data.eComplianceLocationZip != undefined) {
            zip.innerHTML = this.data.eComplianceLocationZip;
        }

        let renewalDate = document.querySelector(".pix-display.CPDFRenewalDate") as HTMLDivElement;
        if (this.data.telecommuteRenewalDate != undefined) {
            renewalDate.innerHTML = new Date(this.data.telecommuteRenewalDate).toLocaleDateString('en-US', {
                day: '2-digit',
                month: '2-digit',
                year: 'numeric',
            });
        }

        let renewalYears = document.querySelector(".pix-display.RenewalYears") as HTMLDivElement;
        if (this.data.telecommuteRenewalYears) {
            renewalYears.innerHTML = this.data.telecommuteRenewalYears;
        }

        let addressGroup = document.querySelector(".pix-display.EComplianceLocationAddressGroup") as HTMLDivElement;
        if (this.data.eComplianceLocationAddressGroupId != undefined) {
            addressGroup.innerHTML = this.data.addressGroups.find(ag => ag.addressGroupId === this.data.eComplianceLocationAddressGroupId)?.name || '';
        }

        let purchaseOrder = document.querySelector(".pix-display.EComplianceLocationPurchaseOrder") as HTMLDivElement;
        if (this.data.eComplianceLocationPurchaseOrder != undefined) {
            purchaseOrder.innerHTML = this.data.eComplianceLocationPurchaseOrder;
        }

        let englishStates = document.querySelector(".pix-display.PDFEnglishStates") as HTMLDivElement;
        let englishStatesTotal = document.querySelector(".PDFEnglishStatesTotal") as HTMLDivElement;
        let englishStatesCount = 0;
        if (this.data.telecommuteStates === undefined || this.data.telecommuteStates == '') {
            englishStates.innerHTML = "None";
        }
        else {
            const statesArray = this.data.telecommuteStates.split(",");

            let statesHTML = "";

            for (const i in statesArray) {

                if (statesArray[i] === "ALLUSEN") {
                    statesHTML += "All US English (TCPKG1)</br>";
                } else if (statesArray[i] === "GU") {
                    englishStatesCount++;

                    statesHTML += "Guam";
                }
                else {
                    englishStatesCount++;

                    var stateText = this.stateList.find(x => x.value == statesArray[i]);
                    statesHTML += stateText.text + "</br>";
                }

            }

            englishStates.innerHTML = statesHTML;

            document.querySelector(".entity-extra").innerHTML = "** E-Compliance Customer **";
        }
        englishStatesTotal.innerHTML += ` ${englishStatesCount}`;

        let spanishStates = document.querySelector(".pix-display.PDFSpanishStates") as HTMLDivElement;
        let spanishStatesTotal = document.querySelector(".PDFSpanishStatesTotal") as HTMLDivElement;
        let spanishStatesCount = 0;
        if (this.data.telecommuteStatesSpanish === undefined || this.data.telecommuteStatesSpanish == '') {
            spanishStates.innerHTML = "None";
        }
        else {
            const statesArray = this.data.telecommuteStatesSpanish.split(",");

            let statesHTML = "";

            for (const i in statesArray) {

                if (statesArray[i] === "ALLUS") {
                    statesHTML += "All US Spanish (TCPKG1SP)</br>";
                }
                else {
                    spanishStatesCount++;

                    var stateText = this.stateList.find(x => x.value == statesArray[i]);
                    statesHTML += stateText.text + "</br>";
                }
            }

            spanishStates.innerHTML = statesHTML;

            document.querySelector(".entity-extra").innerHTML = "** E-Compliance Customer **";
        }
        spanishStatesTotal.innerHTML += ` ${spanishStatesCount}`;

        let englishProvinces = document.querySelector(".pix-display.PDFEnglishProvinces") as HTMLDivElement;
        let englishProvincesTotal = document.querySelector(".PDFEnglishProvincesTotal") as HTMLDivElement;
        let englishProvincesCount = 0;
        if (this.data.telecommuteProvinces === undefined || this.data.telecommuteProvinces == '') {
            englishProvinces.innerHTML = "None";
        }
        else {
            const statesArray = this.data.telecommuteProvinces.split(",");

            let statesHTML = "";

            for (const i in statesArray) {

                if (statesArray[i] === "ALLCAEN") {
                    statesHTML += "All Canada English (TCPKG1CAN)</br>";
                }
                else {
                    englishProvincesCount++;

                    var stateText = this.provincesList.find(x => x.value == statesArray[i]);
                    statesHTML += stateText.text + "</br>";
                }

            }

            englishProvinces.innerHTML = statesHTML;

            document.querySelector(".entity-extra").innerHTML = "** E-Compliance Customer **";
        }
        englishProvincesTotal.innerHTML += ` ${englishProvincesCount}`;

        let englishProvincesFrench = document.querySelector(".pix-display.PDFFrenchProvinces") as HTMLDivElement;
        let englishProvincesFrenchTotal = document.querySelector(".PDFFrenchProvincesTotal") as HTMLDivElement;
        let englishProvincesFrenchCount = 0;
        if (this.data.telecommuteProvincesFrench === undefined || this.data.telecommuteProvincesFrench == '') {
            englishProvincesFrench.innerHTML = "None";
        }
        else {
            const statesArray = this.data.telecommuteProvincesFrench.split(",");

            let statesHTML = "";

            for (const i in statesArray) {

                if (statesArray[i] === "ALLCA") {
                    statesHTML += "All Canada French</br>";
                }
                else {
                    englishProvincesFrenchCount++;

                    var stateText = this.provincesList.find(x => x.value == statesArray[i]);
                    statesHTML += stateText.text + "</br>";
                }
            }

            englishProvincesFrench.innerHTML = statesHTML;

            document.querySelector(".entity-extra").innerHTML = "** E-Compliance Customer **";
        }
        englishProvincesFrenchTotal.innerHTML += ` ${englishProvincesFrenchCount}`;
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

                            await this.getRecentShipments();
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

    private setEditPricingButtonRedirect(button: HTMLButtonElement) {
        button.addEventListener("click", (evt) => {
            window.location.href = "/customers/" + this.data.customerId + "/pricing";
        });
    }

    private async setAddressGroups() {
        this.addressGroupsGridOptions.api.setRowData(this.data.addressGroups);
    }
}



class CustomerEdit {
    private data: any;
    private isCpp: boolean;
    private defaultPlanYear: HTMLSelectElement;
    private subscriptionEndDate: HTMLInputElement;
    private isDistributor: HTMLInputElement;
    private isProRated: HTMLInputElement;
    private systemOrigin: HTMLSelectElement;
    private validateButton: HTMLButtonElement;
    private validationMessage: HTMLDivElement;
    private fileInput: HTMLInputElement;

    constructor(data: any, system: string) {
        this.data = data;
        this.isCpp = system === "cpp";
        this.init();
    }

    private init(): void {
        app.common.editors.Enable();
        app.common.SaveEventCallback = () => this.save();

        app.common.EnableGlobalHandling("Customer", "customerId", "name", "customers");
        app.common.HandleDeletions();
        app.common.HandleAdditions();
        app.common.HandleEdits();

        if (app.data.routing.action == "create") {
            this.validateButton = document.getElementById("validate-button") as HTMLButtonElement;
            this.validationMessage = document.getElementById("validationMessage") as HTMLDivElement;
            this.fileInput = document.getElementById("file") as HTMLInputElement;

            this.fileInput.addEventListener('change', (evt) => {
                this.fileInput.classList.remove("invalid");

                if (this.fileInput.value === "") {
                    this.validateButton.disabled = true;
                    this.validationMessage.innerHTML = "";
                }
                else {
                    this.validateButton.disabled = false;
                    this.validationMessage.innerHTML = "";
                }
            });

            this.validateButton.addEventListener('click', (evt) => {
                evt.preventDefault();

                this.validateFile();
            });
        }

        app.common.AppendDataToSubmitCallback = (entity) => {
            if (app.data.routing.action === "create") {
                if (this.data.initialLocations && this.data.initialLocations.length > 0)
                    entity.initialLocations = this.data.initialLocations;
            }

            return entity;
        }

        this.defaultPlanYear = document.getElementById("defaultPlanYear") as HTMLSelectElement;
        this.isDistributor = document.getElementById("isDistributor") as HTMLInputElement;
        this.isProRated = document.getElementById("isProRated") as HTMLInputElement;
        this.subscriptionEndDate = document.getElementById("subscriptionEndDate") as HTMLInputElement;
        this.systemOrigin = document.getElementById("systemOrigin") as HTMLSelectElement;

        flatpickr(this.subscriptionEndDate, {
            dateFormat: "m/d/Y",
            monthSelectorType: "static",
            allowInput: true
        });


        app.common.CustomValidationCallback = () => {
            if (this.systemOrigin.value === "0") {
                if (this.isDistributor.value !== "True" && !this.defaultPlanYear.value) {
                    this.defaultPlanYear.classList.add("invalid");
                    app.common.messages.Add("errors", "Default Plan Year", "The default plan year cannot be blank");

                    return false;
                }
                if (this.isProRated.value === "True" && !this.subscriptionEndDate.value) {
                    this.subscriptionEndDate.classList.add("invalid");
                    app.common.messages.Add("errors", "Subscription End Date", "The subscription end date cannot be blank");

                    return false;
                }
            }

            return true;
        }

        if (app.data.routing.action == "edit") {
            if (!this.data.active) {
                let deleteButton = document.getElementById("delete-button") as HTMLButtonElement;
                deleteButton.style.display = "none";

                let activateButton = document.getElementById("reactivate-button") as HTMLButtonElement;
                activateButton.style.display = "inline-block";

                activateButton.addEventListener('click', (evt) => {
                    evt.preventDefault();

                    this.reactivateCustomer();
                });
            }
        } 
    }



    private async save(): Promise<void> {
        await axios.get(app.data.config.baseUrl + 'update-cache/customers');
        await axios.get(app.data.config.baseUrl + 'update-cache/customerscpp');
        await axios.get(app.data.config.baseUrl + 'update-cache/sales-reps');
    }

    private async reactivateCustomer(): Promise<void> {
        const result =
            await axios.post(app.data.config.apiUrl + 'customers/' + this.data.customerId + '/reactivate')
                .then(async (response) => {
                    if (response.status === 204) {
                        let message = "Customer updated SUCCESSFULLY";
                        app.notifications.Queue({ type: Notifications.Type.Success, text: message });

                        await axios.get(app.data.config.baseUrl + 'update-cache/customers');
                        await axios.get(app.data.config.baseUrl + 'update-cache/customerscpp');

                        window.location.href = "/customers/" + this.data.customerId;
                    }
                    else {
                        app.notifications.Show({ type: Notifications.Type.Error, text: "Error saving customer" });
                    }
                })
                .catch((error) => {
                    app.notifications.Show({ type: Notifications.Type.Error, text: "Error saving customer" });
                });

    }

    private async validateFile() {

        let addresses = [];
        let formData = new FormData();
        formData.append("csv", this.fileInput.files[0]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/locations/0/validate', formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        }).then((response) => {
            if (response.status === 200) {
                addresses = response.data;

                let failed = addresses.filter(x => x.isValid === false);

                if (failed.length === 0 && addresses.length > 0) {
                    this.validateButton.disabled = true;
                    this.data.initialLocations = addresses;

                    this.validationMessage.innerHTML = "File Valid!";
                    this.validationMessage.style.color = "#578925";

                    app.common.OtherEditorsChangingState = true;
                    app.common.RaiseDirtyEvent();
                }
                else {
                    this.data.initialLocations = [];

                    if (addresses.length === 0) {
                        alert("The CSV file was empty");
                    }
                    else {
                        let message = "The following records are not valid:\n";
                        for (let i = 0; i < addresses.length; i++) {
                            if (addresses[i].isValid === false) {
                                message += "Row " + (i + 1).toString() + " : " + addresses[i].validationMessage + "\n";
                            }
                        }
                        alert(message);
                    }
                    this.validationMessage.innerHTML = "File is NOT Valid!";
                    this.validationMessage.style.color = "red";
                }
            }
            else {
                console.log("bad request");
            }
        }).catch((error) => {

            console.log(error.response.data);
        });
    }
}



class CustomerEditOrigin {
    private data: any;

    private customerSelect: HTMLSelectElement;
    private toggleButton: HTMLButtonElement;

    constructor(data: any) {
        this.init();
    }

    private init(): void {
        app.common.HideButton("goback");

        this.customerSelect = document.getElementById("id") as HTMLSelectElement;
        this.toggleButton = document.getElementById("toggle-button") as HTMLButtonElement;

        this.customerSelect.setAttribute("value", "");
        this.customerSelect.setAttribute("data-old-value", "");

        new SlimSelect({
            select: this.customerSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        this.customerSelect.addEventListener('change', (evt) => {
            if (this.customerSelect.value) {
                this.toggleButton.disabled = false;
            } else {
                this.toggleButton.disabled = true;
            }
        });

        this.toggleButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.toggleOrigin();
        });
    }

    private async toggleOrigin() {
        await axios.patch(app.data.config.apiUrl + 'customers/' + this.customerSelect.value + '/system-origin')
            .then(async (response) => {
                if (response.status === 204) {
                    app.notifications.Queue({ type: Notifications.Type.Success, text: "Customer system origin updated successfully" });

                    await axios.get(app.data.config.baseUrl + 'update-cache/customerscpp');
                    await axios.get(app.data.config.baseUrl + 'update-cache/customersmulti');

                    window.location.reload();
                }
                else {
                    app.notifications.Show({ type: Notifications.Type.Error, text: "Error updating customer" });
                }
            })
            .catch((error) => {
                app.notifications.Show({ type: Notifications.Type.Error, text: "Error updating customer" });
            });
    }
}



class CustomerPricing {
    private data: any;
    private pricingGrid: CustomComponents.PricingGrid;
    private selectList: any;

    constructor(data: any, selectList: any) {
        this.data = data;
        this.selectList = selectList;
        this.init();
    }

    private init(): void {
        app.common.editors.Enable();

        app.common.SaveEventCallback = () => this.save();
        app.common.SaveSuccessEventCallback = () => this.saveSuccess();

        this.pricingGrid = new CustomComponents.PricingGrid(
            document.getElementById("pricing-grid-container") as HTMLDivElement,
            {
                mode: "editable",
                title: "Items"
            }
        );

        this.pricingGrid.selectItems = this.selectList;
        this.pricingGrid.items = this.data.pricing.items;

        this.pricingGrid.onItemsChanged(action => {
            app.common.OtherEditorsChangingState = true;
            app.common.RaiseDirtyEvent();
        });
    }

    private ValidateInput(elem: HTMLInputElement): boolean {
        elem.classList.remove("invalid");

        if (elem.getAttribute("required") === "True") {
            if (elem.value.trim().length <= 0) {
                elem.classList.add("invalid");
                app.common.messages.Add("errors", "Price", "You must enter a price");
                return false;
            }
        }

        if (elem.getAttribute("minlength") != null) {
            let len = parseInt(elem.getAttribute("minlength"));
            if (elem.value.length < len) {
                elem.classList.add("invalid");
                app.common.messages.Add("errors", "Price", "You must enter a price");
                return false;
            }
        }


        if (isNaN(parseFloat(elem.value))) {
            app.common.messages.Add("errors", "Price", "The price field must be a number");
            elem.classList.add("invalid");
            return false;

        }

        if (parseFloat(elem.value) < 0) {
            app.common.messages.Add("errors", "Price", "The price field must be greater than 0");
            elem.classList.add("invalid");
            return false;

        }

        if (parseFloat(elem.value) >= 9999.99) {
            app.common.messages.Add("errors", "Price", "The price field must be less than 10000");
            elem.classList.add("invalid");
            return false;
        }

        return true;
    }

    private async save(): Promise<void> {
        let json = {} as any;
        json.items = [] as any;

        let allValid = true;

        app.common.messages.Hide("errors");

        json.customerId = this.data.customerId;

        let pricing = document.getElementById("pricing.fed1yr") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.fed1yr = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.cpp501yr") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.cpp501yr = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.cpp601yr") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.cpp601yr = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.cpp801yr") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.cpp801yr = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.fed2yr") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.fed2yr = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.cpp502yr") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.cpp502yr = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.cpp602yr") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.cpp602yr = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.cpp802yr") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.cpp802yr = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.fed3yr") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.fed3yr = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.cpp503yr") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.cpp503yr = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.cpp603yr") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.cpp603yr = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.cpp803yr") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.cpp803yr = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.newOrderShippingCost") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.newOrderShippingCost = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.replacementShippingCost") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.replacementShippingCost = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.preorder") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.preorder = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.preOrderShippingCost") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.preOrderShippingCost = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.canadianShippingCost") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.canadianShippingCost = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.canadianRevisionCost") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.canadianRevisionCost = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.eComplianceSingle") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.eComplianceSingle = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.eComplianceAllUs") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.eComplianceAllUS = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        pricing = document.getElementById("pricing.eComplianceAllCa") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.eComplianceAllCA = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }
        
        pricing = document.getElementById("pricing.replacement50") as HTMLInputElement;
        if (this.ValidateInput(pricing)) {
            json.replacement50 = pricing.value;
        }
        else {
            app.common.messages.Show("errors");
            return;
        }

        if (!this.pricingGrid.isEditing) {
            app.common.messages.Add("errors", "Items", "You must finish entering your item before saving this record");
            app.common.messages.Show("errors");
            return;
        }

        let itemJSON = this.pricingGrid.getCreateJSON();

        for (const item of itemJSON) {
            json.items.push(item);
        }

        this.submitEdits(json);
    }

    private async saveSuccess(): Promise<void> {
        //const locations = await axios.get(app.data.config.apiUrl + 'fulfillment/' + this.actionType);
        //this.data = locations.data;
    }


    private async submitEdits(json: any): Promise<void> {
        const result =
            await axios.post(app.data.config.apiUrl + 'customers/' + this.data.customerId + '/pricing', json)
                .then((response) => {
                    if (response.status === 204) {
                        let message = "Pricing updated SUCCESSFULLY";
                        app.notifications.Queue({ type: Notifications.Type.Success, text: message });

                        window.location.href = "/customers/" + this.data.customerId;                     
                    }
                    else {
                        app.notifications.Show({ type: Notifications.Type.Error, text: "Error saving pricing" });
                    }
                })
                .catch((error) => {
                    app.notifications.Show({ type: Notifications.Type.Error, text: "Error saving pricing" });
                });

    }
}



class CustomerCompanyPDF {
    private data: any;
    private nameInput: HTMLInputElement;
    private attentionInput: HTMLInputElement;
    private phoneInput: HTMLInputElement;
    private address1Input: HTMLInputElement;
    private address2Input: HTMLInputElement;
    private cityInput: HTMLInputElement;
    private stateSelect: HTMLSelectElement;
    private zipInput: HTMLInputElement;
    private addressGroupSelect: HTMLSelectElement;
    private purchaseOrderInput: HTMLInputElement;
    private selectEnglish: HTMLSelectElement;
    private multiSelect: any;
    private selectSpanish: HTMLSelectElement;
    private multiSelect2: any;
    private selectProvinceEnglish: HTMLSelectElement;
    private multiSelect3: any;
    private selectProvinceFrench: HTMLSelectElement;
    private multiSelect4: any;
    private areEnglishItemsChanged: boolean;
    private areSpanishItemsChanged: boolean;
    private areEnglishProvincesChanged: boolean;
    private areFrenchProvincesChanged: boolean;
    private renewalDate: HTMLInputElement;
    private renewalYearsSelect: HTMLSelectElement;

    private selectAllButton: HTMLButtonElement;
    private selectAllSpanishButton: HTMLButtonElement;
    private selectAllProvincesButton: HTMLButtonElement;
    private selectAllFrenchProvincesButton: HTMLButtonElement;

    constructor(data: any, selectList: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        app.common.editors.Enable();

        app.common.SaveEventCallback = () => this.save();
        app.common.SaveSuccessEventCallback = () => this.saveSuccess();

        this.nameInput = document.getElementById("eComplianceLocationName") as HTMLInputElement;
        this.attentionInput = document.getElementById("eComplianceLocationAttention") as HTMLInputElement;
        this.phoneInput = document.getElementById("eComplianceLocationPhone") as HTMLInputElement;
        this.address1Input = document.getElementById("eComplianceLocationAddress1") as HTMLInputElement;
        this.address2Input = document.getElementById("eComplianceLocationAddress2") as HTMLInputElement;
        this.cityInput = document.getElementById("eComplianceLocationCity") as HTMLInputElement;
        this.stateSelect = document.getElementById("eComplianceLocationState") as HTMLSelectElement;
        this.zipInput = document.getElementById("eComplianceLocationZip") as HTMLInputElement;
        this.renewalDate = document.getElementById("telecommuteRenewalDate") as HTMLInputElement;
        this.renewalYearsSelect = document.getElementById("telecommuteRenewalYears") as HTMLSelectElement;
        this.addressGroupSelect = document.getElementById("eComplianceLocationAddressGroupId") as HTMLSelectElement;
        this.purchaseOrderInput = document.getElementById("eComplianceLocationPurchaseOrder") as HTMLInputElement;

        flatpickr(this.renewalDate, {
            //defaultDate: d.toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }),
            dateFormat: "m/d/Y",
            monthSelectorType: "static",
            allowInput: true
        });

        this.selectEnglish = document.getElementById("itemsSelectEnglish") as HTMLSelectElement;
        if (typeof this.data.telecommuteStates !== 'undefined') {
            for (let i = 0; i < this.selectEnglish.options.length; i++) {
                let opt = this.selectEnglish.options[i] as HTMLOptionElement;

                let states = this.data.telecommuteStates.split(",");

                for (let z = 0; z < states.length; z++) {
                    if (states[z] === opt.value) {
                        opt.selected = true;
                        break;
                    }
                }
            }
        }

        this.selectEnglish.addEventListener("change", (evt) => {
            app.common.OtherEditorsChangingState = true;
            app.common.RaiseDirtyEvent();
            this.multiSelect.classList.remove("invalid");

            this.areEnglishItemsChanged = true;
        });

        this.multiSelect = multi(this.selectEnglish, {
            enable_search: true,
            non_selected_header: "Available States",
            selected_header: "Selected States"
        });


        this.selectAllButton = document.getElementById("add-all-states-button") as HTMLButtonElement;
        this.selectAllButton.addEventListener("click", () => {
            for (let i = 1; i < this.selectEnglish.options.length; i++) {
                let opt = this.selectEnglish.options[i] as HTMLOptionElement;
                opt.selected = true;
            }

            var event = new Event('change');
            this.selectEnglish.dispatchEvent(event);
        });




        this.selectSpanish = document.getElementById("itemsSelectSpanish") as HTMLSelectElement;
        if (typeof this.data.telecommuteStatesSpanish !== 'undefined') {
            for (let i = 0; i < this.selectSpanish.options.length; i++) {
                let opt = this.selectSpanish.options[i] as HTMLOptionElement;

                let states = this.data.telecommuteStatesSpanish.split(",");

                for (let z = 0; z < states.length; z++) {
                    if (states[z] === opt.value) {
                        opt.selected = true;
                        break;
                    }
                }
            }
        }

        this.selectSpanish.addEventListener("change", (evt) => {
            app.common.OtherEditorsChangingState = true;
            app.common.RaiseDirtyEvent();
            this.multiSelect2.classList.remove("invalid");

            this.areSpanishItemsChanged = true;
        });

        this.multiSelect2 = multi(this.selectSpanish, {
            enable_search: true,
            non_selected_header: "Available States",
            selected_header: "Selected States"
        });

        this.selectAllSpanishButton = document.getElementById("add-all-spanish-states-button") as HTMLButtonElement;
        this.selectAllSpanishButton.addEventListener("click", () => {
            for (let i = 1; i < this.selectSpanish.options.length; i++) {
                let opt = this.selectSpanish.options[i] as HTMLOptionElement;
                opt.selected = true;
            }

            var event = new Event('change');
            this.selectSpanish.dispatchEvent(event);
        });



        this.selectProvinceEnglish = document.getElementById("provinceSelectEnglish") as HTMLSelectElement;
        if (typeof this.data.telecommuteProvinces !== 'undefined') {
            for (let i = 0; i < this.selectProvinceEnglish.options.length; i++) {
                let opt = this.selectProvinceEnglish.options[i] as HTMLOptionElement;

                let states = this.data.telecommuteProvinces.split(",");

                for (let z = 0; z < states.length; z++) {
                    if (states[z] === opt.value) {
                        opt.selected = true;
                        break;
                    }
                }
            }
        }

        this.selectProvinceEnglish.addEventListener("change", (evt) => {
            app.common.OtherEditorsChangingState = true;
            app.common.RaiseDirtyEvent();
            this.multiSelect3.classList.remove("invalid");

            this.areEnglishProvincesChanged = true;
        });

        this.multiSelect3 = multi(this.selectProvinceEnglish, {
            enable_search: true,
            non_selected_header: "Available Provinces",
            selected_header: "Selected Provinces"
        });


        this.selectAllProvincesButton = document.getElementById("add-all-provinces-button") as HTMLButtonElement;
        this.selectAllProvincesButton.addEventListener("click", () => {
            for (let i = 1; i < this.selectProvinceEnglish.options.length; i++) {
                let opt = this.selectProvinceEnglish.options[i] as HTMLOptionElement;
                opt.selected = true;
            }

            var event = new Event('change');
            this.selectProvinceEnglish.dispatchEvent(event);
        });


        this.selectProvinceFrench = document.getElementById("provinceSelectFrench") as HTMLSelectElement;
        if (typeof this.data.telecommuteProvincesFrench !== 'undefined') {
            for (let i = 0; i < this.selectProvinceFrench.options.length; i++) {
                let opt = this.selectProvinceFrench.options[i] as HTMLOptionElement;

                let states = this.data.telecommuteProvincesFrench.split(",");

                for (let z = 0; z < states.length; z++) {
                    if (states[z] === opt.value) {
                        opt.selected = true;
                        break;
                    }
                }
            }
        }

        this.selectProvinceFrench.addEventListener("change", (evt) => {
            app.common.OtherEditorsChangingState = true;
            app.common.RaiseDirtyEvent();
            this.multiSelect4.classList.remove("invalid");

            this.areFrenchProvincesChanged = true;
        });

        this.multiSelect4 = multi(this.selectProvinceFrench, {
            enable_search: true,
            non_selected_header: "Available Provinces",
            selected_header: "Selected Provinces"
        });


        this.selectAllFrenchProvincesButton = document.getElementById("add-all-french-provinces-button") as HTMLButtonElement;
        this.selectAllFrenchProvincesButton.addEventListener("click", () => {
            for (let i = 0; i < this.selectProvinceFrench.options.length; i++) {
                let opt = this.selectProvinceFrench.options[i] as HTMLOptionElement;
                opt.selected = true;
            }

            var event = new Event('change');
            this.selectProvinceFrench.dispatchEvent(event);
        });
    }

    private Validate(): boolean {
        let valid = true;

        this.nameInput.classList.remove("invalid");
        this.address1Input.classList.remove("invalid");
        this.cityInput.classList.remove("invalid");
        this.stateSelect.classList.remove("invalid");
        this.zipInput.classList.remove("invalid");
        this.renewalDate.classList.remove("invalid");
        this.renewalYearsSelect.classList.remove("invalid");

        if (this.nameInput.value.trim().length <= 0) {
            app.common.messages.Add("errors", "Name", "The name field cannot be blank");
            this.nameInput.classList.add("invalid");
            valid = false;
        }

        if (this.address1Input.value.trim().length <= 0) {
            app.common.messages.Add("errors", "Address1", "The address1 field cannot be blank");
            this.address1Input.classList.add("invalid");
            valid = false;
        }

        if (this.cityInput.value.trim().length <= 0) {
            app.common.messages.Add("errors", "City", "The city field cannot be blank");
            this.cityInput.classList.add("invalid");
            valid = false;
        }

        if (this.stateSelect.value.trim().length <= 0) {
            app.common.messages.Add("errors", "State", "The state field cannot be blank");
            this.stateSelect.classList.add("invalid");
            valid = false;
        }

        if (this.zipInput.value.trim().length <= 0) {
            app.common.messages.Add("errors", "Zip", "The zip field cannot be blank");
            this.zipInput.classList.add("invalid");
            valid = false;
        }

        const isInvalidDate = (dateString) => JSON.stringify(new Date(dateString)) === 'null';

        if (this.renewalDate.value.trim().length <= 0) {
            app.common.messages.Add("errors", "Renewal Date", "The renewal date field cannot be blank");
            this.renewalDate.classList.add("invalid");
            valid = false;
        } else if (isInvalidDate(this.renewalDate.value)) {
            app.common.messages.Add("errors", "Renewal Date", "The renewal date field must have a valid date");
            this.renewalDate.classList.add("invalid");
            valid = false;
        }

        if (this.renewalYearsSelect.value.trim().length <= 0) {
            app.common.messages.Add("errors", "Renewal Years", "The renewal years field cannot be blank");
            this.renewalYearsSelect.classList.add("invalid");
            valid = false;
        }

        return valid;
    }

    private async save(): Promise<void> {
        app.common.messages.Hide("errors");

        if (!this.Validate()) {
            app.common.messages.Show("errors");
            return;
        }

        let json = [] as any;

        if (this.nameInput.value != this.nameInput.getAttribute("data-old-value")) {
            let patch = {} as any;
            patch.path = "/eComplianceLocationName";
            patch.op = "replace";
            patch.value = this.nameInput.value;
            json.push(patch);
        }

        if (this.attentionInput.value != this.attentionInput.getAttribute("data-old-value")) {
            let patch = {} as any;
            patch.path = "/eComplianceLocationAttention";
            patch.op = "replace";
            patch.value = this.attentionInput.value;
            json.push(patch);
        }

        if (this.phoneInput.value != this.phoneInput.getAttribute("data-old-value")) {
            let patch = {} as any;
            patch.path = "/eComplianceLocationPhone";
            patch.op = "replace";
            patch.value = this.phoneInput.value;
            json.push(patch);
        }

        if (this.address1Input.value != this.address1Input.getAttribute("data-old-value")) {
            let patch = {} as any;
            patch.path = "/eComplianceLocationAddress1";
            patch.op = "replace";
            patch.value = this.address1Input.value;
            json.push(patch);
        }

        if (this.address2Input.value != this.address2Input.getAttribute("data-old-value")) {
            let patch = {} as any;
            patch.path = "/eComplianceLocationAddress2";
            patch.op = "replace";
            patch.value = this.address2Input.value;
            json.push(patch);
        }

        if (this.cityInput.value != this.cityInput.getAttribute("data-old-value")) {
            let patch = {} as any;
            patch.path = "/eComplianceLocationCity";
            patch.op = "replace";
            patch.value = this.cityInput.value;
            json.push(patch);
        }

        if (this.stateSelect.value != this.stateSelect.getAttribute("data-old-value")) {
            let patch = {} as any;
            patch.path = "/eComplianceLocationState";
            patch.op = "replace";
            patch.value = this.stateSelect.value;
            json.push(patch);
        }

        if (this.zipInput.value != this.zipInput.getAttribute("data-old-value")) {
            let patch = {} as any;
            patch.path = "/eComplianceLocationZip";
            patch.op = "replace";
            patch.value = this.zipInput.value;
            json.push(patch);
        }

        if (this.renewalDate.value != this.renewalDate.getAttribute("data-old-value")) {
            let patch = {} as any;
            patch.path = "/telecommuteRenewalDate";
            patch.op = "replace";
            patch.value = this.renewalDate.value;
            json.push(patch);
        }

        if (this.renewalYearsSelect.value != this.renewalYearsSelect.getAttribute("data-old-value")) {
            let patch = {} as any;
            patch.path = "/telecommuteRenewalYears";
            patch.op = "replace";
            patch.value = this.renewalYearsSelect.value;
            json.push(patch);
        }

        if (this.addressGroupSelect.value != this.addressGroupSelect.getAttribute("data-old-value")) {
            let patch = {} as any;
            patch.path = "/eComplianceLocationAddressGroupId";
            patch.op = "replace";
            patch.value = this.addressGroupSelect.value;
            json.push(patch);
        }

        if (this.purchaseOrderInput.value != this.purchaseOrderInput.getAttribute("data-old-value")) {
            let patch = {} as any;
            patch.path = "/eComplianceLocationPurchaseOrder";
            patch.op = "replace";
            patch.value = this.purchaseOrderInput.value;
            json.push(patch);
        }

        if (this.areEnglishItemsChanged) {
            const selectedItems = [...this.selectEnglish.options].filter(option => option.selected);

            let patch = {} as any;
            patch.path = "/telecommuteStates";
            patch.op = "replace";

            let tempStates = [];
            for (const opt of selectedItems) {
                tempStates.push(opt.value);
            }

            patch.value = tempStates.join(",");

            json.push(patch);
        }

        if (this.areSpanishItemsChanged) {
            const selectedItems = [...this.selectSpanish.options].filter(option => option.selected);

            let patch = {} as any;
            patch.path = "/telecommuteStatesSpanish";
            patch.op = "replace";

            let tempStates = [];
            for (const opt of selectedItems) {
                tempStates.push(opt.value);
            }

            patch.value = tempStates.join(",");

            json.push(patch);
        }

        if (this.areEnglishProvincesChanged) {
            const selectedItems = [...this.selectProvinceEnglish.options].filter(option => option.selected);

            let patch = {} as any;
            patch.path = "/telecommuteProvinces";
            patch.op = "replace";

            let tempStates = [];
            for (const opt of selectedItems) {
                tempStates.push(opt.value);
            }

            patch.value = tempStates.join(",");

            json.push(patch);
        }

        if (this.areFrenchProvincesChanged) {
            const selectedItems = [...this.selectProvinceFrench.options].filter(option => option.selected);

            let patch = {} as any;
            patch.path = "/telecommuteProvincesFrench";
            patch.op = "replace";

            let tempStates = [];
            for (const opt of selectedItems) {
                tempStates.push(opt.value);
            }

            patch.value = tempStates.join(",");

            json.push(patch);
        }

        this.areSpanishItemsChanged = false;
        this.areEnglishItemsChanged = false;
        this.areEnglishProvincesChanged = false;
        this.areFrenchProvincesChanged = false;

        app.common.OtherEditorsChangingState = false;

        this.submitEdits(json);
    }

    private async saveSuccess(): Promise<void> {
        //const locations = await axios.get(app.data.config.apiUrl + 'fulfillment/' + this.actionType);
        //this.data = locations.data;
    }


    private async submitEdits(json: any): Promise<void> {
        const result =
            await axios.patch(app.data.config.apiUrl + 'customers/' + this.data.customerId, json)
                .then((response) => {
                    if (response.status === 204) {
                        let message = "Company PDF updated SUCCESSFULLY";
                        app.notifications.Queue({ type: Notifications.Type.Success, text: message });

                        window.location.href = "/customers/" + this.data.customerId;
                    }
                    else {
                        app.notifications.Show({ type: Notifications.Type.Error, text: "Error saving Company PDF" });
                    }
                })
                .catch((error) => {
                    app.notifications.Show({ type: Notifications.Type.Error, text: "Error saving Company PDF" });
                });

    }

}



class EmployeePDFEdit {
    private data: any;
    private renewalDate: HTMLInputElement;
    private selectEnglish: HTMLSelectElement;
    private multiSelect: any;
    private selectSpanish: HTMLSelectElement;
    private multiSelect2: any;
    private areEnglishItemsChanged: boolean;
    private areSpanishItemsChanged: boolean;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        let customerSelect = document.getElementById("customerId") as HTMLSelectElement;

        customerSelect.disabled = true;

        this.renewalDate = document.getElementById("renewalDate") as HTMLInputElement;
        flatpickr(this.renewalDate, {
            //defaultDate: d.toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }),
            dateFormat: "m/d/Y",
            monthSelectorType: "static",
            allowInput: true
        });

        this.selectEnglish = document.getElementById("itemsSelectEnglish") as HTMLSelectElement;
        if (typeof this.data.pdfStates !== 'undefined') {
            for (let i = 0; i < this.selectEnglish.options.length; i++) {
                let opt = this.selectEnglish.options[i] as HTMLOptionElement;

                let states = this.data.pdfStates.split(",");

                for (let z = 0; z < states.length; z++) {
                    if (states[z] === opt.value) {
                        opt.selected = true;
                        break;
                    }
                }
            }
        }

        this.selectEnglish.addEventListener("change", (evt) => {
            app.common.OtherEditorsChangingState = true;
            app.common.RaiseDirtyEvent();
            this.multiSelect.classList.remove("invalid");

            this.areEnglishItemsChanged = true;
        });

        this.multiSelect = multi(this.selectEnglish, {
            enable_search: true,
            non_selected_header: "Available States",
            selected_header: "Selected States"
        });



        this.selectSpanish = document.getElementById("itemsSelectSpanish") as HTMLSelectElement;
        if (typeof this.data.pdfStatesSpanish !== 'undefined') {
            for (let i = 0; i < this.selectSpanish.options.length; i++) {
                let opt = this.selectSpanish.options[i] as HTMLOptionElement;

                let states = this.data.pdfStatesSpanish.split(",");

                for (let z = 0; z < states.length; z++) {
                    if (states[z] === opt.value) {
                        opt.selected = true;
                        break;
                    }
                }
            }
        }

        this.selectSpanish.addEventListener("change", (evt) => {
            app.common.OtherEditorsChangingState = true;
            app.common.RaiseDirtyEvent();
            this.multiSelect2.classList.remove("invalid");

            this.areSpanishItemsChanged = true;
        });

        this.multiSelect2 = multi(this.selectSpanish, {
            enable_search: true,
            non_selected_header: "Available States",
            selected_header: "Selected States"
        });


        app.common.editors.Enable();

        app.common.EnableGlobalHandling("CustomerEmployeePDF", "employeePdfId", "email", "employee-pdfs");
        app.common.HandleDeletions();
        app.common.HandleAdditions();
        app.common.HandleEdits();
        app.common.IgnoreCreateRedirects = true;
        app.common.SaveSuccessEventCallback = () => this.saveSuccess();

        app.common.AppendDataToSubmitCallback = (entity) => {
            const selectedItemsEnglish = [...this.selectEnglish.options].filter(option => option.selected);
            if (app.data.routing.action === "create") {
                let tempStates = [];
                for (const opt of selectedItemsEnglish) {
                    tempStates.push(opt.value);
                }
                entity.pdfStates = tempStates.join(",");
            }
            else if (app.data.routing.action === "edit") {
                if (this.areEnglishItemsChanged) {
                    let patch = {} as any;
                    patch.path = "/pdfStates";
                    patch.op = "replace";
                    let tempStates = [];
                    for (const opt of selectedItemsEnglish) {
                        tempStates.push(opt.value);
                    }
                    patch.value = tempStates.join(",");
                    entity.push(patch);
                }
                this.areEnglishItemsChanged = false;
                app.common.OtherEditorsChangingState = false;
            }

            const selectedItemsSpanish = [...this.selectSpanish.options].filter(option => option.selected);
            if (app.data.routing.action === "create") {
                let tempStates = [];
                for (const opt of selectedItemsSpanish) {
                    tempStates.push(opt.value);
                }
                entity.pdfStatesSpanish = tempStates.join(",");
            }
            else if (app.data.routing.action === "edit") {
                if (this.areSpanishItemsChanged) {
                    let patch = {} as any;
                    patch.path = "/pdfStatesSpanish";
                    patch.op = "replace";
                    let tempStates = [];
                    for (const opt of selectedItemsSpanish) {
                        tempStates.push(opt.value);
                    }
                    patch.value = tempStates.join(",");
                    entity.push(patch);
                }
                this.areSpanishItemsChanged = false;
                app.common.OtherEditorsChangingState = false;
            }

            return entity;
        };
    }

    private async saveSuccess(): Promise<void> {
        let message = "Employee PDF updated SUCCESSFULLY";
        app.notifications.Queue({ type: Notifications.Type.Success, text: message });

        window.location.href = "/customers/" + this.data.customerId;
    }
}



class EmployeePDFEmail {
    private data: any;
    private emailInput: HTMLTextAreaElement;

    constructor(data: any, selectList: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        app.common.editors.Enable();

        app.common.SaveEventCallback = () => this.save();

        this.emailInput = document.getElementById("employeePdfEmail") as HTMLTextAreaElement;
    }

    private async save(): Promise<void> {
        let json = {} as any;

        let allValid = true;

        app.common.messages.Hide("errors");

        json.customerId = this.data.customerId;
        json.emailText = this.emailInput.value;

        this.submitEdits(json);
    }

    private async submitEdits(json: any): Promise<void> {
        const result =
            await axios.post(app.data.config.apiUrl + 'customers/' + this.data.customerId + '/employee-pdf-email', json)
                .then((response) => {
                    if (response.status === 204) {
                        let message = "Email updated SUCCESSFULLY";
                        app.notifications.Queue({ type: Notifications.Type.Success, text: message });

                        window.location.href = "/customers/" + this.data.customerId;
                    }
                    else {
                        app.notifications.Show({ type: Notifications.Type.Error, text: "Error saving email" });
                    }
                })
                .catch((error) => {
                    app.notifications.Show({ type: Notifications.Type.Error, text: "Error saving email" });
                });

    }
}