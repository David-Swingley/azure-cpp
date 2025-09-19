class CATaxCalc {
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
                headerName: "Price 1",
                field: "price1"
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
                headerName: "Price 2",
                field: "price2"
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
                headerName: "Price 3",
                field: "price3"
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
                headerName: "Price 4",
                field: "price4"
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
                headerName: "Price 5",
                field: "price5"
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
                headerName: "Price 6",
                field: "price6"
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
                headerName: "Price 7",
                field: "price7"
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
                headerName: "Price 8",
                field: "price8"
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
                headerName: "Price 9",
                field: "price9"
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
            },
            {
                headerName: "Price 10",
                field: "price10"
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

        const upload = await axios.post(app.data.config.apiUrl + 'uploads/billing/validate', formData, {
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
        this.addMessage("Calculating tax... please wait.")
        this.gridOptions.columnApi.setColumnVisible('validationMessage', false);
        this.gridOptions.api.setRowData([]);

        let ids = document.getElementById("records") as HTMLInputElement;
        ids.value = JSON.stringify(this.records);

        let form = document.getElementsByName("exportform")[0] as HTMLFormElement;
        form.action = app.data.config.apiUrl + "exports/billing/ca-tax/";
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
