
class MultiOrderQuoteSearch {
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
                headerName: "Quote #",
                field: "quoteNumber",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Name",
                field: "name"
            },
            {
                headerName: "Email",
                field: "email",
                suppressSizeToFit: true,
                width: 300
            },
            {
                headerName: "Status",
                field: "status",
                suppressSizeToFit: true,
                width: 130,
                cellRenderer: function (params) {
                    if (params.value === 1) {
                        return 'New'
                    }
                    else if(params.value === 2) { 
                        return 'Ready To Process'
                    }
                    else if (params.value === 3) {
                            return 'Shipped'
                    }
                    else {
                        return null;
                    }
                }
            },
            {
                headerName: "Remove",
                field: "remove",
                suppressMenu: true,
                sortable: false,
                suppressColumnsToolPanel: true,
                suppressFiltersToolPanel: true,
                suppressSizeToFit: true,
                width: 75,
                cellStyle: {
                    'text-align': 'center',
                    'display': 'flex',
                    'justify-content': 'center'
                },
                cellRenderer: (params) => {
                    var btn = document.createElement('button');
                    btn.dataset.id = params.data.orderId;
                    btn.dataset.quoteNumber = params.data.quoteNumber;
                    btn.classList.add("table-button");
                    btn.innerHTML = '<div><span><svg class="table-icon red"><use xlink:href="/images/icons.svg#times"></use></svg></span></div>';
                    btn.addEventListener('click', (evt) => {
                        evt.stopPropagation();
                        evt.preventDefault();

                        let button = evt.currentTarget as HTMLButtonElement;
                        let id = button.dataset.id;
                        let quoteNumber = button.dataset.quoteNumber;

                        this.DeleteCallback(id, quoteNumber);
                    });

                    return btn;
                }
            },
        ];

        this.gridOptions = app.common.GetDefaultGridOptions();
        this.gridOptions.columnDefs = columnDefs;

        new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.onRowDoubleClicked = (row) => {
            window.location.href = "/multi-order/quotes/" + row.data.orderId + "/edit";
        };

        this.gridOptions.onRowClicked = (row) => {
            if (row.event.ctrlKey) {
                window.open("/multi-order/quotes/" + row.data.orderId + "/edit", "_blank");
            }
        }

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            placeholder: "Find by Company Name, Email Address, or Quote Number...",
            minInput: 0
        });

        this.searchInput.onReset((evt) => {
            this.executeSearch("", "1");
        });

        this.searchInput.onSearchRequested(async event => {
            this.executeSearch(event.search, "1");
        });

        if (this.data !== null) {
            this.searchInput.SetInputValue(this.data.query);
            this.executeSearch(this.data.query, "1");
        } else {
            this.executeSearch("", "1");
        }

    }

    private DeleteCallback = (orderId, quoteNumber) => {
        Swal.fire({
            title: 'Delete Confirmation',
            text: "This will delete Quote #" + quoteNumber + " and the locations/items associated with it",
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: '#df8080',
            cancelButtonColor: '#999',
            confirmButtonText: 'Yes, delete it!'
        }).then(async (result) => {
            if (result.value) {
                Swal.fire({
                    title: 'Deleting Order',
                    text: "Please wait while the order is being deleted",
                    icon: 'info',
                    showCancelButton: false,
                    showConfirmButton: false
                });
                Swal.showLoading();

                const res =
                    await axios.delete(app.data.config.apiUrl + 'multi-order/orders/' + orderId)
                        .then((response) => {
                            Swal.close();
                            if (response.status == 204) {
                                app.notifications.Show({ type: Notifications.Type.Success, text: "Quote Removed Successfully" });
                                this.executeSearch("", "1");
                            }
                            else {
                                app.notifications.Show({ type: Notifications.Type.Error, text: "Error Removing Quote" });
                            }
                        })
                        .catch((error) => {
                            app.notifications.Show({ type: Notifications.Type.Error, text: "Error Removing Quote" });

                        });
            }
        });
    }

    private async executeSearch(query: string, status: string) {
        this.searchInput.Spin(true);

        const orders = await axios.post(app.data.config.apiUrl + 'multi-order/orders/search', {
            query: query,
            status: status
        });

        this.gridOptions.api.setRowData(orders.data);

        this.searchInput.Spin(false);
    }
}



class MultiOrderOrderSearch {
    private searchInput: PixComponents.SearchInput;
    private data: any;
    private orderType: string;
    private gridOptions: any;

    constructor(data: any, orderType: string) {
        this.data = data;
        this.orderType = orderType;
        this.init();
    }

    private init(): void {
        let columnDefs = [
            {
                headerName: "Invoice #",
                field: "invoiceNumber",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Quote #",
                field: "quoteNumber",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Name",
                field: "name"
            },
            {
                headerName: "Email",
                field: "email",
                suppressSizeToFit: true,
                width: 300
            },
            {
                headerName: "Status",
                field: "status",
                suppressSizeToFit: true,
                width: 130,
                cellRenderer: function (params) {
                    if (params.value === 1) {
                        return 'New'
                    }
                    else if (params.value === 2) {
                        return 'Ready To Process'
                    }
                    else if (params.value === 3) {
                        return 'Shipped'
                    }
                    else {
                        return null;
                    }
                }
            },
            {
                headerName: "Revert to Quote",
                field: "revert",
                suppressMenu: true,
                sortable: false,
                suppressColumnsToolPanel: true,
                suppressFiltersToolPanel: true,
                suppressSizeToFit: true,
                width: 130,
                cellStyle: {
                    'text-align': 'center',
                    'display': 'flex',
                    'justify-content': 'center'
                },
                cellRenderer: (params) => {
                    var btn = document.createElement('button');
                    btn.dataset.id = params.data.orderId;
                    btn.dataset.invoiceNumber = params.data.invoiceNumber;

                    btn.classList.add("table-button");
                    btn.innerHTML = '<div><span><svg class="table-icon purple"><use xlink:href="/images/icons.svg#history"></use></svg></span></div>';
                    btn.addEventListener('click', (evt) => {
                        evt.stopPropagation();
                        evt.preventDefault();

                        let button = evt.currentTarget as HTMLButtonElement;
                        let id = button.dataset.id;
                        let invoiceNumber = button.dataset.invoiceNumber;

                        this.RevertCallback(id, invoiceNumber);
                    });

                    return btn;
                }
            },
            {
                headerName: "Remove",
                field: "remove",
                suppressMenu: true,
                sortable: false,
                suppressColumnsToolPanel: true,
                suppressFiltersToolPanel: true,
                suppressSizeToFit: true,
                width: 75,
                cellStyle: {
                    'text-align': 'center',
                    'display': 'flex',
                    'justify-content': 'center'
                },
                cellRenderer: (params) => {
                    var btn = document.createElement('button');
                    btn.dataset.id = params.data.orderId;
                    btn.dataset.invoiceNumber = params.data.invoiceNumber;

                    btn.classList.add("table-button");
                    btn.innerHTML = '<div><span><svg class="table-icon red"><use xlink:href="/images/icons.svg#times"></use></svg></span></div>';
                    btn.addEventListener('click', (evt) => {
                        evt.stopPropagation();
                        evt.preventDefault();

                        let button = evt.currentTarget as HTMLButtonElement;
                        let id = button.dataset.id;
                        let invoiceNumber = button.dataset.invoiceNumber;

                        this.DeleteCallback(id, invoiceNumber);
                    });

                    return btn;
                }
            },
        ];

        this.gridOptions = app.common.GetDefaultGridOptions();
        this.gridOptions.columnDefs = columnDefs;

        new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.onRowDoubleClicked = (row) => {
            window.location.href = "/multi-order/orders/" + row.data.orderId + "/edit";
        };

        this.gridOptions.onRowClicked = (row) => {
            if (row.event.ctrlKey) {
                window.open("/multi-order/orders/" + row.data.orderId + "/edit", "_blank");
            }
        }

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            placeholder: "Find by Company Name, Email Address, or Invoice Number...",
            minInput: 0
        });

        this.searchInput.onReset((evt) => {
            this.executeSearch("");
        });

        this.searchInput.onSearchRequested(async event => {
            this.executeSearch(event.search);
        });

        if (this.data !== null) {
            this.searchInput.SetInputValue(this.data.query);
            this.executeSearch(this.data.query);
        } else {
            this.executeSearch("");
        }

    }

    private DeleteCallback = (orderId, invoiceNumber) => {
        Swal.fire({
            title: 'Delete Confirmation',
            text: "This will delete Invoice #" + invoiceNumber + " and the locations/items associated with it",
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: '#df8080',
            cancelButtonColor: '#999',
            confirmButtonText: 'Yes, delete it!'
        }).then(async (result) => {
            if (result.value) {
                Swal.fire({
                    title: 'Deleting Order',
                    text: "Please wait while the order is being deleted",
                    icon: 'info', 
                    showCancelButton: false,
                    showConfirmButton: false
                });
                Swal.showLoading();

                const res =
                    await axios.delete(app.data.config.apiUrl + 'multi-order/orders/' + orderId)
                        .then((response) => {
                            Swal.close();
                            if (response.status == 204) {
                                app.notifications.Show({ type: Notifications.Type.Success, text: "Order Removed Successfully" });
                                this.executeSearch("");
                            }
                            else {
                                app.notifications.Show({ type: Notifications.Type.Error, text: "Error Removing Order" });
                            }
                        })
                        .catch((error) => {
                            app.notifications.Show({ type: Notifications.Type.Error, text: "Error Removing Order" });

                        });
            }
        });
    }


    private RevertCallback = (orderId, invoiceNumber) => {
        Swal.fire({
            title: 'Send back to Quote?',
            text: "This will revert Invoice #" + invoiceNumber + " back to a quote",
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: '#df8080',
            cancelButtonColor: '#999',
            confirmButtonText: 'Yes, revert it!'
        }).then(async (result) => {
            if (result.value) {
                Swal.fire({
                    title: 'Reverting Order',
                    text: "Please wait while the order is being reverted",
                    icon: 'info',
                    showCancelButton: false,
                    showConfirmButton: false
                });
                Swal.showLoading();

                const res =
                    await axios.post(app.data.config.apiUrl + 'multi-order/orders/' + orderId + '/revert')
                        .then((response) => {
                            Swal.close();
                            if (response.status == 204) {
                                app.notifications.Show({ type: Notifications.Type.Success, text: "Order Reverted Successfully" });
                                this.executeSearch("");
                            }
                            else {
                                app.notifications.Show({ type: Notifications.Type.Error, text: "Error Reverting Order" });
                            }
                        })
                        .catch((error) => {
                            app.notifications.Show({ type: Notifications.Type.Error, text: "Error Reverting Order" });

                        });
            }
        });
    }

    private async executeSearch(query: string) {
        this.searchInput.Spin(true);

        const orders = await axios.post(app.data.config.apiUrl + 'multi-order/orders/search', {
            query: query,
            status: 2,
            type: this.orderType
        });

        this.gridOptions.api.setRowData(orders.data);

        this.searchInput.Spin(false);
    }
}



class MultiOrderOrderEdit{
    private data: any;
    private actionType: string;
    private itemsSelectList: any;
    private stateSelectList: any;
    private shippingMethodsSelectList: any;

    private fulfillmentPlaceholder: HTMLDivElement;
    private fulfillHeader: HTMLDivElement;

    private fillControls: CustomComponents.MultiOrderGrid[];

    private exportButton: HTMLButtonElement;
    private sendButton: HTMLButtonElement;
    private countButton: HTMLButtonElement;
    private addLocationButton: HTMLButtonElement;

    private deletedItems: any;

    private name: HTMLInputElement;
    private memo: HTMLInputElement;
    private email: HTMLInputElement;
    private phone: HTMLInputElement;
    private quoteNumber: HTMLInputElement;
    private invoiceNumber: HTMLInputElement;
    private netSuiteCustomerId: HTMLInputElement;
    private specialInstructions: HTMLInputElement;
    private salesRep: HTMLInputElement;
    private customCode: HTMLInputElement;
    private purchaseOrder: HTMLInputElement;
    private consolidatedByLocation: HTMLInputElement;
    private consolidatedByAddressGroup: HTMLInputElement;
    private consolidatedByPurchaseOrder: HTMLInputElement;
    private manualUpload: HTMLInputElement;
    private billToEmailCC1: HTMLInputElement;
    private billToEmailCC2: HTMLInputElement;
    private billToEmailCC3: HTMLInputElement;
    private billToEmailCC4: HTMLInputElement;
    private billToEmailCC5: HTMLInputElement;
    private billingTermId: HTMLSelectElement;
    private customerType: HTMLSelectElement;
    private installmentFrequency: HTMLSelectElement;
    private invoiceFrequency: HTMLSelectElement;
    private dateToShipLater: HTMLInputElement;

    constructor(data: any, actionType: string, itemsSelectList: any, stateSelectList: any, shippingMethodsSelectList: any) {
        this.data = data;
        this.itemsSelectList = itemsSelectList;
        this.stateSelectList = stateSelectList;
        this.shippingMethodsSelectList = shippingMethodsSelectList;

        this.actionType = actionType;
        this.init();
    }

    private init(): void {
        app.common.editors.Enable();

        this.exportButton = document.getElementById("export-orders-button") as HTMLButtonElement;
        this.sendButton = document.getElementById("send-orders-button") as HTMLButtonElement;
        this.countButton = document.getElementById("count-orders-button") as HTMLButtonElement;
        this.addLocationButton = document.getElementById("add-location-button") as HTMLButtonElement;

        this.name = document.getElementById("name") as HTMLInputElement;
        this.memo = document.getElementById("memo") as HTMLInputElement;
        this.email = document.getElementById("email") as HTMLInputElement;
        this.phone = document.getElementById("phone") as HTMLInputElement;
        this.quoteNumber = document.getElementById("quoteNumber") as HTMLInputElement;
        this.netSuiteCustomerId = document.getElementById("netSuiteCustomerId") as HTMLInputElement;
        this.specialInstructions = document.getElementById("specialInstructions") as HTMLInputElement;
        this.salesRep = document.getElementById("salesRep") as HTMLInputElement;
        this.customCode = document.getElementById("customCode") as HTMLInputElement;
        this.purchaseOrder = document.getElementById("purchaseOrder") as HTMLInputElement;
        this.consolidatedByLocation = document.getElementById("consolidatedByLocation") as HTMLInputElement;
        this.consolidatedByAddressGroup = document.getElementById("consolidatedByAddressGroup") as HTMLInputElement;
        this.consolidatedByPurchaseOrder = document.getElementById("consolidatedByPurchaseOrder") as HTMLInputElement;
        this.manualUpload = document.getElementById("manualUpload") as HTMLInputElement;
        this.billToEmailCC1 = document.getElementById("billToEmailCC1") as HTMLInputElement;
        this.billToEmailCC2 = document.getElementById("billToEmailCC2") as HTMLInputElement;
        this.billToEmailCC3 = document.getElementById("billToEmailCC3") as HTMLInputElement;
        this.billToEmailCC4 = document.getElementById("billToEmailCC4") as HTMLInputElement;
        this.billToEmailCC5 = document.getElementById("billToEmailCC5") as HTMLInputElement;
        this.billingTermId = document.getElementById("billingTermId") as HTMLSelectElement;
        this.customerType = document.getElementById("customerType") as HTMLSelectElement;
        this.installmentFrequency = document.getElementById("installmentFrequency") as HTMLSelectElement;
        this.invoiceFrequency = document.getElementById("invoiceFrequency") as HTMLSelectElement;
        this.dateToShipLater = document.getElementById("dateToShipLater") as HTMLInputElement;

        flatpickr(this.dateToShipLater, {
            dateFormat: "m/d/Y",
            monthSelectorType: "static",
            allowInput: true
        });

        this.name.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.memo.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.email.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.phone.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.quoteNumber.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.netSuiteCustomerId.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.specialInstructions.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.salesRep.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.customCode.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.purchaseOrder.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.consolidatedByLocation.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.consolidatedByAddressGroup.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.consolidatedByPurchaseOrder.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.manualUpload.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.billToEmailCC1.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.billToEmailCC2.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.billToEmailCC3.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.billToEmailCC4.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.billToEmailCC5.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.billingTermId.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.customerType.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.installmentFrequency.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.invoiceFrequency.addEventListener("change", () => app.common.RaiseDirtyEvent());
        this.dateToShipLater.addEventListener("change", () => app.common.RaiseDirtyEvent())

        if (this.data.status == 1) {
            this.sendButton.innerHTML = "Send To Processor";

            this.sendButton.addEventListener('click', (evt) => {
                this.onSendToProcessingClicked();
            });
        }
        else {
            this.invoiceNumber = document.getElementById("invoiceNumber") as HTMLInputElement;
            this.invoiceNumber.addEventListener("change", () => app.common.RaiseDirtyEvent());

            this.sendButton.innerHTML = "Create Order";

            this.sendButton.addEventListener('click', (evt) => {
                this.onSendToShipstationClicked();
            });
        }

        this.exportButton.addEventListener('click', (evt) => {
            this.onExportClicked();
        });

        this.countButton.addEventListener('click', (evt) => {
            this.onCountClicked();
        });

        this.addLocationButton.addEventListener('click', (evt) => {
            this.onAddLocationClicked();
        });

        this.fulfillHeader = document.querySelector(".fulfill-header") as HTMLDivElement;
        this.fulfillmentPlaceholder = document.querySelector(".fulfill-placeholder") as HTMLDivElement;

        this.buildControls();

        app.common.SaveEventCallback = () => this.save();
        app.common.SaveSuccessEventCallback = () => this.saveSuccess();

        if (this.data.customerSystemOrigin === 0) {
            app.notifications.Show({ type: Notifications.Type.Warning, text: "This is also a CPP customer", timeout: 60000 });
        }
    }

    private onExportClicked() {
        Utilities.SaveDownload(app.data.config.apiUrl + 'exports/multi-order/' + this.data.orderId, "Order.csv")
    }

    private onCountClicked() {
        Utilities.SaveDownload(app.data.config.apiUrl + 'exports/multi-order/' + this.data.orderId + '/count', "ItemCounts.csv")
    }

    private async onAddLocationClicked() {
        if (app.common.AreEditorsDirty) {
            Swal.fire({
                title: 'Unsaved Changes',
                text: "There are unsaved changes on the page.  Please save or cancel before adding a new location",
                icon: 'warning',
                showCancelButton: false,
                confirmButtonColor: '#f8bb86',
                cancelButtonColor: '#999',
                confirmButtonText: 'OK'
            });
        }
        else {
            let confirm = new Modals.AddLocationModal({
                heading: "Add a new location to this order",
                okButtonMessage: "Yes, add location",
                showClose: false,
                states: this.stateSelectList,
                shippingMethods: this.shippingMethodsSelectList
            });

            confirm.onActionFired(async action => {
                if (action.confirm) {
                    let locationObject = {} as any;

                    locationObject.name = action.name;
                    locationObject.attention = action.attention;
                    locationObject.address1 = action.address1;
                    locationObject.address2 = action.address2;
                    locationObject.city = action.city;
                    locationObject.state = action.state;
                    locationObject.zip = action.zip;
                    locationObject.shippingCarrier = action.shippingCarrier;
                    locationObject.shippingCost = action.shippingCost;
                    locationObject.addressBillingGroup = action.addressBillingGroup;

                    const result = await axios.post(app.data.config.apiUrl + 'multi-order/orders/' + this.data.orderId + '/addlocation', locationObject)
                        .then((response) => {
                            if (response.status == 204) {
                                app.notifications.Queue({ type: Notifications.Type.Success, text: "Location added" });
                                location.reload();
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

    private async onSendToProcessingClicked() {
        if (app.common.AreEditorsDirty) {
            Swal.fire({
                title: 'Unsaved Changes',
                text: "There are unsaved changes on the page.  Please save or cancel before sending to processing",
                icon: 'warning',
                showCancelButton: false,
                confirmButtonColor: '#f8bb86',
                cancelButtonColor: '#999',
                confirmButtonText: 'OK'
            });
        }
        else {
            Swal.fire({
                title: 'Are you sure?',
                text: "This will send this order to processing",
                icon: 'question',
                showCancelButton: true,
                confirmButtonColor: '#85ae72',
                cancelButtonColor: '#999',
                confirmButtonText: 'Yes, send it!'
            }).then(async (result) => {
                if (result.value) {
                    this.sendButton.disabled = true;

                    let sendResult =
                        await axios
                        .post(app.data.config.apiUrl + 'multi-order/orders/' + this.data.orderId + '/sendtoprocessing')
                        .then((response) => {
                            Swal.close();
                            if (response.status === 204) {
                                let message = "Orders processed SUCCESSFULLY";
                                app.notifications.Queue({ type: Notifications.Type.Success, text: message });

                                window.location.href = "/multi-order/quotes/";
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
        }
    }

    private async onSendToShipstationClicked() {
        if (this.data.status === 2) {
            this.invoiceNumber.classList.remove("invalid");

            if (this.invoiceNumber.value.trim().length < 3) {
                app.common.messages.Add("errors", "Invoice Number", "The invoice number field must be at least 3 characters");
                this.invoiceNumber.classList.add("invalid");
                app.common.messages.Show("errors");
                return;
            }

            if (this.invoiceNumber.value.length > 20) {
                app.common.messages.Add("errors", "Invoice Number", "The invoice number field must be less than 20 characters");
                this.invoiceNumber.classList.add("invalid");
                app.common.messages.Show("errors");
                return;
            }
        }



        if (app.common.AreEditorsDirty) {
            Swal.fire({
                title: 'Unsaved Changes',
                text: "There are unsaved changes on the page.  Please save or cancel before sending to Shipstation",
                icon: 'warning',
                showCancelButton: false,
                confirmButtonColor: '#f8bb86',
                cancelButtonColor: '#999',
                confirmButtonText: 'OK'
            });
        }
        else {
            Swal.fire({
                title: 'Are you sure?',
                text: "This will send this order to Shipstation",
                icon: 'question',
                showCancelButton: true,
                confirmButtonColor: '#85ae72',
                cancelButtonColor: '#999',
                confirmButtonText: 'Yes, send it!'
            }).then(async (result) => {
                if (result.value) {
                    this.sendButton.disabled = true;

                    let sendResult =
                        await axios
                            .post(app.data.config.apiUrl + 'multi-order/orders/' + this.data.orderId + '/createorder')
                            .then((response) => {
                                Swal.close();
                                if (response.status === 204) {
                                    let message = "Orders sent SUCCESSFULLY";
                                    app.notifications.Queue({ type: Notifications.Type.Success, text: message });

                                    window.location.href = "/multi-order/orders/";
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


        }
    }



    private save(): void {
        let json = [];
        let allValid = true;

        app.common.messages.Hide("errors");

        allValid = this.AllInputsValid();

        if (allValid) {
            for (let i of this.fillControls) {
                if (i.isDirty) {

                    if (i.isDeleted) {
                        this.deletedItems.push(i.locationId);
                        continue;
                    }

                    if (i.isValid) {

                        let idField = null;
                        idField = i.locationId;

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

                        let itemJson = gc.getEditJSON("multiOrderLocationItems");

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
        }

        if (allValid) {
            this.submitUpdates(json);
        }
        else {
            app.common.messages.Show("errors");
        }
    }

    private async submitUpdates(json: any): Promise<void> {

        Swal.fire({
            title: 'Saving Changes',
            text: "Please wait while the order is being updated",
            icon: 'info',
            showCancelButton: false,
            showConfirmButton: false,
            allowOutsideClick: false
        });
        Swal.showLoading();


        let orderResult = true;
        let deleteResult = true;
        let updateResult = true;

        let inputEditors = [
            'name',
            'memo',
            'email',
            'phone',
            'quoteNumber',
            'invoiceNumber',
            'netSuiteCustomerId',
            'specialInstructions',
            'salesRep',
            'customCode',
            'purchaseOrder',
            'consolidatedByLocation',
            'consolidatedByAddressGroup',
            'consolidatedByPurchaseOrder',
            'manualUpload',
            'billToEmailCC1',
            'billToEmailCC2',
            'billToEmailCC3',
            'billToEmailCC4',
            'billToEmailCC5',
            'dateToShipLater',
        ];
        let orderJson = [];

        for (let i of inputEditors) {
            let editor = document.getElementById(i) as HTMLInputElement;

            if (editor != null) {
                if (editor.value.trim() !== editor.getAttribute("data-old-value")) {
                    let patch = {} as any;
                    patch.op = "replace";
                    patch.path = "/" + i;
                    patch.value = editor.value;

                    orderJson.push(patch);
                }
            }
        }

        let selectEditors = [
            'billingTermId',
            'customerType',
            'installmentFrequency',
            'invoiceFrequency',
        ];

        for (let i of selectEditors) {
            let editor = document.getElementById(i) as HTMLSelectElement;

            if (editor != null) {
                if (editor.value.trim() !== editor.getAttribute("data-old-value")) {
                    let patch = {} as any;
                    patch.op = "replace";
                    patch.path = "/" + i;
                    patch.value = editor.value;

                    orderJson.push(patch);
                }
            }
        }

        if (orderJson.length > 0) {
            orderResult = await axios.patch(app.data.config.apiUrl + 'multi-order/orders/' + this.data.orderId, orderJson)
                .then((response) => {
                    if (response.status === 204) {
                        return true;
                    }
                    else {
                        console.log("bad request");
                        return false;
                    }
                }).catch((error) => {
                    if (error.response.status === 412) {
                        app.common.messages.Add("errors", "Invoice Number", "This invoice number is already in use.  Please use a different invoice number.");
                        this.invoiceNumber.classList.add("invalid");
                        app.common.messages.Show("errors");
                    }
                    else {
                        console.log(error);
                    }
                    return false;
                });

        }

        if (orderResult && this.deletedItems.length > 0) {
            deleteResult = await axios.post(app.data.config.apiUrl + 'multi-order/orders/locations/', this.deletedItems)
                .then((response) => {
                    if (response.status === 204) {
                        return true;
                    }
                    else {
                        console.log("bad request");
                        return false;
                    }
                }).catch((error) => {
                    console.log(error);
                    return false;
                });
        }

        if (orderResult && deleteResult) {
            if (json.length > 0) {
                updateResult = await axios.patch(app.data.config.apiUrl + 'multi-order/orders/locations/', json)
                    .then((response) => {
                        if (response.status === 204) {
                            return true;
                        }
                        else {
                            console.log("bad request");
                            return false;
                        }
                    })
                    .catch((error) => {
                        console.log(error);
                        return false;
                    });
            }
        }

        if (orderResult && deleteResult && updateResult) {
            app.notifications.Queue({ type: Notifications.Type.Success, text: "Order updated succesfully" });

            location.reload();
        }
        else {
            app.notifications.Queue({ type: Notifications.Type.Error, text: "Error updating order" });
        }

        Swal.close();
    }

    private async saveSuccess(): Promise<void> {
        location.reload();
    }

    private AllInputsValid(): boolean {
        let anyFailed = false;

        anyFailed = !app.common.editors.IsValid();

        // custom page validations
        if (this.data.status === 2) {
            this.invoiceNumber.classList.remove("invalid");

            if (this.invoiceNumber.value.trim().length < 3) {
                app.common.messages.Add("errors", "Invoice Number", "The Invoice Number field must be at least 3 characters");
                this.invoiceNumber.classList.add("invalid");
                anyFailed = true;
            }

            if (this.invoiceNumber.value.length > 20) {
                app.common.messages.Add("errors", "Invoice Number", "The Invoice Number field must be less than 20 characters");
                this.invoiceNumber.classList.add("invalid");
                anyFailed = true;
            }
        }

        return !anyFailed;
    }


    private buildControls() {
        //this.resetButtons(false);
        this.fillControls = [];

        this.deletedItems = [];

        app.common.ResetDirtyState();
        app.common.HideButton("delete");
        app.common.OverrideButton("edit");
        app.common.OverrideButton("save");
        app.common.OverrideButton("cancel");
        app.common.HideButton("cancel");

        while (this.fulfillmentPlaceholder.firstChild) {
            this.fulfillmentPlaceholder.removeChild(this.fulfillmentPlaceholder.firstChild);
        }

        for (let location of this.data.locations) {
            let item = new CustomComponents.MultiOrderGrid(
                this.fulfillmentPlaceholder,
                this.actionType,
                this.shippingMethodsSelectList
            );
            item.stateSelectItems = this.stateSelectList;
            item.data = location;

            item.onItemDeleted(action => {
                Swal.fire({
                    title: 'Confirm Delete',
                    text: "This will remove this location from the order",
                    icon: 'question',
                    showCancelButton: true,
                    confirmButtonColor: '#df8080',
                    cancelButtonColor: '#999',
                    confirmButtonText: 'Yes, remove it!'
                }).then(async (result) => {
                    if (result.value) {
                        let row = document.querySelector(".location-record[data-id='" + action.locationId + "']") as HTMLDivElement;
                        row.style.display = "none";

                        for (let i of this.fillControls) {
                            if (i.locationId === action.locationId) {
                                i.isDirty = true;
                                i.isDeleted = true;
                                app.common.RaiseDirtyEvent();
                                break;
                            }
                        }
                    }
                });

            });

            let idField = null;
            let mode = "editable";

            idField = location.locationId;
 
            let itemGrid = new CustomComponents.ItemGrid(
                document.getElementById("items-grid-container-" + idField) as HTMLDivElement,
                {
                    mode: mode,
                    showPrice: true,
                    title: "Items"
                }
            );

            itemGrid.selectItems = this.itemsSelectList;
            itemGrid.locationId = idField;
            itemGrid.items = location.multiOrderLocationItems;

            itemGrid.onItemsChanged(action => {
                for (let i of this.fillControls) {
                    if (i.locationId === action.locationId) {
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
        this.exportButton.disabled = !enable;
        this.sendButton.disabled = !enable;
        this.countButton.disabled = !enable;
    }
}



class MultiOrderShippedSearch {
    private searchInput: PixComponents.SearchInput;
    private data: any;
    private statesList: any;
    private shippingMethodsList: any;
    private gridOptions: any;

    private startDate: HTMLInputElement;
    private endDate: HTMLInputElement;

    private exportButton: HTMLButtonElement;
    private createReshipmentButton: HTMLButtonElement;

    constructor(data: any, states: any, shippingMethods: any) {
        this.data = data;
        this.statesList = states;
        this.shippingMethodsList = shippingMethods;
        this.init();
    }

    private init(): void {
        this.startDate = document.getElementById("startDate") as HTMLInputElement;
        this.endDate = document.getElementById("endDate") as HTMLInputElement;

        let sd = new Date();
        let ed = new Date();

        sd.setDate(ed.getDate() - 7);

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

        this.exportButton = document.getElementById("export-orders-button") as HTMLButtonElement;
        this.createReshipmentButton = document.getElementById("create-reshipment-button") as HTMLButtonElement;

        let columnDefs = [
            {
                headerName: "Tracking #",
                field: "trackingNumber",
                headerCheckboxSelection: true,
                headerCheckboxSelectionFilteredOnly: true,
                checkboxSelection: true,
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
                headerName: "Ship Date",
                field: "dateShipped",
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                },
                suppressSizeToFit: true,
                width: 100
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
                headerName: "Invoice #",
                field: "invoiceNumberWithSub",
                suppressSizeToFit: true,
                width: 100
            },
            {
                headerName: "Name",
                field: "name"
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
            placeholder: "Find by Customer Name, Email or Invoice #..."
        });

        this.searchInput.onSearchRequested(async event => {
            this.executeSearch(
                event.search,
                (document.querySelector('input[name="dateToggle"]:checked') as HTMLInputElement).value,
                this.startDate.value,
                this.endDate.value
            );
        });

        this.exportButton.addEventListener('click', (evt) => {
            this.onExportClicked();
        });

        this.createReshipmentButton.addEventListener('click', (evt) => {
            this.onReshipClicked();
        });

        app.common.HideButton("create");

        this.executeSearch(
            "",
            "0",
            this.startDate.value,
            this.endDate.value
        );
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
        form.action = app.data.config.apiUrl + "exports/multi-order/shipped";
        form.submit();
    }

    private async onReshipClicked() {
        const selectedRows = this.gridOptions.api.getSelectedRows()
        const multiple = selectedRows.length > 1;

        let originalLocation;
        if (!multiple) {
            originalLocation = (await axios.get(app.data.config.apiUrl + 'multi-order/orders/shipped/' + selectedRows[0].locationId)).data;
        }

        const suffix = (multiple ? "s" : "");

        let confirm = new Modals.MultiOrderReshipmentModal({
            heading: `Confirm Reshipment${suffix}`,
            message: "Please update the details below",
            okButtonMessage: `Create reshipment${suffix}`,
            states: this.statesList,
            shippingMethods: this.shippingMethodsList,
            location: originalLocation,
            locations: selectedRows,
            showClose: false
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {
                const url = app.data.config.apiUrl +
                    "multi-order/orders/" + (multiple ? "bulk-create-reshipment" : "create-reshipment");

                await axios.post(url, action.request)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: `Reshipment${suffix} Created` });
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

        confirm.showConfirm(`Creating Reshipment${suffix}...`);
    }

    private onSelectionChanged() {
        this.resetButtons();
    }

    private resetButtons() {
        var selectedRows = this.gridOptions.api.getSelectedRows();

        if (selectedRows.length === 0) {
            this.exportButton.disabled = true;
            this.createReshipmentButton.disabled = true;
        } else {
            this.exportButton.disabled = false;

            let createReshipmentButtonDisabled = false; 
            let orderId = selectedRows[0].orderId;
            if (selectedRows.length > 1) {
                selectedRows.forEach(function (selectedRow, index) {
                    if (selectedRow.orderId !== orderId) {
                        createReshipmentButtonDisabled = true;

                        return;
                    }
                });
            }
            this.createReshipmentButton.disabled = createReshipmentButtonDisabled;
        }
    }

    private async executeSearch(query: string, searchType: string, startDate: string, endDate: string) {
        this.searchInput.Spin(true);

        this.gridOptions.api.setRowData([]);

        const orders = await axios.post(app.data.config.apiUrl + 'multi-order/orders/shipped', {
            query: query,
            searchType: searchType,
            startDate: startDate,
            endDate: endDate
        });

        this.gridOptions.api.setRowData(orders.data);

        this.searchInput.Spin(false);
    }
}



class MultiOrderOrderUpload {
    private data: any;
    private selectItems: any;
    private itemPrices: any;
    private shippingMethods: any;

    private customerSelect: HTMLSelectElement;
    private fileInput: HTMLInputElement;
    private validateButton: HTMLButtonElement;
    private validationMessage: HTMLDivElement;

    private customerNotes: HTMLInputElement;
    private name: HTMLInputElement;
    private memo: HTMLInputElement;
    private email: HTMLInputElement;
    private phone: HTMLInputElement;
    private quoteNumber: HTMLInputElement;
    private netSuiteCustomerId: HTMLInputElement;
    private specialInstructions: HTMLInputElement;
    private salesRep: HTMLInputElement;
    private customCode: HTMLInputElement;
    private purchaseOrder: HTMLInputElement;
    private consolidatedByLocation: HTMLInputElement;
    private consolidatedByAddressGroup: HTMLInputElement;
    private consolidatedByPurchaseOrder: HTMLInputElement;
    private manualUpload: HTMLInputElement;
    private billToEmailCC1: HTMLInputElement;
    private billToEmailCC2: HTMLInputElement;
    private billToEmailCC3: HTMLInputElement;
    private billToEmailCC4: HTMLInputElement;
    private billToEmailCC5: HTMLInputElement;
    private billingTermId: HTMLSelectElement;
    private customerType: HTMLSelectElement;
    private installmentFrequency: HTMLSelectElement;
    private invoiceFrequency: HTMLSelectElement;
    private defaultShippingMethod: HTMLSelectElement;
    private dateToShipLater: HTMLInputElement;

    private locationName: HTMLInputElement;
    private locationAttention: HTMLInputElement;
    private locationAddress1: HTMLInputElement;
    private locationAddress2: HTMLInputElement;
    private locationCity: HTMLInputElement;
    private locationState: HTMLSelectElement;
    private locationZip: HTMLInputElement;
    private locationShippingMethod: HTMLSelectElement;
    private locationShippingCost: HTMLInputElement;
    private locationAddressBillingGroup: HTMLInputElement;

    private itemGrid: CustomComponents.ItemGrid;

    private addresses: any;
    private locationsValid: boolean;

    constructor(data: any, selectItems: any, itemPrices: any, shippingMethods: any) {
        this.data = data;
        this.selectItems = selectItems;
        this.itemPrices = itemPrices;
        this.shippingMethods = shippingMethods;
        this.init();
    }

    private init(): void {
        app.common.editors.Enable();
        app.common.SaveEventCallback = () => this.save();

        app.common.ResetDirtyState();

        app.common.OverrideButton("edit");
        app.common.OverrideButton("save");
        app.common.OverrideButton("cancel");
        app.common.HideButton("cancel");

        this.customerSelect = document.getElementById("customerId") as HTMLSelectElement;
        this.customerSelect.addEventListener('change', async (evt) => {
            app.notifications.CloseAll();

            if (this.customerSelect.value) {
                await axios.get(app.data.config.apiUrl + 'customers/' + this.customerSelect.value)
                    .then((response) => this.bindCustomer(response.data));
            } else {
                this.bindCustomer({});
            }
        });

        this.validateButton = document.getElementById("validate-button") as HTMLButtonElement;
        this.validationMessage = document.getElementById("validationMessage") as HTMLDivElement;
        this.fileInput = document.getElementById("file") as HTMLInputElement;

        this.customerNotes = document.getElementById("customerNotes") as HTMLInputElement;
        this.name = document.getElementById("name") as HTMLInputElement;
        this.memo = document.getElementById("memo") as HTMLInputElement;
        this.email = document.getElementById("email") as HTMLInputElement;
        this.phone = document.getElementById("phone") as HTMLInputElement;
        this.quoteNumber = document.getElementById("quoteNumber") as HTMLInputElement;
        this.netSuiteCustomerId = document.getElementById("netSuiteCustomerId") as HTMLInputElement;
        this.specialInstructions = document.getElementById("specialInstructions") as HTMLInputElement;
        this.salesRep = document.getElementById("salesRep") as HTMLInputElement;
        this.customCode = document.getElementById("customCode") as HTMLInputElement;
        this.purchaseOrder = document.getElementById("purchaseOrder") as HTMLInputElement;
        this.consolidatedByLocation = document.getElementById("consolidatedByLocation") as HTMLInputElement;
        this.consolidatedByAddressGroup = document.getElementById("consolidatedByAddressGroup") as HTMLInputElement;
        this.consolidatedByPurchaseOrder = document.getElementById("consolidatedByPurchaseOrder") as HTMLInputElement;
        this.manualUpload = document.getElementById("manualUpload") as HTMLInputElement;
        this.billToEmailCC1 = document.getElementById("billToEmailCC1") as HTMLInputElement;
        this.billToEmailCC2 = document.getElementById("billToEmailCC2") as HTMLInputElement;
        this.billToEmailCC3 = document.getElementById("billToEmailCC3") as HTMLInputElement;
        this.billToEmailCC4 = document.getElementById("billToEmailCC4") as HTMLInputElement;
        this.billToEmailCC5 = document.getElementById("billToEmailCC5") as HTMLInputElement;
        this.billingTermId = document.getElementById("billingTermId") as HTMLSelectElement;
        this.customerType = document.getElementById("customerType") as HTMLSelectElement;
        this.installmentFrequency = document.getElementById("installmentFrequency") as HTMLSelectElement;
        this.invoiceFrequency = document.getElementById("invoiceFrequency") as HTMLSelectElement;
        this.defaultShippingMethod = document.getElementById("defaultShippingMethod") as HTMLSelectElement;
        this.dateToShipLater = document.getElementById("dateToShipLater") as HTMLInputElement;

        flatpickr(this.dateToShipLater, {
            dateFormat: "m/d/Y",
            monthSelectorType: "static",
            allowInput: true
        });

        this.locationName = document.getElementById("locationName") as HTMLInputElement;
        this.locationAttention = document.getElementById("locationAttention") as HTMLInputElement;
        this.locationAddress1 = document.getElementById("locationAddress1") as HTMLInputElement;
        this.locationAddress2 = document.getElementById("locationAddress2") as HTMLInputElement;
        this.locationCity = document.getElementById("locationCity") as HTMLInputElement;
        this.locationState = document.getElementById("locationState") as HTMLSelectElement;
        this.locationZip = document.getElementById("locationZip") as HTMLInputElement;
        this.locationShippingMethod = document.getElementById("locationShippingMethod") as HTMLSelectElement;
        this.locationShippingCost = document.getElementById("locationShippingCost") as HTMLInputElement;
        this.locationAddressBillingGroup = document.getElementById("locationAddressBillingGroup") as HTMLInputElement;

        this.itemGrid = new CustomComponents.ItemGrid(
            document.getElementById("item-grid-container") as HTMLDivElement,
            {
                mode: "editable",
                title: "Items",
                showPrice: true
            }
        );
        this.itemGrid.selectItems = this.selectItems;
        this.itemGrid.items = this.data.items;
        if (this.itemPrices) {
            this.itemGrid.itemPrices = this.itemPrices.map((item) => {
                return {
                    text: item.text,
                    price: item.value as number
                }
            });
        };
        
        this.itemGrid.onItemsChanged(action => {
            this.fileInput.classList.remove("invalid");
            
            if (this.itemGrid.items.length > 0) {
                this.fileInput.disabled = true
                this.fileInput.value = "";
                this.validateButton.disabled = true;
                this.validationMessage.innerHTML = "";
                
                this.locationName.setAttribute("required", "True");
                this.locationAddress1.setAttribute("required", "True");
                this.locationCity.setAttribute("required", "True");
                this.locationState.setAttribute("required", "True");
                this.locationZip.setAttribute("required", "True");
                this.locationShippingMethod.setAttribute("required", "True");
                this.locationShippingCost.setAttribute("required", "True");
            } else {
                this.fileInput.disabled = false
                this.fileInput.value = "";
                this.validateButton.disabled = false;
                this.validationMessage.innerHTML = "";
                
                this.locationName.removeAttribute("required");
                this.locationAddress1.removeAttribute("required");
                this.locationCity.removeAttribute("required");
                this.locationState.removeAttribute("required");
                this.locationZip.removeAttribute("required");
                this.locationShippingMethod.removeAttribute("required");
                this.locationShippingCost.removeAttribute("required");

                this.locationName.classList.remove("invalid");
                this.locationAddress1.classList.remove("invalid");
                this.locationCity.classList.remove("invalid");
                this.locationState.classList.remove("invalid");
                this.locationZip.classList.remove("invalid");
                this.locationShippingMethod.classList.remove("invalid");
                this.locationShippingCost.classList.remove("invalid");
            }
        });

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

        this.locationsValid = false;
    }

    private bindCustomer(data: any) {
        this.customerNotes.value = data.notes || '';
        this.name.value = data.name || '';
        this.netSuiteCustomerId.value = data.customerId || '';
        this.memo.value = data.memo || '';
        this.email.value = data.billToEmail || '';
        this.salesRep.value = data.salesRep || '';
        this.customCode.value = data.customCode || '';
        this.purchaseOrder.value = data.blanketPurchaseOrder || '';
        this.consolidatedByLocation.checked = data.consolidatedByLocation;
        this.consolidatedByAddressGroup.checked = data.consolidatedByAddressGroup;
        this.consolidatedByPurchaseOrder.checked = data.consolidatedByPurchaseOrder;
        this.manualUpload.checked = data.manualUpload;
        this.billToEmailCC1.value = data.billToEmailCC1 || '';
        this.billToEmailCC2.value = data.billToEmailCC2 || '';
        this.billToEmailCC3.value = data.billToEmailCC3 || '';
        this.billToEmailCC4.value = data.billToEmailCC4 || '';
        this.billToEmailCC5.value = data.billToEmailCC5 || '';
        this.billingTermId.slim?.set(data.billingTermId == null ? '' : data.billingTermId);
        this.customerType.slim?.set(data.customerType == null ? '' : data.customerType);
        this.installmentFrequency.slim?.set(data.installmentFrequency == null ? '' : data.installmentFrequency);
        this.invoiceFrequency.slim?.set(data.invoiceFrequency == null ? '' : data.invoiceFrequency);
        const shippingMethod = this.shippingMethods.find(m => m.value === data.defaultShippingCarrier);
        this.defaultShippingMethod.slim?.set(shippingMethod == null ? '' : shippingMethod.text);

        if (data.systemOrigin === 0) {
            app.notifications.Show({ type: Notifications.Type.Warning, text: "This is also a CPP customer", timeout: 60000 });
        }
    }

    private async save(): Promise<void> {
        app.common.messages.Hide("errors");

        if (this.AllInputsValid()) {
            this.submitOrder();
        }
        else {
            app.common.messages.Show("errors");
        }
    }

    private async submitOrder(): Promise<void> {
        app.common.DisableButton("save");
        app.common.DisableButton("cancel");

        let json = {} as any;

        json.customerId = this.customerSelect.value;
        json.name = this.name.value;
        json.memo = this.memo.value;
        json.email = this.email.value;
        json.phone = this.phone.value;
        json.quoteNumber = this.quoteNumber.value;
        json.netSuiteCustomerId = this.netSuiteCustomerId.value;
        json.specialInstructions = this.specialInstructions.value;
        json.salesRep = this.salesRep.value;
        json.customCode = this.customCode.value;
        json.purchaseOrder = this.purchaseOrder.value;
        json.consolidatedByLocation = this.consolidatedByLocation.checked;
        json.consolidatedByAddressGroup = this.consolidatedByAddressGroup.checked;
        json.consolidatedByPurchaseOrder = this.consolidatedByPurchaseOrder.checked;
        json.manualUpload = this.manualUpload.checked;
        json.billToEmailCC1 = this.billToEmailCC1.value;
        json.billToEmailCC2 = this.billToEmailCC2.value;
        json.billToEmailCC3 = this.billToEmailCC3.value;
        json.billToEmailCC4 = this.billToEmailCC4.value;
        json.billToEmailCC5 = this.billToEmailCC5.value;
        json.billingTermId = this.billingTermId.value;
        json.customerType = this.customerType.value;
        json.installmentFrequency = this.installmentFrequency.value;
        json.invoiceFrequency = this.invoiceFrequency.value;
        json.defaultShippingMethod = this.defaultShippingMethod.value;
        json.dateToShipLater = this.dateToShipLater.value;
        
        if (this.fileInput.disabled != true) {
            json.locations = this.addresses;
        } else {
            let items = {} as any;
            let i = 0;
            this.itemGrid.items.forEach((item) => {
                items[i] = {
                    'desc': item.description,
                    'item': item.item,
                    'price': item.price,
                    'qty': item.quantity,
                };
                
                i++;
            });
            json.locations = [{
                'data': {
                    'name': this.locationName.value,
                    'address1': this.locationAddress1.value,
                    'address2': this.locationAddress2.value,
                    'attention': this.locationAttention.value,
                    'city': this.locationCity.value,
                    'state': this.locationState.value,
                    'zip': this.locationZip.value,
                    'shipMethod': this.locationShippingMethod.value,
                    'shippingCost': this.locationShippingCost.value,
                    'addressGroup': this.locationAddressBillingGroup.value,
                    'items': items,
                }
            }];
        }

        this.NotifyUser();

        await axios.post(app.data.config.apiUrl + 'multi-order/orders/upload', json)
            .then((response) => {
                Swal.close();
                if (response.status === 201) {
                    let message = "Orders updates SUCCESSFULLY";

                    app.notifications.Show({ type: Notifications.Type.Success, text: message });


                    window.location.href = "/multi-order/quotes/" + response.data.orderId + "/edit";
                }
                else {
                    console.log("bad request");
                }
            })
            .catch((error) => {
                Swal.close();
                if (error.response.status === 412) {
                    app.common.messages.Add("errors", "Quote Number", "This quote number is already in use. Please use a different quote number or remove the existing quote first.");
                    this.quoteNumber.classList.add("invalid");
                    app.common.messages.Show("errors");
                }
                else {
                    console.log(error);
                }
            })
            .finally(() => {
                app.common.EnableButton("save");
                app.common.EnableButton("cancel");
            });
    }

    private async NotifyUser(): Promise<void> {
        Swal.fire({
            title: 'Creating Quote',
            text: "Please wait while the quote is being created",
            icon: 'info',
            showCancelButton: false,
            showConfirmButton: false,
            allowOutsideClick: false
        });
        Swal.showLoading();
    }


    private AllInputsValid(): boolean {
        let anyFailed = false;

        this.fileInput.classList.remove("invalid");

        anyFailed = !app.common.editors.IsValid();

        // custom page validations
        if (this.fileInput.disabled != true && !this.locationsValid) {
            app.common.messages.Add("errors", "Locations", "You must upload a csv file of locations and validate them before saving");
            this.fileInput.classList.add("invalid");
            anyFailed = true;
        }

        return !anyFailed;

    }

    private async validateFile() {

        this.addresses = [];
        let formData = new FormData();
        formData.append("defaultShippingMethod", this.defaultShippingMethod.value);
        formData.append("csv", this.fileInput.files[0]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/multi-order/locations/validate-with-items', formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        }).then((response) => {
            if (response.status === 200) {
                this.addresses = response.data;

                let failed = this.addresses.filter(x => x.isValid === false);

                if (failed.length === 0 && this.addresses.length > 0) {
                    this.validateButton.disabled = true;
                    this.locationsValid = true;

                    this.validationMessage.innerHTML = "File Valid!";
                    this.validationMessage.style.color = "#578925";

                    app.common.OtherEditorsChangingState = true;
                    app.common.RaiseDirtyEvent();
                }
                else {
                    this.locationsValid = false;

                    if (this.addresses.length === 0) {
                        alert("The CSV file was empty");
                    }
                    else {
                        let message = "The following records are not valid:\n";
                        for (let i = 0; i < this.addresses.length; i++) {
                            if (this.addresses[i].isValid === false) {
                                message += "Row " + (i + 1).toString() + " : " + this.addresses[i].validationMessage + "\n";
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
            alert("This file does not appear to be in the correct format");
            this.validationMessage.innerHTML = "File is NOT Valid!";
            this.validationMessage.style.color = "red";
        });
    }
}