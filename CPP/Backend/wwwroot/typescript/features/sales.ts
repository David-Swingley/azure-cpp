class ItemCounts {
    private data: any;
    private fileInput: HTMLInputElement;

    private validateButton: HTMLButtonElement;
    private calcButton: HTMLButtonElement;

    private records: any;
    private gridOptions: any;

    private gridDiv: HTMLDivElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {

        this.validateButton = document.getElementById("validate-button") as HTMLButtonElement;
        this.calcButton = document.getElementById("calc-button") as HTMLButtonElement;

        this.fileInput = document.getElementById("file") as HTMLInputElement;


        this.fileInput.addEventListener('change', (evt) => {
            if (this.fileInput.value === "") {
                this.validateButton.disabled = true;
                this.calcButton.disabled = true;
            }
            else {
                this.validateButton.disabled = false;
            }
        });

        this.validateButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.validateFile();
        });

        this.calcButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.getCounts();
        });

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
                headerName: "Qty 1",
                field: "qty1"
            },
            {
                headerName: "Item 1",
                field: "item1"
            },
            {
                headerName: "Desc 1",
                field: "desc1"
            },
            {
                headerName: "Qty 2",
                field: "qty2"
            },
            {
                headerName: "Item 2",
                field: "item2"
            },
            {
                headerName: "Desc 2",
                field: "desc2"
            },
            {
                headerName: "Qty 3",
                field: "qty3"
            },
            {
                headerName: "Item 3",
                field: "item3"
            },
            {
                headerName: "Desc 3",
                field: "desc3"
            },
            {
                headerName: "Qty 4",
                field: "qty4"
            },
            {
                headerName: "Item 4",
                field: "item4"
            },
            {
                headerName: "Desc 4",
                field: "desc4"
            },
            {
                headerName: "Qty 5",
                field: "qty5"
            },
            {
                headerName: "Item 5",
                field: "item5"
            },
            {
                headerName: "Desc 5",
                field: "desc5"
            },
            {
                headerName: "Qty 6",
                field: "qty6"
            },
            {
                headerName: "Item 6",
                field: "item6"
            },
            {
                headerName: "Desc 6",
                field: "desc6"
            },
            {
                headerName: "Qty 7",
                field: "qty7"
            },
            {
                headerName: "Item 7",
                field: "item7"
            },
            {
                headerName: "Desc 7",
                field: "desc7"
            },
            {
                headerName: "Qty 8",
                field: "qty8"
            },
            {
                headerName: "Item 8",
                field: "item8"
            },
            {
                headerName: "Desc 8",
                field: "desc8"
            },
            {
                headerName: "Qty 9",
                field: "qty9"
            },
            {
                headerName: "Item 9",
                field: "item9"
            },
            {
                headerName: "Desc 9",
                field: "desc9"
            },
            {
                headerName: "Qty 10",
                field: "qty10"
            },
            {
                headerName: "Item 10",
                field: "item10"
            },
            {
                headerName: "Desc 10",
                field: "desc10"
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

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/sales/item-counts/validate', formData, {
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
                    this.calcButton.disabled = false;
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
        this.addMessage("Calculating counts... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);
        this.gridOptions.api.setRowData([]);

        let ids = document.getElementById("records") as HTMLInputElement;
        ids.value = JSON.stringify(this.records);

        let form = document.getElementsByName("exportform")[0] as HTMLFormElement;
        form.action = app.data.config.apiUrl + "exports/sales/item-counts";
        form.submit();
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

class RenewalReport {
    private data: any;
    private gridOptions: any;
    private columnDefs: any;

    private startDate: HTMLInputElement;
    private endDate: HTMLInputElement;

    private customerSelect: HTMLSelectElement;
    private salesSelect: HTMLSelectElement;

    private exportButton: HTMLButtonElement;
    private runReportButton: HTMLButtonElement;


    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        this.startDate = document.getElementById("expirationStartDate") as HTMLInputElement;
        this.endDate = document.getElementById("expirationEndDate") as HTMLInputElement;

        let sd = new Date();
        let ed = new Date();

        ed.setDate(sd.getDate() + 30);

        flatpickr(this.endDate, {
            defaultDate: ed.toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }),
            dateFormat: "m/d/Y",
            maxDate: new Date().fp_incr(365),
            minDate: new Date().fp_incr(-90),
            monthSelectorType: "static",
            allowInput: true
        });


        flatpickr(this.startDate, {
            defaultDate: sd.toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }),
            dateFormat: "m/d/Y",
            maxDate: new Date().fp_incr(365),
            minDate: new Date().fp_incr(-90),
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


        this.salesSelect = document.getElementById("salesRep") as HTMLSelectElement;
        this.salesSelect.setAttribute("value", "");
        this.salesSelect.setAttribute("data-old-value", "");

        let selectSalesRep = new SlimSelect({
            select: this.salesSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        this.exportButton = document.getElementById("export-button") as HTMLButtonElement;
        this.runReportButton = document.getElementById("run-report-button") as HTMLButtonElement;


        this.runReportButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.runReportButton.disabled = true;
            this.exportButton.disabled = true;

            this.getRenewalReport();
        });

        this.exportButton.addEventListener('click', (evt) => {
            document.body.style.cursor = "wait";

            this.exportButton.disabled = true;
            this.exportRenewalReport();
        });

        app.common.HideButton("goback");


        //setup results table
        this.columnDefs = [
            {
                headerName: "Customer Id",
                field: "customerId",
                suppressSizeToFit: true,
                width: 125,
            },
            {
                headerName: "Name",
                field: "customerName",
                suppressSizeToFit: true,
                width: 200,
            },
            {
                headerName: "Contacts",
                field: "customerLoginsStr",
                suppressSizeToFit: true,
                width: 300,
            },
            {
                headerName: "SalesRep",
                field: "salesRep",
                suppressSizeToFit: true,
                width: 100,
            },
            {
                headerName: "Expiration Date",
                field: "expirationDate",
                suppressSizeToFit: true,
                width: 150,
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                }
            },
            {
                headerName: "Number of Locations",
                field: "numberOfLocations",
                suppressSizeToFit: true,
                width: 100,
            },
            {
                headerName: "Prorated",
                field: "prorated",
                suppressSizeToFit: true,
                width: 100,
            },
            {
                headerName: "Fed1YR",
                field: "fed1yr",
                suppressSizeToFit: true,
                width: 100,
            },
            {
                headerName: "CPP501YR",
                field: "cpp501yr",
                suppressSizeToFit: true,
                width: 125,
            },
            {
                headerName: "CPP601YR",
                field: "cpp601yr",
                suppressSizeToFit: true,
                width: 125,
            },
            {
                headerName: "CPP801YR",
                field: "cpp801yr",
                suppressSizeToFit: true,
                width: 125,
            },
            {
                headerName: "Fed2YR",
                field: "fed2yr",
                suppressSizeToFit: true,
                width: 100,
            },
            {
                headerName: "CPP502YR",
                field: "cpp502yr",
                suppressSizeToFit: true,
                width: 125,
            },
            {
                headerName: "CPP602YR",
                field: "cpp602yr",
                suppressSizeToFit: true,
                width: 125,
            },
            {
                headerName: "CPP802YR",
                field: "cpp802yr",
                suppressSizeToFit: true,
                width: 125,
            },
            {
                headerName: "Fed3YR",
                field: "fed3yr",
                suppressSizeToFit: true,
                width: 100,
            },
            {
                headerName: "CPP503YR",
                field: "cpp503yr",
                suppressSizeToFit: true,
                width: 125,
            },
            {
                headerName: "CPP603YR",
                field: "cpp603yr",
                suppressSizeToFit: true,
                width: 125,
            },
            {
                headerName: "CPP803YR",
                field: "cpp803yr",
                suppressSizeToFit: true,
                width: 125,
            },
        ];


        this.gridOptions = app.common.GetDefaultGridOptions();
        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

    }


    private async getRenewalReport() {
        (document.querySelector(".grid-placeholder") as HTMLElement).style.display = "flex";

        this.gridOptions.api.setRowData([]);
        this.gridOptions.api.showLoadingOverlay()

        this.gridOptions.api.setColumnDefs(this.columnDefs);

        let vals = this.getSelectedFilters();

        const report = await axios.post(app.data.config.apiUrl + 'sales/renewal-report', vals);

        this.gridOptions.api.setRowData(report.data);
        this.runReportButton.disabled = false;
        this.exportButton.disabled = false;
    }


    private async exportRenewalReport() {

        let vals = this.getSelectedFilters();

        const parseDMY = s => {
            let [m, d, y] = s.split(/\D/);
            return new Date(y, m - 1, d, 0, 0, 0);
        };

        Utilities.SaveDownload(app.data.config.apiUrl + 'exports/renewal-report/' + vals.customerId + "/" + parseDMY(vals.expirationStartDate).toISOString() + "/" + parseDMY(vals.expirationEndDate).toISOString() + "/" + vals.salesRep, "RenewalReport.csv");

        document.body.style.cursor = "default";

        this.runReportButton.disabled = false;
        this.exportButton.disabled = false;
    }


    private getSelectedFilters(): any {
        return {
            customerId: this.customerSelect.value === "" ? 0 : this.customerSelect.value,
            salesRep: this.salesSelect.value,
            expirationStartDate: this.startDate.value,
            expirationEndDate: this.endDate.value
        }
    }
}

class PriceChangeReport {
    private data: any;
    private gridOptions: any;
    private columnDefs: any;

    private startDate: HTMLInputElement;
    private endDate: HTMLInputElement;

    private customerSelect: HTMLSelectElement;
    private salesSelect: HTMLSelectElement;

    private exportButton: HTMLButtonElement;
    private runReportButton: HTMLButtonElement;


    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        this.startDate = document.getElementById("startDate") as HTMLInputElement;
        this.endDate = document.getElementById("endDate") as HTMLInputElement;

        let sd = new Date();
        let ed = new Date();

        ed.setDate(sd.getDate() + 30);

        flatpickr(this.endDate, {
            defaultDate: ed.toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }),
            dateFormat: "m/d/Y",
            monthSelectorType: "static",
            allowInput: true
        });


        flatpickr(this.startDate, {
            defaultDate: sd.toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }),
            dateFormat: "m/d/Y",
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


        this.salesSelect = document.getElementById("salesRep") as HTMLSelectElement;
        this.salesSelect.setAttribute("value", "");
        this.salesSelect.setAttribute("data-old-value", "");

        let selectSalesRep = new SlimSelect({
            select: this.salesSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        this.exportButton = document.getElementById("export-button") as HTMLButtonElement;
        this.runReportButton = document.getElementById("run-report-button") as HTMLButtonElement;


        this.runReportButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.runReportButton.disabled = true;
            this.exportButton.disabled = true;

            this.getPriceChangeReport();
        });

        this.exportButton.addEventListener('click', (evt) => {
            document.body.style.cursor = "wait";

            this.exportButton.disabled = true;
            this.exportPriceChangeReport();
        });

        app.common.HideButton("goback");


        //setup results table
        this.columnDefs = [
            {
                headerName: "Customer Id",
                field: "customerId",
                suppressSizeToFit: true,
                width: 100,
            },
            {
                headerName: "Name",
                field: "customerName",
                suppressSizeToFit: true,
                width: 300,
            },
            {
                headerName: "Change Date",
                field: "dateChanged",
                suppressSizeToFit: true,
                width: 100,
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                }
            },
            {
                headerName: "SalesRep",
                field: "salesRep",
                suppressSizeToFit: true,
                width: 100,
            },
            {
                headerName: "Old Price",
                field: "oldPrice",
                suppressSizeToFit: true,
                width: 100,
            },
            {
                headerName: "New Price",
                field: "newPrice",
                suppressSizeToFit: true,
                width: 100,
            },
            {
                headerName: "Price Change",
                field: "priceChange",
                suppressSizeToFit: true,
                width: 100,
            },
        ];


        this.gridOptions = app.common.GetDefaultGridOptions();
        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

    }


    private async getPriceChangeReport() {
        (document.querySelector(".grid-placeholder") as HTMLElement).style.display = "flex";

        this.gridOptions.api.setRowData([]);
        this.gridOptions.api.showLoadingOverlay()

        this.gridOptions.api.setColumnDefs(this.columnDefs);

        let vals = this.getSelectedFilters();

        const report = await axios.post(app.data.config.apiUrl + 'sales/price-change-report', vals);

        this.gridOptions.api.setRowData(report.data);
        this.runReportButton.disabled = false;
        this.exportButton.disabled = false;
    }


    private async exportPriceChangeReport() {

        let vals = this.getSelectedFilters();

        const parseDMY = s => {
            let [m, d, y] = s.split(/\D/);
            return new Date(y, m - 1, d, 0, 0, 0);
        };
        
        let params = new URLSearchParams();
        if (vals.customerId) {
            params.append('customerId', vals.customerId);
        }
        if (vals.salesRep) {
            params.append('salesRep', vals.salesRep);
        }
        params.append('startDate', parseDMY(vals.startDate).toISOString());
        params.append('endDate', parseDMY(vals.endDate).toISOString());
        
        let url = app.data.config.apiUrl + 'exports/price-change-report?' + params.toString();
        Utilities.SaveDownload(url, "PriceChangeReport.csv");

        document.body.style.cursor = "default";

        this.runReportButton.disabled = false;
        this.exportButton.disabled = false;
    }


    private getSelectedFilters(): any {
        return {
            customerId: this.customerSelect.value === "" ? 0 : this.customerSelect.value,
            salesRep: this.salesSelect.value,
            startDate: this.startDate.value,
            endDate: this.endDate.value
        }
    }
}

class AutoItemsSpreadsheet {
    private data: any;
    private customerSelect: HTMLSelectElement;
    private fileInput: HTMLInputElement;
    private validateButton: HTMLButtonElement;

    constructor(data: any) {
        this.data = data;

        this.init();
    }

    private init() {
        this.customerSelect = document.getElementById("customerId") as HTMLSelectElement;

        this.validateButton = document.getElementById("validate-button") as HTMLButtonElement;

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

        this.fileInput.addEventListener('change', (evt) => {
            if (this.fileInput.value === "") {
                this.validateButton.disabled = true;
            }
            else {
                this.validateButton.disabled = false;
            }
        });

        this.validateButton.addEventListener('click', (evt) => {
            evt.preventDefault();

            this.validateFile();
        });
    }

    private async validateFile() {
        this.clearMessages();
        this.addMessage("Validating file... please wait.");

        const file = this.fileInput.files[0];

        let formData = new FormData();
        formData.append("file", file);
        formData.append("customerId", this.customerSelect.value);

        const upload = await axios
            .post(
                app.data.config.apiUrl + 'uploads/sales/auto-items-spreadsheet/validate',
                formData,
                {
                    headers: {
                        'Content-Type': 'multipart/form-data'
                    }
                })
            .then((response) => {
                if (response.status === 200) {
                    this.clearMessages();
                    this.addMessage("File is updated.")

                    this.downloadFile(file, response);                    
                } else if (response.status === 204) {
                    this.clearMessages();
                    this.addMessage("No updates are done, file is valid.")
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

    private downloadFile(file: File, response: any): void {
        const link = document.createElement("a");
        link.href = URL.createObjectURL(new Blob([response.data]));
        const fileNameParts = file.name.split(".");
        link.download = `${fileNameParts[0]}_Updated.${fileNameParts[1]}`;
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    }
}