class LocationUpload {
    private data: any;
    private customerSelect: HTMLSelectElement;
    private fileInput: HTMLInputElement;

    private validateButton: HTMLButtonElement;
    private exportButton: HTMLButtonElement;
    private uploadLocationsButton: HTMLButtonElement;
    private uploadPricingButton: HTMLButtonElement;

    private records: any;
    private gridOptions: any;

    private gridDiv: HTMLDivElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        this.customerSelect = document.getElementById("customerId") as HTMLSelectElement;

        this.validateButton = document.getElementById("validate-button") as HTMLButtonElement;
        this.exportButton = document.getElementById("export-button") as HTMLButtonElement;
        this.uploadLocationsButton = document.getElementById("upload-locations-button") as HTMLButtonElement;
        this.uploadPricingButton = document.getElementById("upload-pricing-button") as HTMLButtonElement;

        this.fileInput = document.getElementById("file") as HTMLInputElement;

        this.customerSelect.setAttribute("value", "");
        this.customerSelect.setAttribute("data-old-value", "");

        let select = new SlimSelect({
            select: this.customerSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        this.customerSelect.addEventListener('change', (evt) => {
            if (this.customerSelect.value === "") {
                this.validateButton.disabled = true;
                this.exportButton.disabled = true;
                this.uploadLocationsButton.disabled = true;
                this.uploadPricingButton.disabled = true;
            }
            else {
                if (this.fileInput.value === "") {
                    this.validateButton.disabled = true;
                    this.exportButton.disabled = true;
                    this.uploadLocationsButton.disabled = true;
                    this.uploadPricingButton.disabled = true;
                }
                else {
                    this.validateButton.disabled = false;
                }
            }
        });

        this.fileInput.addEventListener('change', (evt) => {
            if (this.fileInput.value === "") {
                this.validateButton.disabled = true;
                this.exportButton.disabled = true;
                this.uploadLocationsButton.disabled = true;
                this.uploadPricingButton.disabled = true;
            }
            else {
                if (this.customerSelect.value === "") {
                    this.validateButton.disabled = true;
                    this.exportButton.disabled = true;
                    this.uploadLocationsButton.disabled = true;
                    this.uploadPricingButton.disabled = true;
                }
                else {
                    this.validateButton.disabled = false;
                }
            }
        });

        this.validateButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.validateFile();
        });

        this.exportButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.getCounts();
        });

        this.uploadLocationsButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.uploadLocationsFile();
        });

        this.uploadPricingButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.uploadPricingFile();
        });

        app.common.HideButton("goback");

        let columnDefs = [
            {
                headerName: "Is Valid",
                field: "isValid",
                hide: true,
                lockVisible: true,
            },
            {
                headerName: "Error",
                field: "validationMessage",
                hide: true,
                lockVisible: true,
            },
            {
                headerName: "Action",
                field: "action",
                width: 100,
            },
            {
                headerName: "LocationId",
                field: "locationId",
                width: 100,
            },
            {
                headerName: "CppCustId",
                field: "cppCustId",
                width: 100
            },
            {
                headerName: "Status",
                field: "status",
                width: 100
            },
            {
                headerName: "Location Start Date",
                field: "locationStartDate",
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                },
            },
            {
                headerName: "Subscription Start Date",
                field: "subscriptionStartDate",
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                },
            },
            {
                headerName: "Subscrption End Date",
                field: "subscriptionEndDate",
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                },
            },
            {
                headerName: "Subscription End Date Entered",
                field: "subscriptionEndDateEntered",
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                },
            },
            {
                headerName: "Invoice Number",
                field: "invoiceNumber"
            },
            {
                headerName: "Plan Year",
                field: "planYear"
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
                field: "address1"
            },
            {
                headerName: "Address 2",
                field: "address2"
            },
            {
                headerName: "City",
                field: "city"
            },
            {
                headerName: "State",
                field: "state"
            },
            {
                headerName: "Zip",
                field: "zip"
            },
            {
                headerName: "Phone",
                field: "phone"
            },
            {
                headerName: "Special Instructions",
                field: "specialInstructions"
            },
            {
                headerName: "Custom Code",
                field: "customCode"
            },
        ];
        
        // item columns from 1 to 75 with a loop
        for (let i = 1; i <= 75; i++) {
            columnDefs.push({
                headerName: "Qty " + i,
                field: "qty" + i
            });
            columnDefs.push({
                headerName: "Item " + i,
                field: "item" + i
            });
            columnDefs.push({
                headerName: "Desc " + i,
                field: "desc" + i
            });
            columnDefs.push({
                headerName: "Price " + i,
                field: "price" + i
            });
        }

        this.gridOptions = app.common.GetDefaultGridOptions();

        this.gridOptions.onGridReady = () => { }
        
        this.gridOptions.onFirstDataRendered = (params) => { this.resizeColumns(); }

        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.rowData = null;

        this.gridDiv = document.querySelector(".grid-placeholder") as HTMLDivElement;

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.getRowClass = (params) => {
            if (params.data.isValid) {
                return 'good-record';
            } else {
                return 'bad-record';
            }
        };

    }

    private resizeColumns() {
        var allColumnIds = [];
        this.gridOptions.columnApi.getAllColumns().forEach(function (column) {
            allColumnIds.push(column.colId);
        });
        this.gridOptions.columnApi.autoSizeColumns(allColumnIds, true);
    }

    private async validateFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Validating file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);

        this.records = [];

        let formData = new FormData();
        formData.append("csv", this.fileInput.files[0]);

        this.gridOptions.api.setRowData([]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/locations/' + this.customerSelect.value  + '/validate', formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        }).then((response) => {
            if (response.status === 200) {
                this.clearMessages();

                this.gridDiv.style.display = "flex";
                this.records = response.data;

                let allValid = true;

                for (let d of this.records) {
                    if (!d.isValid) {
                        this.gridOptions.columnApi.setColumnVisible('validationMessage', true);
                        allValid = false;
                        break;
                    }
                }

                var rowData = [];

                for (let d of this.records) {
                    var row = {
                        isValid: d.isValid,
                        validationMessage: d.validationMessage,
                        action: d.data.action,
                        locationId: d.data.locationId,
                        cppCustId: d.data.cppCustId,
                        status: d.data.status,
                        startDate: d.data.startDate,
                        endDate: d.data.endDate,
                        locationStartDate: d.data.locationStartDate,
                        subscriptionStartDate: d.data.subscriptionStartDate,
                        subscriptionEndDate: d.data.subscriptionEndDate,
                        subscriptionEndDateEntered: d.data.subscriptionEndDateEntered,
                        invoiceNumber: d.data.invoiceNumber,
                        planYear: d.data.planYear,
                        name: d.data.name,
                        attention: d.data.attention,
                        address1: d.data.address1,
                        address2: d.data.address2,
                        city: d.data.city,
                        state: d.data.state,
                        zip: d.data.zip,
                        phone: d.data.phone,
                        specialInstructions: d.data.specialInstructions,
                        customCode: d.data.customCode
                    };

                    if (d.data.items) {
                        var keys = Object.keys(d.data.items);

                        keys.forEach((key, index) => {
                            var item = d.data.items[key];

                            row["qty" + (key)] = item.qty;
                            row["item" + (key)] = item.item;
                            row["desc" + (key)] = item.desc;
                            row["price" + (key)] = item.price;
                        });
                    }

                    rowData.push(row);
                }

                this.gridOptions.api.setRowData(rowData);
                this.resizeColumns();

                if (this.records.length > 0 && allValid) {
                    this.exportButton.disabled = false;
                    this.uploadLocationsButton.disabled = false;
                    this.uploadPricingButton.disabled = false;
                }
            }
            else {
                console.log("bad request");
            }
        }).catch((error) => {
            this.clearMessages();
            this.addMessage("There was an error parsing the file.  The data is not in the correct format.  Please check the file and try again.", true);
            console.log(error.response.data);
        });
    }

    private async getCounts() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Counting items... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);
        this.gridOptions.api.setRowData([]);

        let ids = document.getElementById("records") as HTMLInputElement;
        ids.value = JSON.stringify(this.records);

        let form = document.getElementsByName("exportform")[0] as HTMLFormElement;
        form.action = app.data.config.apiUrl + "exports/locations/billing-count/";
        form.submit();
    }

    private async uploadLocationsFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Uploading file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);
        this.gridOptions.api.setRowData([]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/locations/create', this.records)
            .then((response) => {
                if (response.status === 200) {
                    this.clearMessages();
                    this.records = [];

                    let res = response.data;


                    this.addMessage("Locations Uploaded!  " + res.recordsAdded + " records Added  :  " + res.recordsUpdated + " records Updated  :  " + res.recordsDeleted + " records Deleted", false);
                    this.exportButton.disabled = true;
                    this.uploadLocationsButton.disabled = true;
                    this.uploadPricingButton.disabled = true;
                }
                else {
                    console.log("bad request");
                }
        }).catch((error) => {
            this.clearMessages();
            this.addMessage("There was an error creating the records.  Please check the file and try again.", true);
            console.log(error.response.data);
        });
    }

    private async uploadPricingFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Uploading file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);
        this.gridOptions.api.setRowData([]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/locations/pricing/create', this.records)
            .then((response) => {
                if (response.status === 200) {
                    this.clearMessages();
                    this.records = [];

                    let res = response.data;


                    this.addMessage("Pricing Uploaded!  " + res.recordsAdded + " records Added  :  " + res.recordsUpdated + " records Updated  :  " + res.itemRecordsAdded + " item records Added  :  " + res.itemRecordsUpdated + " item records Updated", false);
                    this.exportButton.disabled = true;
                    this.uploadLocationsButton.disabled = true;
                    this.uploadPricingButton.disabled = true;
                }
                else {
                    console.log("bad request");
                }
            }).catch((error) => {
                this.clearMessages();
                this.addMessage("There was an error creating the records.  Please check the file and try again.", true);
                console.log(error.response.data);
            });
    }


    private clearMessages(): void {
        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;
        statusDiv.innerHTML = "";

        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "none";
    }

    private addMessage(message: string, error: boolean = false): void {
        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "flex";

        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;

        let d = document.createElement("div");
        d.classList.add("message");
        if (error) {
            d.classList.add("error");
        }
        let t = document.createTextNode(message);
        d.appendChild(t);

        statusDiv.appendChild(d);
    }
}


class AutoItemUpload {
    private data: any;
    private fileInput: HTMLInputElement;

    private validateButton: HTMLButtonElement;
    private uploadButton: HTMLButtonElement;

    private records: any;
    private gridOptions: any;

    private gridDiv: HTMLDivElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {

        this.validateButton = document.getElementById("validate-button") as HTMLButtonElement;
        this.uploadButton = document.getElementById("upload-button") as HTMLButtonElement;

        this.fileInput = document.getElementById("file") as HTMLInputElement;


        this.fileInput.addEventListener('change', (evt) => {
            if (this.fileInput.value === "") {
                this.validateButton.disabled = true;
                this.uploadButton.disabled = true;
            }
            else {
                this.validateButton.disabled = false;
                this.uploadButton.disabled = true;
            }
        });


        this.validateButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.validateFile();
        });

        this.uploadButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.uploadFile();
        });


        app.common.HideButton("goback");



        let columnDefs = [
            {
                headerName: "Name",
                field: "name",
                suppressSizeToFit: true,
                width: 200,
            },
            {
                headerName: "Description",
                field: "description"
            },
            {
                headerName: "CustomerId",
                field: "customerId"
            },
            {
                headerName: "Zip Codes",
                field: "zipCodes"
            },
            {
                headerName: "Items",
                field: "items"
            },
            {
                headerName: "Is Valid",
                field: "isValid",
                hide: true,
                lockVisible: true,
            },
            {
                headerName: "Error",
                field: "validationMessage",
                hide: true,
                lockVisible: true,
            }

        ];

        this.gridOptions = app.common.GetDefaultGridOptions();

        this.gridOptions.onGridReady = () => { }

        this.gridOptions.onFirstDataRendered = (params) => { this.resizeColumns(); }

        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.rowData = null;

        this.gridDiv = document.querySelector(".grid-placeholder") as HTMLDivElement;

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.getRowClass = (params) => {
            if (params.data.isValid) {
                return 'good-record';
            } else {
                return 'bad-record';
            }
        };
        //this.fileInput = new PixComponents.FileInput('.upload-placeholder', {
        //    width: 600,
        //    placeholder: "Please select a file to upload..."
        //});
    }

    private resizeColumns() {
        var allColumnIds = [];
        this.gridOptions.columnApi.getAllColumns().forEach(function (column) {
            allColumnIds.push(column.colId);
        });
        this.gridOptions.columnApi.autoSizeColumns(allColumnIds, true);
    }


    private async validateFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Validating file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);

        this.records = [];

        let formData = new FormData();
        formData.append("csv", this.fileInput.files[0]);

        this.gridOptions.api.setRowData([]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/auto-items/validate', formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        }).then((response) => {
            if (response.status === 200) {
                this.clearMessages();

                this.gridDiv.style.display = "flex";
                this.records = response.data;

                let allValid = true;

                for (let d of this.records) {
                    if (!d.isValid) {
                        this.gridOptions.columnApi.setColumnVisible('validationMessage', true);
                        allValid = false;
                        break;
                    }
                }

                this.gridOptions.api.setRowData(this.records);
                this.resizeColumns();

                if (this.records.length > 0 && allValid) {
                    this.uploadButton.disabled = false;
                }
            }
            else {
                console.log("bad request");
            }
        }).catch((error) => {
            this.clearMessages();
            this.addMessage("There was an error parsing the file.  The data is not in the correct format.  Please check the file and try again.", true);
            console.log(error.response.data);
        });
    }



    private async uploadFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Uploading file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);
        this.gridOptions.api.setRowData([]);

        this.validateButton.disabled = true;
        this.uploadButton.disabled = true;

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/auto-items/create', this.records)
            .then((response) => {
                if (response.status === 200) {
                    this.clearMessages();
                    this.records = [];

                    let res = response.data;


                    this.addMessage("Auto Items Uploaded!  " + res.recordsAdded + " Auto Items Added", false);
                    this.validateButton.disabled = false;
                }
                else {
                    console.log("bad request");
                }
            }).catch((error) => {
                this.clearMessages();
                this.addMessage("There was an error creating the records.  Please check the file and try again.", true);
                console.log(error.response.data);

                this.validateButton.disabled = false;
            });
    }


    private clearMessages(): void {
        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;
        statusDiv.innerHTML = "";

        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "none";
    }

    private addMessage(message: string, error: boolean = false): void {
        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "flex";

        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;

        let d = document.createElement("div");
        d.classList.add("message");
        if (error) {
            d.classList.add("error");
        }
        let t = document.createTextNode(message);
        d.appendChild(t);

        statusDiv.appendChild(d);
    }
}

class QuickBooksUpload {
    private data: any;
    private fileInput: HTMLInputElement;

    private validateButton: HTMLButtonElement;
    private uploadButton: HTMLButtonElement;

    private records: any;
    private gridOptions: any;

    private gridDiv: HTMLDivElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {

        this.validateButton = document.getElementById("validate-button") as HTMLButtonElement;
        this.uploadButton = document.getElementById("upload-button") as HTMLButtonElement;

        this.fileInput = document.getElementById("file") as HTMLInputElement;


        this.fileInput.addEventListener('change', (evt) => {
            if (this.fileInput.value === "") {
                this.validateButton.disabled = true;
                this.uploadButton.disabled = true;
            }
            else {
                this.validateButton.disabled = false;
                this.uploadButton.disabled = true;
            }
        });


        this.validateButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.validateFile();
        });

        this.uploadButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.uploadFile();
        });


        app.common.HideButton("goback");



        let columnDefs = [
            {
                headerName: "Customer ID",
                field: "cppCustId",
                suppressSizeToFit: true,
                width: 200,
            },
            {
                headerName: "Billing Notes",
                field: "billingNotes"
            },
            {
                headerName: "BillToEmail",
                field: "billToEmail"
            },
            {
                headerName: "EmailCC1",
                field: "emailCC1"
            },
            {
                headerName: "EmailCC2",
                field: "emailCC2"
            },
            {
                headerName: "EmailCC3",
                field: "emailCC3"
            },
            {
                headerName: "EmailCC4",
                field: "emailCC4"
            },
            {
                headerName: "EmailCC5",
                field: "emailCC5"
            },
            {
                headerName: "ShipMethod",
                field: "shipMethod"
            },
            {
                headerName: "Shipping Cost",
                field: "shippingCost"
            },
            {
                headerName: "Invoice Frequency",
                field: "invoiceFrequency"
            },
            {
                headerName: "Installment Frequency",
                field: "installmentFrequency"
            },
            {
                headerName: "By Location",
                field: "byLocation"
            },
            {
                headerName: "By Address Group",
                field: "byAddressGroup"
            },
            {
                headerName: "By Purchase Order",
                field: "byPurchaseOrder"
            },
            {
                headerName: "Terms Code",
                field: "termsCode"
            },
            {
                headerName: "Inactive Date",
                field: "inactiveDate"
            },
            {
                headerName: "Manual Upload",
                field: "manualUpload"
            },
            {
                headerName: "Is Valid",
                field: "isValid",
                hide: true,
                lockVisible: true,
            },
            {
                headerName: "Error",
                field: "validationMessage",
                hide: true,
                lockVisible: true,
            }

        ];

        this.gridOptions = app.common.GetDefaultGridOptions();

        this.gridOptions.onGridReady = () => { }

        this.gridOptions.onFirstDataRendered = (params) => { this.resizeColumns(); }

        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.rowData = null;

        this.gridDiv = document.querySelector(".grid-placeholder") as HTMLDivElement;

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.getRowClass = (params) => {
            if (params.data.isValid) {
                return 'good-record';
            } else {
                return 'bad-record';
            }
        };
        //this.fileInput = new PixComponents.FileInput('.upload-placeholder', {
        //    width: 600,
        //    placeholder: "Please select a file to upload..."
        //});
    }

    private resizeColumns() {
        var allColumnIds = [];
        this.gridOptions.columnApi.getAllColumns().forEach(function (column) {
            allColumnIds.push(column.colId);
        });
        this.gridOptions.columnApi.autoSizeColumns(allColumnIds, true);
    }


    private async validateFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Validating file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);

        this.records = [];

        let formData = new FormData();
        formData.append("csv", this.fileInput.files[0]);

        this.gridOptions.api.setRowData([]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/quickbooks/validate', formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        }).then((response) => {
            if (response.status === 200) {
                this.clearMessages();

                this.gridDiv.style.display = "flex";
                this.records = response.data;

                let allValid = true;

                for (let d of this.records) {
                    if (!d.isValid) {
                        this.gridOptions.columnApi.setColumnVisible('validationMessage', true);
                        allValid = false;
                        break;
                    }
                }

                this.gridOptions.api.setRowData(this.records);
                this.resizeColumns();

                if (this.records.length > 0 && allValid) {
                    this.uploadButton.disabled = false;
                }
            }
            else {
                console.log("bad request");
            }
        }).catch((error) => {
            this.clearMessages();
            this.addMessage("There was an error parsing the file.  The data is not in the correct format.  Please check the file and try again.", true);
            console.log(error.response.data);
        });
    }



    private async uploadFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Uploading file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);
        this.gridOptions.api.setRowData([]);

        this.validateButton.disabled = true;
        this.uploadButton.disabled = true;

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/quickbooks/update', this.records)
            .then((response) => {
                if (response.status === 200) {
                    this.clearMessages();
                    this.records = [];

                    let res = response.data;


                    this.addMessage("QuickBooks Customers Uploaded!  " + res.recordsUpdated + " customers updated", false);
                    this.validateButton.disabled = false;
                }
                else {
                    console.log("bad request");
                }
            }).catch((error) => {
                this.clearMessages();
                this.addMessage("There was an error creating the records.  Please check the file and try again.", true);
                console.log(error.response.data);

                this.validateButton.disabled = false;
            });
    }


    private clearMessages(): void {
        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;
        statusDiv.innerHTML = "";

        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "none";
    }

    private addMessage(message: string, error: boolean = false): void {
        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "flex";

        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;

        let d = document.createElement("div");
        d.classList.add("message");
        if (error) {
            d.classList.add("error");
        }
        let t = document.createTextNode(message);
        d.appendChild(t);

        statusDiv.appendChild(d);
    }
}

class QuickBooksNotesUpload {
    private data: any;
    private fileInput: HTMLInputElement;

    private validateButton: HTMLButtonElement;
    private uploadButton: HTMLButtonElement;

    private records: any;
    private gridOptions: any;

    private gridDiv: HTMLDivElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {

        this.validateButton = document.getElementById("validate-button") as HTMLButtonElement;
        this.uploadButton = document.getElementById("upload-button") as HTMLButtonElement;

        this.fileInput = document.getElementById("file") as HTMLInputElement;


        this.fileInput.addEventListener('change', (evt) => {
            if (this.fileInput.value === "") {
                this.validateButton.disabled = true;
                this.uploadButton.disabled = true;
            }
            else {
                this.validateButton.disabled = false;
                this.uploadButton.disabled = true;
            }
        });


        this.validateButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.validateFile();
        });

        this.uploadButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.uploadFile();
        });


        app.common.HideButton("goback");



        let columnDefs = [
            {
                headerName: "Customer ID",
                field: "cppCustId",
                suppressSizeToFit: true,
                width: 200,
            },
            {
                headerName: "Billing Notes",
                field: "notes"
            },
            {
                headerName: "Is Valid",
                field: "isValid",
                hide: true,
                lockVisible: true,
            },
            {
                headerName: "Error",
                field: "validationMessage",
                hide: true,
                lockVisible: true,
            }

        ];

        this.gridOptions = app.common.GetDefaultGridOptions();

        this.gridOptions.onGridReady = () => { }

        this.gridOptions.onFirstDataRendered = (params) => { this.resizeColumns(); }

        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.rowData = null;

        this.gridDiv = document.querySelector(".grid-placeholder") as HTMLDivElement;

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.getRowClass = (params) => {
            if (params.data.isValid) {
                return 'good-record';
            } else {
                return 'bad-record';
            }
        };
        //this.fileInput = new PixComponents.FileInput('.upload-placeholder', {
        //    width: 600,
        //    placeholder: "Please select a file to upload..."
        //});
    }

    private resizeColumns() {
        var allColumnIds = [];
        this.gridOptions.columnApi.getAllColumns().forEach(function (column) {
            allColumnIds.push(column.colId);
        });
        this.gridOptions.columnApi.autoSizeColumns(allColumnIds, true);
    }


    private async validateFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Validating file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);

        this.records = [];

        let formData = new FormData();
        formData.append("csv", this.fileInput.files[0]);

        this.gridOptions.api.setRowData([]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/quickbooks/notes/validate', formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        }).then((response) => {
            if (response.status === 200) {
                this.clearMessages();

                this.gridDiv.style.display = "flex";
                this.records = response.data;

                let allValid = true;

                for (let d of this.records) {
                    if (!d.isValid) {
                        this.gridOptions.columnApi.setColumnVisible('validationMessage', true);
                        allValid = false;
                        break;
                    }
                }

                this.gridOptions.api.setRowData(this.records);
                this.resizeColumns();

                if (this.records.length > 0 && allValid) {
                    this.uploadButton.disabled = false;
                }
            }
            else {
                console.log("bad request");
            }
        }).catch((error) => {
            this.clearMessages();
            this.addMessage("There was an error parsing the file.  The data is not in the correct format.  Please check the file and try again.", true);
            console.log(error.response.data);
        });
    }



    private async uploadFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Uploading file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);
        this.gridOptions.api.setRowData([]);

        this.validateButton.disabled = true;
        this.uploadButton.disabled = true;

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/quickbooks/notes/update', this.records)
            .then((response) => {
                if (response.status === 200) {
                    this.clearMessages();
                    this.records = [];

                    let res = response.data;


                    this.addMessage("QuickBooks Notes Uploaded!  " + res.recordsUpdated + " customers updated", false);
                    this.validateButton.disabled = false;
                }
                else {
                    console.log("bad request");
                }
            }).catch((error) => {
                this.clearMessages();
                this.addMessage("There was an error creating the records.  Please check the file and try again.", true);
                console.log(error.response.data);

                this.validateButton.disabled = false;
            });
    }


    private clearMessages(): void {
        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;
        statusDiv.innerHTML = "";

        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "none";
    }

    private addMessage(message: string, error: boolean = false): void {
        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "flex";

        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;

        let d = document.createElement("div");
        d.classList.add("message");
        if (error) {
            d.classList.add("error");
        }
        let t = document.createTextNode(message);
        d.appendChild(t);

        statusDiv.appendChild(d);
    }
}



class ReturnsUpload {
    private data: any;
    private fileInput: HTMLInputElement;

    private validateButton: HTMLButtonElement;
    private uploadButton: HTMLButtonElement;

    private records: any;
    private gridOptions: any;

    private gridDiv: HTMLDivElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {

        this.validateButton = document.getElementById("validate-button") as HTMLButtonElement;
        this.uploadButton = document.getElementById("upload-button") as HTMLButtonElement;

        this.fileInput = document.getElementById("file") as HTMLInputElement;


        this.fileInput.addEventListener('change', (evt) => {
            if (this.fileInput.value === "") {
                this.validateButton.disabled = true;
                this.uploadButton.disabled = true;
            }
            else {
                this.validateButton.disabled = false;
                this.uploadButton.disabled = true;
            }
        });


        this.validateButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.validateFile();
        });

        this.uploadButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.uploadFile();
        });


        app.common.HideButton("goback");



        let columnDefs = [
            {
                headerName: "OrderNumber",
                field: "orderNumber",
                suppressSizeToFit: true,
                width: 200,
            },
            {
                headerName: "DateShipped",
                field: "dateShipped"
            },
            {
                headerName: "Email",
                field: "email"
            },
            {
                headerName: "TrackingNumber",
                field: "trackingNumber"
            },
            {
                headerName: "Company",
                field: "company"
            },
            {
                headerName: "Exception",
                field: "exception"
            },
            {
                headerName: "Is Valid",
                field: "isValid",
                hide: true,
                lockVisible: true,
            },
            {
                headerName: "Error",
                field: "validationMessage",
                hide: true,
                lockVisible: true,
            }

        ];

        this.gridOptions = app.common.GetDefaultGridOptions();

        this.gridOptions.onGridReady = () => { }

        this.gridOptions.onFirstDataRendered = (params) => { this.resizeColumns(); }

        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.rowData = null;

        this.gridDiv = document.querySelector(".grid-placeholder") as HTMLDivElement;

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.getRowClass = (params) => {
            if (params.data.isValid) {
                return 'good-record';
            } else {
                return 'bad-record';
            }
        };
    }

    private resizeColumns() {
        var allColumnIds = [];
        this.gridOptions.columnApi.getAllColumns().forEach(function (column) {
            allColumnIds.push(column.colId);
        });
        this.gridOptions.columnApi.autoSizeColumns(allColumnIds, true);
    }


    private async validateFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Validating file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);

        this.records = [];

        let formData = new FormData();
        formData.append("csv", this.fileInput.files[0]);

        this.gridOptions.api.setRowData([]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/returns/validate', formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        }).then((response) => {
            if (response.status === 200) {
                this.clearMessages();

                this.gridDiv.style.display = "flex";
                this.records = response.data;

                let allValid = true;

                for (let d of this.records) {
                    if (!d.isValid) {
                        this.gridOptions.columnApi.setColumnVisible('validationMessage', true);
                        allValid = false;
                        break;
                    }
                }

                this.gridOptions.api.setRowData(this.records);
                this.resizeColumns();

                if (this.records.length > 0 && allValid) {
                    this.uploadButton.disabled = false;
                }
            }
            else {
                console.log("bad request");
            }
        }).catch((error) => {
            this.clearMessages();
            this.addMessage("There was an error parsing the file.  The data is not in the correct format.  Please check the file and try again.", true);
            console.log(error.response.data);
        });
    }



    private async uploadFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Uploading file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);
        this.gridOptions.api.setRowData([]);

        this.validateButton.disabled = true;
        this.uploadButton.disabled = true;

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/returns/create', this.records)
            .then((response) => {
                if (response.status === 200) {
                    this.clearMessages();
                    this.records = [];

                    let res = response.data;


                    this.addMessage("Returns Uploaded!  " + res.recordsAdded + " Returns Added", false);
                    this.validateButton.disabled = false;
                }
                else {
                    console.log("bad request");
                }
            }).catch((error) => {
                this.clearMessages();
                this.addMessage("There was an error creating the records.  Please check the file and try again.", true);
                console.log(error.response.data);
                this.validateButton.disabled = false;
            });
    }


    private clearMessages(): void {
        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;
        statusDiv.innerHTML = "";

        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "none";
    }

    private addMessage(message: string, error: boolean = false): void {
        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "flex";

        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;

        let d = document.createElement("div");
        d.classList.add("message");
        if (error) {
            d.classList.add("error");
        }
        let t = document.createTextNode(message);
        d.appendChild(t);

        statusDiv.appendChild(d);
    }
}



class AddressCompareUpload {
    private data: any;
    private customerSelect: HTMLSelectElement;
    private fileInput: HTMLInputElement;

    private validateButton: HTMLButtonElement;
    private uploadButton: HTMLButtonElement;

    private records: any;
    private gridOptions: any;

    private gridDiv: HTMLDivElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        this.customerSelect = document.getElementById("customerId") as HTMLSelectElement;

        this.validateButton = document.getElementById("validate-button") as HTMLButtonElement;
        this.uploadButton = document.getElementById("upload-button") as HTMLButtonElement;

        this.fileInput = document.getElementById("file") as HTMLInputElement;

        this.customerSelect.setAttribute("value", "");
        this.customerSelect.setAttribute("data-old-value", "");

        let select = new SlimSelect({
            select: this.customerSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        this.customerSelect.addEventListener('change', (evt) => {
            if (this.customerSelect.value === "") {
                this.validateButton.disabled = true;
                this.uploadButton.disabled = true;
            }
            else {
                if (this.fileInput.value === "") {
                    this.validateButton.disabled = true;
                    this.uploadButton.disabled = true;
                }
                else {
                    this.validateButton.disabled = false;
                }
            }
        });

        this.fileInput.addEventListener('change', (evt) => {
            if (this.fileInput.value === "") {
                this.validateButton.disabled = true;
                this.uploadButton.disabled = true;
            }
            else {
                if (this.customerSelect.value === "") {
                    this.validateButton.disabled = true;
                    this.uploadButton.disabled = true;
                }
                else {
                    this.validateButton.disabled = false;
                }
            }
        });

        this.validateButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.validateFile();
        });

        this.uploadButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.uploadFile();
        });


        app.common.HideButton("goback");

        let columnDefs = [
            {
                headerName: "Is Valid",
                field: "isValid",
                hide: true,
                lockVisible: true,
            },
            {
                headerName: "Error",
                field: "validationMessage",
                hide: true,
                lockVisible: true,
            },
            {
                headerName: "Address 1",
                field: "address1"
            },
            {
                headerName: "Address 2",
                field: "address2"
            },
            {
                headerName: "City",
                field: "city"
            },
            {
                headerName: "State",
                field: "state"
            },
            {
                headerName: "Zip",
                field: "zip"
            }
        ];



        this.gridOptions = app.common.GetDefaultGridOptions();

        this.gridOptions.onGridReady = () => { }

        this.gridOptions.onFirstDataRendered = (params) => { this.resizeColumns(); }

        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.rowData = null;

        this.gridDiv = document.querySelector(".grid-placeholder") as HTMLDivElement;

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.getRowClass = (params) => {
            if (params.data.isValid) {
                return 'good-record';
            } else {
                return 'bad-record';
            }
        };

    }

    private resizeColumns() {
        var allColumnIds = [];
        this.gridOptions.columnApi.getAllColumns().forEach(function (column) {
            allColumnIds.push(column.colId);
        });
        this.gridOptions.columnApi.autoSizeColumns(allColumnIds, true);
    }

    private async validateFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Validating file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);

        this.records = [];

        let formData = new FormData();
        formData.append("csv", this.fileInput.files[0]);

        this.gridOptions.api.setRowData([]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/addresscompare/' + this.customerSelect.value + '/validate', formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        }).then((response) => {
            if (response.status === 200) {
                this.clearMessages();

                this.gridDiv.style.display = "flex";
                this.records = response.data;

                let allValid = true;

                for (let d of this.records) {
                    if (!d.isValid) {
                        this.gridOptions.columnApi.setColumnVisible('validationMessage', true);
                        allValid = false;
                        break;
                    }
                }

                this.gridOptions.api.setRowData(this.records);
                this.resizeColumns();

                if (this.records.length > 0 && allValid) {
                    this.uploadButton.disabled = false;
                }
            }
            else {
                console.log("bad request");
            }
        }).catch((error) => {
            this.clearMessages();
            this.addMessage("There was an error parsing the file.  The data is not in the correct format.  Please check the file and try again.", true);
            console.log(error.response.data);
        });
    }


    private async uploadFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Uploading file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);
        this.gridOptions.api.setRowData([]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/addresscompare', this.records)
            .then((response) => {
                if (response.status === 200) {
                    this.clearMessages();
                    this.records = [];

                    let res = response.data;


                    this.addMessage("Locations Uploaded!  " + res.recordsAdded + " records Added  :  " + res.recordsUpdated + " records Updated  :  " + res.recordsDeleted + " records Deleted", false);
                    this.uploadButton.disabled = true;
                }
                else {
                    console.log("bad request");
                }
            }).catch((error) => {
                this.clearMessages();
                this.addMessage("There was an error creating the records.  Please check the file and try again.", true);
                console.log(error.response.data);
            });
    }


    private clearMessages(): void {
        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;
        statusDiv.innerHTML = "";

        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "none";
    }

    private addMessage(message: string, error: boolean = false): void {
        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "flex";

        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;

        let d = document.createElement("div");
        d.classList.add("message");
        if (error) {
            d.classList.add("error");
        }
        let t = document.createTextNode(message);
        d.appendChild(t);

        statusDiv.appendChild(d);
    }
}




class EmployeePDFUpload {
    private data: any;
    private customerSelect: HTMLSelectElement;
    private fileInput: HTMLInputElement;

    private validateButton: HTMLButtonElement;
    private uploadButton: HTMLButtonElement;

    private records: any;
    private gridOptions: any;

    private gridDiv: HTMLDivElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        this.customerSelect = document.getElementById("customerId") as HTMLSelectElement;

        this.validateButton = document.getElementById("validate-button") as HTMLButtonElement;
        this.uploadButton = document.getElementById("upload-button") as HTMLButtonElement;

        this.fileInput = document.getElementById("file") as HTMLInputElement;

        if (this.data.customerId > 0) {
            this.customerSelect.disabled = true;
        }

        this.customerSelect.setAttribute("value", "");
        this.customerSelect.setAttribute("data-old-value", "");

        let select = new SlimSelect({
            select: this.customerSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        this.customerSelect.addEventListener('change', (evt) => {
            if (this.customerSelect.value === "") {
                this.validateButton.disabled = true;
                this.uploadButton.disabled = true;
            }
            else {
                if (this.fileInput.value === "") {
                    this.validateButton.disabled = true;
                    this.uploadButton.disabled = true;
                }
                else {
                    this.validateButton.disabled = false;
                }
            }
        });

        this.fileInput.addEventListener('change', (evt) => {
            if (this.fileInput.value === "") {
                this.validateButton.disabled = true;
                this.uploadButton.disabled = true;
            }
            else {
                if (this.customerSelect.value === "") {
                    this.validateButton.disabled = true;
                    this.uploadButton.disabled = true;
                }
                else {
                    this.validateButton.disabled = false;
                }
            }
        });

        this.validateButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.validateFile();
        });


        this.uploadButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.uploadFile();
        });

        app.common.HideButton("goback");

        let columnDefs = [
            {
                headerName: "Is Valid",
                field: "isValid",
                hide: true,
                lockVisible: true,
            },
            {
                headerName: "Error",
                field: "validationMessage",
                hide: true,
                lockVisible: true,
            },
            {
                headerName: "Action",
                field: "action",
                width: 100,
            },

            {
                headerName: "Name",
                field: "name"
            },
            {
                headerName: "Email",
                field: "email"
            },
            {
                headerName: "States - English",
                field: "pdfStates"
            },
            {
                headerName: "States - Spanish",
                field: "pdfStatesSpanish"
            },
            {
                headerName: "Renewal Date",
                field: "renewalDate"
            }
        ];


        this.gridOptions = app.common.GetDefaultGridOptions();

        this.gridOptions.onGridReady = () => { }

        this.gridOptions.onFirstDataRendered = (params) => { this.resizeColumns(); }

        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.rowData = null;

        this.gridDiv = document.querySelector(".grid-placeholder") as HTMLDivElement;

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.getRowClass = (params) => {
            if (params.data.isValid) {
                return 'good-record';
            } else {
                return 'bad-record';
            }
        };
    }

    private resizeColumns() {
        var allColumnIds = [];
        this.gridOptions.columnApi.getAllColumns().forEach(function (column) {
            allColumnIds.push(column.colId);
        });
        this.gridOptions.columnApi.autoSizeColumns(allColumnIds, true);
    }

    private async validateFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Validating file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);

        this.records = [];

        let formData = new FormData();
        formData.append("csv", this.fileInput.files[0]);

        this.gridOptions.api.setRowData([]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/employee-pdfs/' + this.customerSelect.value + '/validate', formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        }).then((response) => {
            if (response.status === 200) {
                this.clearMessages();

                this.gridDiv.style.display = "flex";
                this.records = response.data;

                let allValid = true;

                for (let d of this.records) {
                    if (!d.isValid) {
                        this.gridOptions.columnApi.setColumnVisible('validationMessage', true);
                        allValid = false;
                        break;
                    }
                }

                this.gridOptions.api.setRowData(this.records);
                this.resizeColumns();

                if (this.records.length > 0 && allValid) {
                    this.uploadButton.disabled = false;
                }
            }
            else {
                console.log("bad request");
            }
        }).catch((error) => {
            this.clearMessages();
            this.addMessage("There was an error parsing the file.  The data is not in the correct format.  Please check the file and try again.", true);
            console.log(error.response.data);
        });
    }

    private async uploadFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Uploading file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);
        this.gridOptions.api.setRowData([]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/employee-pdfs/' + this.customerSelect.value + '/create', this.records)
            .then((response) => {
                if (response.status === 200) {
                    this.clearMessages();
                    this.records = [];

                    let res = response.data;


                    this.addMessage("Employees Uploaded!  " + res.recordsAdded + " records Added  :  " + res.recordsUpdated + " records Updated  :  " + res.recordsDeleted + " records Deleted", false);
                    this.uploadButton.disabled = true;
                }
                else {
                    console.log("bad request");
                }
            }).catch((error) => {
                this.clearMessages();
                this.addMessage("There was an error creating the records.  Please check the file and try again.", true);
                console.log(error.response.data);
            });
    }


    private clearMessages(): void {
        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;
        statusDiv.innerHTML = "";

        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "none";
    }

    private addMessage(message: string, error: boolean = false): void {
        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "flex";

        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;

        let d = document.createElement("div");
        d.classList.add("message");
        if (error) {
            d.classList.add("error");
        }
        let t = document.createTextNode(message);
        d.appendChild(t);

        statusDiv.appendChild(d);
    }
}



class MultiCustomerUpload {
    private data: any;
    private fileInput: HTMLInputElement;

    private validateButton: HTMLButtonElement;
    private uploadButton: HTMLButtonElement;

    private records: any;
    private gridOptions: any;

    private gridDiv: HTMLDivElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {

        this.validateButton = document.getElementById("validate-button") as HTMLButtonElement;
        this.uploadButton = document.getElementById("upload-button") as HTMLButtonElement;

        this.fileInput = document.getElementById("file") as HTMLInputElement;


        this.fileInput.addEventListener('change', (evt) => {
            if (this.fileInput.value === "") {
                this.validateButton.disabled = true;
                this.uploadButton.disabled = true;
            }
            else {
                this.validateButton.disabled = false;
                this.uploadButton.disabled = true;
            }
        });


        this.validateButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.validateFile();
        });

        this.uploadButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.uploadFile();
        });


        app.common.HideButton("goback");



        let columnDefs = [
            {
                headerName: "Is Valid",
                field: "isValid",
                hide: true,
                lockVisible: true,
            },
            {
                headerName: "Error",
                field: "validationMessage",
                hide: true,
                lockVisible: true,
            },
            {
                headerName: "Action",
                field: "action",
                width: 100,
            },
            {
                headerName: "LocationId",
                field: "locationId",
                width: 100,
            },
            {
                headerName: "CppCustId",
                field: "cppCustId",
                width: 100
            },
            {
                headerName: "Status",
                field: "status",
                width: 100
            },
            {
                headerName: "Location Start Date",
                field: "locationStartDate",
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                },
            },
            {
                headerName: "Subscription Start Date",
                field: "subscriptionStartDate",
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                },
            },
            {
                headerName: "Subscrption End Date",
                field: "subscriptionEndDate",
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                },
            },
            {
                headerName: "Subscription End Date Entered",
                field: "subscriptionEndDateEntered",
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                },
            },
            {
                headerName: "Invoice Number",
                field: "invoiceNumber"
            },
            {
                headerName: "Plan Year",
                field: "planYear"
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
                field: "address1"
            },
            {
                headerName: "Address 2",
                field: "address2"
            },
            {
                headerName: "City",
                field: "city"
            },
            {
                headerName: "State",
                field: "state"
            },
            {
                headerName: "Zip",
                field: "zip"
            },
            {
                headerName: "Phone",
                field: "phone"
            },
            {
                headerName: "Special Instructions",
                field: "specialInstructions"
            },
            {
                headerName: "Custom Code",
                field: "customCode"
            },
        ];
        
        // item columns from 1 to 75 with a loop
        for (let i = 1; i <= 75; i++) {
            columnDefs.push({
                headerName: "Qty " + i,
                field: "qty" + i
            });
            columnDefs.push({
                headerName: "Item " + i,
                field: "item" + i
            });
            columnDefs.push({
                headerName: "Desc " + i,
                field: "desc" + i
            });
            columnDefs.push({
                headerName: "Price " + i,
                field: "price" + i
            });
        }

        this.gridOptions = app.common.GetDefaultGridOptions();

        this.gridOptions.onGridReady = () => { }

        this.gridOptions.onFirstDataRendered = (params) => { this.resizeColumns(); }

        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.rowData = null;

        this.gridDiv = document.querySelector(".grid-placeholder") as HTMLDivElement;

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.getRowClass = (params) => {
            if (params.data.isValid) {
                return 'good-record';
            } else {
                return 'bad-record';
            }
        };
    }

    private resizeColumns() {
        var allColumnIds = [];
        this.gridOptions.columnApi.getAllColumns().forEach(function (column) {
            allColumnIds.push(column.colId);
        });
        this.gridOptions.columnApi.autoSizeColumns(allColumnIds, true);
    }


    private async validateFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Validating file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);

        this.records = [];

        let formData = new FormData();
        formData.append("csv", this.fileInput.files[0]);

        this.gridOptions.api.setRowData([]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/multi-customer/validate', formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        }).then((response) => {
            if (response.status === 200) {
                this.clearMessages();

                this.gridDiv.style.display = "flex";
                this.records = response.data;

                let allValid = true;

                for (let d of this.records) {
                    if (!d.isValid) {
                        this.gridOptions.columnApi.setColumnVisible('validationMessage', true);
                        allValid = false;
                        break;
                    }
                }
                
                var rowData = [];

                for (let d of this.records) {
                    var row = {
                        isValid: d.isValid,
                        validationMessage: d.validationMessage,
                        action: d.data.action,
                        locationId: d.data.locationId,
                        cppCustId: d.data.cppCustId,
                        status: d.data.status,
                        startDate: d.data.startDate,
                        endDate: d.data.endDate,
                        locationStartDate: d.data.locationStartDate,
                        subscriptionStartDate: d.data.subscriptionStartDate,
                        subscriptionEndDate: d.data.subscriptionEndDate,
                        subscriptionEndDateEntered: d.data.subscriptionEndDateEntered,
                        invoiceNumber: d.data.invoiceNumber,
                        planYear: d.data.planYear,
                        name: d.data.name,
                        attention: d.data.attention,
                        address1: d.data.address1,
                        address2: d.data.address2,
                        city: d.data.city,
                        state: d.data.state,
                        zip: d.data.zip,
                        phone: d.data.phone,
                        specialInstructions: d.data.specialInstructions,
                        customCode: d.data.customCode
                    };

                    if (d.data.items) {
                        var keys = Object.keys(d.data.items);

                        keys.forEach((key, index) => {
                            var item = d.data.items[key];

                            row["qty" + (key)] = item.qty;
                            row["item" + (key)] = item.item;
                            row["desc" + (key)] = item.desc;
                            row["price" + (key)] = item.price;
                        })
                    }

                    rowData.push(row);
                }

                this.gridOptions.api.setRowData(rowData);
                this.resizeColumns();

                if (this.records.length > 0 && allValid) {
                    this.uploadButton.disabled = false;
                }
            }
            else {
                console.log("bad request");
            }
        }).catch((error) => {
            this.clearMessages();
            this.addMessage("There was an error parsing the file.  The data is not in the correct format.  Please check the file and try again.", true);
            console.log(error.response.data);
        });
    }



    private async uploadFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Uploading file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);
        this.gridOptions.api.setRowData([]);

        this.validateButton.disabled = true;
        this.uploadButton.disabled = true;

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/multi-customer/create', this.records)
            .then((response) => {
                if (response.status === 200) {
                    this.clearMessages();
                    this.records = [];

                    let res = response.data;


                    this.addMessage(res.recordsUpdated + " Locations Updated", false);
                    this.validateButton.disabled = false;
                }
                else {
                    console.log("bad request");
                }
            }).catch((error) => {
                this.clearMessages();
                this.addMessage("There was an error creating the records.  Please check the file and try again.", true);
                console.log(error.response.data);

                this.validateButton.disabled = false;
            });
    }


    private clearMessages(): void {
        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;
        statusDiv.innerHTML = "";

        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "none";
    }

    private addMessage(message: string, error: boolean = false): void {
        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "flex";

        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;

        let d = document.createElement("div");
        d.classList.add("message");
        if (error) {
            d.classList.add("error");
        }
        let t = document.createTextNode(message);
        d.appendChild(t);

        statusDiv.appendChild(d);
    }
}

class CustomersUpload {
    private data: any;
    private fileInput: HTMLInputElement;

    private validateButton: HTMLButtonElement;
    private uploadButton: HTMLButtonElement;

    private records: any;
    private gridOptions: any;

    private gridDiv: HTMLDivElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {

        this.validateButton = document.getElementById("validate-button") as HTMLButtonElement;
        this.uploadButton = document.getElementById("upload-button") as HTMLButtonElement;

        this.fileInput = document.getElementById("file") as HTMLInputElement;


        this.fileInput.addEventListener('change', (evt) => {
            if (this.fileInput.value === "") {
                this.validateButton.disabled = true;
                this.uploadButton.disabled = true;
            }
            else {
                this.validateButton.disabled = false;
                this.uploadButton.disabled = true;
            }
        });


        this.validateButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.validateFile();
        });

        this.uploadButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.uploadFile();
        });


        app.common.HideButton("goback");



        let columnDefs = [
            {
                headerName: "Is Valid",
                field: "isValid",
                hide: true,
                lockVisible: true,
            },
            {
                headerName: "Error",
                field: "validationMessage",
                hide: true,
                lockVisible: true,
            },
            {
                headerName: "Name",
                field: "name"
            },
            {
                headerName: "Customer Type",
                field: "customerType"
            },
            {
                headerName: "Default Plan Year",
                field: "defaultPlanYear"
            },
            {
                headerName: "Default Shipping Method",
                field: "defaultShippingMethod"
            },
            {
                headerName: "Sales Rep",
                field: "salesRep"
            },
            {
                headerName: "Blanket PO",
                field: "blanketPO"
            },
            {
                headerName: "Custom Code",
                field: "customCode"
            },
            {
                headerName: "Bill To Email",
                field: "billToEmail"
            },
            {
                headerName: "Email CC 1",
                field: "emailCC1"
            },
            {
                headerName: "Email CC 2",
                field: "emailCC2"
            },
            {
                headerName: "Email CC 3",
                field: "emailCC3"
            },
            {
                headerName: "Email CC 4",
                field: "emailCC4"
            },
            {
                headerName: "Email CC 5",
                field: "emailCC5"
            },
            {
                headerName: "Invoice Frequency",
                field: "invoiceFrequency"
            },
            {
                headerName: "Installment Frequency",
                field: "installmentFrequency"
            },
            {
                headerName: "By Location",
                field: "byLocation"
            },
            {
                headerName: "By Address Group",
                field: "byAddressGroup"
            },
            {
                headerName: "By Purchase Order",
                field: "byPurchaseOrder"
            },
            {
                headerName: "Manual Upload",
                field: "manualUpload"
            },
            {
                headerName: "Billing Terms",
                field: "billingTerms"
            },
            {
                headerName: "Subscription End Date Entered",
                field: "subscriptionEndDateEntered",
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                },
            },
            {
                headerName: "Notes",
                field: "notes"
            },
            {
                headerName: "Memo",
                field: "memo"
            },
            {
                headerName: "New Order Shipping Cost",
                field: "pricingNewOrderShippingCost"
            },
            {
                headerName: "1CPP 50",
                field: "pricing1CPP50"
            },
            {
                headerName: "2CPP 50",
                field: "pricing2CPP50"
            },
            {
                headerName: "3CPP 50",
                field: "pricing3CPP50"
            },
            {
                headerName: "Ecompliance Single",
                field: "pricingEcomplianceSingle"
            },
            {
                headerName: "Ecompliance All US",
                field: "pricingEcomplianceAllUS"
            },
        ];

        this.gridOptions = app.common.GetDefaultGridOptions();

        this.gridOptions.onGridReady = () => { }

        this.gridOptions.onFirstDataRendered = (params) => { this.resizeColumns(); }

        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.rowData = null;

        this.gridDiv = document.querySelector(".grid-placeholder") as HTMLDivElement;

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.getRowClass = (params) => {
            if (params.data.isValid) {
                return 'good-record';
            } else {
                return 'bad-record';
            }
        };
    }

    private resizeColumns() {
        var allColumnIds = [];
        this.gridOptions.columnApi.getAllColumns().forEach(function (column) {
            allColumnIds.push(column.colId);
        });
        this.gridOptions.columnApi.autoSizeColumns(allColumnIds, true);
    }


    private async validateFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Validating file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);

        this.records = [];

        let formData = new FormData();
        formData.append("csv", this.fileInput.files[0]);

        this.gridOptions.api.setRowData([]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/customers/validate', formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        }).then((response) => {
            if (response.status === 200) {
                this.clearMessages();

                this.gridDiv.style.display = "flex";
                this.records = response.data;

                let allValid = true;

                for (let d of this.records) {
                    if (!d.isValid) {
                        this.gridOptions.columnApi.setColumnVisible('validationMessage', true);
                        allValid = false;
                        break;
                    }
                }

                var rowData = [];

                for (let d of this.records) {
                    var row = {
                        isValid: d.isValid,
                        validationMessage: d.validationMessage,
                        name: d.data.name,
                        customerType: d.data.customerType,
                        defaultPlanYear: d.data.defaultPlanYear,
                        defaultShippingMethod: d.data.defaultShippingMethod,
                        salesRep: d.data.salesRep,
                        blanketPO: d.data.blanketPO,
                        customCode: d.data.customCode,
                        billToEmail: d.data.billToEmail,
                        emailCC1: d.data.emailCC1,
                        emailCC2: d.data.emailCC2,
                        emailCC3: d.data.emailCC3,
                        emailCC4: d.data.emailCC4,
                        emailCC5: d.data.emailCC5,
                        invoiceFrequency: d.data.invoiceFrequency,
                        installmentFrequency: d.data.installmentFrequency,
                        byLocation: d.data.byLocation,
                        byAddressGroup: d.data.byAddressGroup,
                        byPurchaseOrder: d.data.byPurchaseOrder,
                        manualUpload: d.data.manualUpload,
                        billingTerms: d.data.billingTerms,
                        subscriptionEndDateEntered: d.data.subscriptionEndDateEntered,
                        notes: d.data.notes,
                        memo: d.data.memo,
                        pricingNewOrderShippingCost: d.data.pricingNewOrderShippingCost,
                        pricing1CPP50: d.data.pricing1CPP50,
                        pricing2CPP50: d.data.pricing2CPP50,
                        pricing3CPP50: d.data.pricing3CPP50,
                        pricingEcomplianceSingle: d.data.pricingEcomplianceSingle,
                        pricingEcomplianceAllUS: d.data.pricingEcomplianceAllUS
                    };

                    rowData.push(row);
                }

                this.gridOptions.api.setRowData(rowData);
                this.resizeColumns();

                if (this.records.length > 0 && allValid) {
                    this.uploadButton.disabled = false;
                }
            }
            else {
                console.log("bad request");
            }
        }).catch((error) => {
            this.clearMessages();
            this.addMessage("There was an error parsing the file.  The data is not in the correct format.  Please check the file and try again.", true);
            console.log(error.response.data);
        });
    }



    private async uploadFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Uploading file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);
        this.gridOptions.api.setRowData([]);

        this.validateButton.disabled = true;
        this.uploadButton.disabled = true;

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/customers/create', this.records)
            .then((response) => {
                if (response.status === 200) {
                    this.clearMessages();
                    this.records = [];

                    let res = response.data;


                    this.addMessage(res.recordsAdded + " Customers Created", false);
                    this.validateButton.disabled = false;
                }
                else {
                    console.log("bad request");
                }
            }).catch((error) => {
                this.clearMessages();
                this.addMessage("There was an error creating the records.  Please check the file and try again.", true);
                console.log(error.response.data);

                this.validateButton.disabled = false;
            });
    }


    private clearMessages(): void {
        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;
        statusDiv.innerHTML = "";

        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "none";
    }

    private addMessage(message: string, error: boolean = false): void {
        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "flex";

        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;

        let d = document.createElement("div");
        d.classList.add("message");
        if (error) {
            d.classList.add("error");
        }
        let t = document.createTextNode(message);
        d.appendChild(t);

        statusDiv.appendChild(d);
    }
}


class PricingUpload {
    private data: any;
    private fileInput: HTMLInputElement;

    private validateButton: HTMLButtonElement;
    private uploadButton: HTMLButtonElement;

    private records: any;
    private gridOptions: any;

    private gridDiv: HTMLDivElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {

        this.validateButton = document.getElementById("validate-button") as HTMLButtonElement;
        this.uploadButton = document.getElementById("upload-button") as HTMLButtonElement;

        this.fileInput = document.getElementById("file") as HTMLInputElement;


        this.fileInput.addEventListener('change', (evt) => {
            if (this.fileInput.value === "") {
                this.validateButton.disabled = true;
                this.uploadButton.disabled = true;
            }
            else {
                this.validateButton.disabled = false;
                this.uploadButton.disabled = true;
            }
        });


        this.validateButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.validateFile();
        });

        this.uploadButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.uploadFile();
        });


        app.common.HideButton("goback");



        let columnDefs = [
            {
                headerName: "Customer Id",
                field: "customerId"
            },
            {
                headerName: "1CPP FED",
                field: "fed1yr"
            },
            {
                headerName: "1CPP 50",
                field: "cpp501yr"
            },
            {
                headerName: "1CPP 60",
                field: "cpp601yr"
            },
            {
                headerName: "1CPP 80",
                field: "cpp801yr"
            },
            {
                headerName: "2CPP FED",
                field: "fed2yr"
            },
            {
                headerName: "2CPP 50",
                field: "cpp502yr"
            },
            {
                headerName: "2CPP 60",
                field: "cpp602yr"
            },
            {
                headerName: "2CPP 80",
                field: "cpp802yr"
            },
            {
                headerName: "3CPP FED",
                field: "fed3yr"
            },
            {
                headerName: "3CPP 50",
                field: "cpp503yr"
            },
            {
                headerName: "3CPP 60",
                field: "cpp603yr"
            },
            {
                headerName: "3CPP 80",
                field: "cpp803yr"
            },
            {
                headerName: "New Order Shipping Cost",
                field: "newOrderShippingCost"
            },
            {
                headerName: "Replacement Shipping Cost",
                field: "replacementShippingCost"
            },
            {
                headerName: "Preorder",
                field: "preorder"
            },
            {
                headerName: "Preorder Shipping Cost",
                field: "preOrderShippingCost"
            },
            {
                headerName: "Canadian Shipping Cost",
                field: "canadianShippingCost"
            },
            {
                headerName: "Is Valid",
                field: "isValid",
                hide: true,
                lockVisible: true,
            },
            {
                headerName: "Error",
                field: "validationMessage",
                hide: true,
                lockVisible: true,
            }
        ];

        this.gridOptions = app.common.GetDefaultGridOptions();

        this.gridOptions.onGridReady = () => { }

        this.gridOptions.onFirstDataRendered = (params) => { this.resizeColumns(); }

        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.rowData = null;

        this.gridDiv = document.querySelector(".grid-placeholder") as HTMLDivElement;

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.getRowClass = (params) => {
            if (params.data.isValid) {
                return 'good-record';
            } else {
                return 'bad-record';
            }
        };
        //this.fileInput = new PixComponents.FileInput('.upload-placeholder', {
        //    width: 600,
        //    placeholder: "Please select a file to upload..."
        //});
    }

    private resizeColumns() {
        var allColumnIds = [];
        this.gridOptions.columnApi.getAllColumns().forEach(function (column) {
            allColumnIds.push(column.colId);
        });
        this.gridOptions.columnApi.autoSizeColumns(allColumnIds, true);
    }


    private async validateFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Validating file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);

        this.records = [];

        let formData = new FormData();
        formData.append("csv", this.fileInput.files[0]);

        this.gridOptions.api.setRowData([]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/pricing/validate', formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        }).then((response) => {
            if (response.status === 200) {
                this.clearMessages();

                this.gridDiv.style.display = "flex";
                this.records = response.data;

                let allValid = true;

                for (let d of this.records) {
                    if (!d.isValid) {
                        this.gridOptions.columnApi.setColumnVisible('validationMessage', true);
                        allValid = false;
                        break;
                    }
                }

                this.gridOptions.api.setRowData(this.records);
                this.resizeColumns();

                if (this.records.length > 0 && allValid) {
                    this.uploadButton.disabled = false;
                }
            }
            else {
                console.log("bad request");
            }
        }).catch((error) => {
            this.clearMessages();
            this.addMessage("There was an error parsing the file.  The data is not in the correct format.  Please check the file and try again.", true);
            console.log(error.response.data);
        });
    }



    private async uploadFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Uploading file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);
        this.gridOptions.api.setRowData([]);

        this.validateButton.disabled = true;
        this.uploadButton.disabled = true;

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/pricing/create', this.records)
            .then((response) => {
                if (response.status === 200) {
                    this.clearMessages();
                    this.records = [];

                    let res = response.data;


                    this.addMessage("Pricing Uploaded!  " + res.recordsAdded + " records Added  :  " + res.recordsUpdated + " records Updated", false);
                    this.validateButton.disabled = false;
                }
                else {
                    console.log("bad request");
                }
            }).catch((error) => {
                this.clearMessages();
                this.addMessage("There was an error creating the records.  Please check the file and try again.", true);
                console.log(error.response.data);

                this.validateButton.disabled = false;
            });
    }


    private clearMessages(): void {
        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;
        statusDiv.innerHTML = "";

        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "none";
    }

    private addMessage(message: string, error: boolean = false): void {
        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "flex";

        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;

        let d = document.createElement("div");
        d.classList.add("message");
        if (error) {
            d.classList.add("error");
        }
        let t = document.createTextNode(message);
        d.appendChild(t);

        statusDiv.appendChild(d);
    }
}

class AddressGroupEmailsUpload {
    private data: any;
    private fileInput: HTMLInputElement;

    private validateButton: HTMLButtonElement;
    private uploadButton: HTMLButtonElement;

    private records: any;
    private gridOptions: any;

    private gridDiv: HTMLDivElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {

        this.validateButton = document.getElementById("validate-button") as HTMLButtonElement;
        this.uploadButton = document.getElementById("upload-button") as HTMLButtonElement;

        this.fileInput = document.getElementById("file") as HTMLInputElement;


        this.fileInput.addEventListener('change', (evt) => {
            if (this.fileInput.value === "") {
                this.validateButton.disabled = true;
                this.uploadButton.disabled = true;
            }
            else {
                this.validateButton.disabled = false;
                this.uploadButton.disabled = true;
            }
        });


        this.validateButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.validateFile();
        });

        this.uploadButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.uploadFile();
        });


        app.common.HideButton("goback");



        let columnDefs = [
            {
                headerName: "Customer ID",
                field: "cppCustId",
                suppressSizeToFit: true,
                width: 200,
            },
            {
                headerName: "Address Group",
                field: "addressGroup"
            },
            {
                headerName: "BillToEmail",
                field: "billToEmail"
            },
            {
                headerName: "EmailCC1",
                field: "emailCC1"
            },
            {
                headerName: "EmailCC2",
                field: "emailCC2"
            },
            {
                headerName: "EmailCC3",
                field: "emailCC3"
            },
            {
                headerName: "EmailCC4",
                field: "emailCC4"
            },
            {
                headerName: "EmailCC5",
                field: "emailCC5"
            },
            {
                headerName: "Is Valid",
                field: "isValid",
                hide: true,
                lockVisible: true,
            },
            {
                headerName: "Error",
                field: "validationMessage",
                hide: true,
                lockVisible: true,
            }
        ];

        this.gridOptions = app.common.GetDefaultGridOptions();

        this.gridOptions.onGridReady = () => { }

        this.gridOptions.onFirstDataRendered = (params) => { this.resizeColumns(); }

        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.rowData = null;

        this.gridDiv = document.querySelector(".grid-placeholder") as HTMLDivElement;

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.getRowClass = (params) => {
            if (params.data.isValid) {
                return 'good-record';
            } else {
                return 'bad-record';
            }
        };
        //this.fileInput = new PixComponents.FileInput('.upload-placeholder', {
        //    width: 600,
        //    placeholder: "Please select a file to upload..."
        //});
    }

    private resizeColumns() {
        var allColumnIds = [];
        this.gridOptions.columnApi.getAllColumns().forEach(function (column) {
            allColumnIds.push(column.colId);
        });
        this.gridOptions.columnApi.autoSizeColumns(allColumnIds, true);
    }


    private async validateFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Validating file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);

        this.records = [];

        let formData = new FormData();
        formData.append("csv", this.fileInput.files[0]);

        this.gridOptions.api.setRowData([]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/address-groups/emails/validate', formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        }).then((response) => {
            if (response.status === 200) {
                this.clearMessages();

                this.gridDiv.style.display = "flex";
                this.records = response.data;

                let allValid = true;

                for (let d of this.records) {
                    if (!d.isValid) {
                        this.gridOptions.columnApi.setColumnVisible('validationMessage', true);
                        allValid = false;
                        break;
                    }
                }

                this.gridOptions.api.setRowData(this.records);
                this.resizeColumns();

                if (this.records.length > 0 && allValid) {
                    this.uploadButton.disabled = false;
                }
            }
            else {
                console.log("bad request");
            }
        }).catch((error) => {
            this.clearMessages();
            this.addMessage("There was an error parsing the file.  The data is not in the correct format.  Please check the file and try again.", true);
            console.log(error.response.data);
        });
    }



    private async uploadFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Uploading file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);
        this.gridOptions.api.setRowData([]);

        this.validateButton.disabled = true;
        this.uploadButton.disabled = true;

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/address-groups/emails/update', this.records)
            .then((response) => {
                if (response.status === 200) {
                    this.clearMessages();
                    this.records = [];

                    let res = response.data;


                    this.addMessage("Emails Uploaded!  " + res.recordsAdded + " records Added  :  " + res.recordsUpdated + " records Updated", false);
                    this.validateButton.disabled = false;
                }
                else {
                    console.log("bad request");
                }
            }).catch((error) => {
                this.clearMessages();
                this.addMessage("There was an error creating the records.  Please check the file and try again.", true);
                console.log(error.response.data);

                this.validateButton.disabled = false;
            });
    }


    private clearMessages(): void {
        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;
        statusDiv.innerHTML = "";

        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "none";
    }

    private addMessage(message: string, error: boolean = false): void {
        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "flex";

        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;

        let d = document.createElement("div");
        d.classList.add("message");
        if (error) {
            d.classList.add("error");
        }
        let t = document.createTextNode(message);
        d.appendChild(t);

        statusDiv.appendChild(d);
    }
}

class LocationEmailsUpload {
    private data: any;
    private fileInput: HTMLInputElement;

    private validateButton: HTMLButtonElement;
    private uploadButton: HTMLButtonElement;

    private records: any;
    private gridOptions: any;

    private gridDiv: HTMLDivElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {

        this.validateButton = document.getElementById("validate-button") as HTMLButtonElement;
        this.uploadButton = document.getElementById("upload-button") as HTMLButtonElement;

        this.fileInput = document.getElementById("file") as HTMLInputElement;


        this.fileInput.addEventListener('change', (evt) => {
            if (this.fileInput.value === "") {
                this.validateButton.disabled = true;
                this.uploadButton.disabled = true;
            }
            else {
                this.validateButton.disabled = false;
                this.uploadButton.disabled = true;
            }
        });


        this.validateButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.validateFile();
        });

        this.uploadButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.uploadFile();
        });


        app.common.HideButton("goback");



        let columnDefs = [
            {
                headerName: "Customer ID",
                field: "cppCustId",
                suppressSizeToFit: true,
                width: 200,
            },
            {
                headerName: "Location ID",
                field: "locationId",
                suppressSizeToFit: true,
                width: 200,
            },
            {
                headerName: "QR Code Email",
                field: "qrCodeEmail"
            },
            {
                headerName: "BillToEmail",
                field: "billToEmail"
            },
            {
                headerName: "EmailCC1",
                field: "emailCC1"
            },
            {
                headerName: "EmailCC2",
                field: "emailCC2"
            },
            {
                headerName: "EmailCC3",
                field: "emailCC3"
            },
            {
                headerName: "EmailCC4",
                field: "emailCC4"
            },
            {
                headerName: "EmailCC5",
                field: "emailCC5"
            },
            {
                headerName: "Is Valid",
                field: "isValid",
                hide: true,
                lockVisible: true,
            },
            {
                headerName: "Error",
                field: "validationMessage",
                hide: true,
                lockVisible: true,
            }
        ];

        this.gridOptions = app.common.GetDefaultGridOptions();

        this.gridOptions.onGridReady = () => { }

        this.gridOptions.onFirstDataRendered = (params) => { this.resizeColumns(); }

        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.rowData = null;

        this.gridDiv = document.querySelector(".grid-placeholder") as HTMLDivElement;

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.getRowClass = (params) => {
            if (params.data.isValid) {
                return 'good-record';
            } else {
                return 'bad-record';
            }
        };
        //this.fileInput = new PixComponents.FileInput('.upload-placeholder', {
        //    width: 600,
        //    placeholder: "Please select a file to upload..."
        //});
    }

    private resizeColumns() {
        var allColumnIds = [];
        this.gridOptions.columnApi.getAllColumns().forEach(function (column) {
            allColumnIds.push(column.colId);
        });
        this.gridOptions.columnApi.autoSizeColumns(allColumnIds, true);
    }


    private async validateFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Validating file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);

        this.records = [];

        let formData = new FormData();
        formData.append("csv", this.fileInput.files[0]);

        this.gridOptions.api.setRowData([]);

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/locations/emails/validate', formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        }).then((response) => {
            if (response.status === 200) {
                this.clearMessages();

                this.gridDiv.style.display = "flex";
                this.records = response.data;

                let allValid = true;

                for (let d of this.records) {
                    if (!d.isValid) {
                        this.gridOptions.columnApi.setColumnVisible('validationMessage', true);
                        allValid = false;
                        break;
                    }
                }

                this.gridOptions.api.setRowData(this.records);
                this.resizeColumns();

                if (this.records.length > 0 && allValid) {
                    this.uploadButton.disabled = false;
                }
            }
            else {
                console.log("bad request");
            }
        }).catch((error) => {
            this.clearMessages();
            this.addMessage("There was an error parsing the file.  The data is not in the correct format.  Please check the file and try again.", true);
            console.log(error.response.data);
        });
    }



    private async uploadFile() {
        this.gridDiv.style.display = "none";
        this.clearMessages();
        this.addMessage("Uploading file... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);
        this.gridOptions.api.setRowData([]);

        this.validateButton.disabled = true;
        this.uploadButton.disabled = true;

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/locations/emails/update', this.records)
            .then((response) => {
                if (response.status === 200) {
                    this.clearMessages();
                    this.records = [];

                    let res = response.data;


                    this.addMessage("Emails Uploaded!  " + res.recordsUpdated + " records Updated", false);
                    this.validateButton.disabled = false;
                }
                else {
                    console.log("bad request");
                }
            }).catch((error) => {
                this.clearMessages();
                this.addMessage("There was an error creating the records.  Please check the file and try again.", true);
                console.log(error.response.data);

                this.validateButton.disabled = false;
            });
    }


    private clearMessages(): void {
        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;
        statusDiv.innerHTML = "";

        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "none";
    }

    private addMessage(message: string, error: boolean = false): void {
        let resultPanel = document.getElementById("resultsPanel") as HTMLDivElement;
        resultPanel.style.display = "flex";

        let statusDiv = document.getElementById("statusMessage") as HTMLDivElement;

        let d = document.createElement("div");
        d.classList.add("message");
        if (error) {
            d.classList.add("error");
        }
        let t = document.createTextNode(message);
        d.appendChild(t);

        statusDiv.appendChild(d);
    }
}