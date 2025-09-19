class ExportFiles {
    private data: any;
    private gridOptions: any;

    private createButton: HTMLButtonElement;

    constructor(data: any) {
        this.data = data;

        this.init();
    }

    private init(): void {


        this.createButton = document.getElementById("create-files-button") as HTMLButtonElement;

        const padL = (nr, len = 2, chr = `0`) => `${nr}`.padStart(2, chr);

        let columnDefs = [
            {
                headerName: "File Name",
                field: "fileName",
                cellRenderer: function (params) {
                    return `<a href="${location.origin}/downloads/${params.value}" target="_blank" rel="noopener">${params.value}</a>`
                }
            },
            {
                headerName: "Number of Locations",
                field: "locationsCount",
                width: 200,
                suppressSizeToFit: true,
                valueFormatter: (data) => {
                    return data.value === 0 ? "0 / unknown" : data.value;
                }
            },
            {
                headerName: "Created On",
                field: "created",
                suppressSizeToFit: true,
                width: 200,
                valueFormatter: (data) => {
                    let dt = new Date(data.value);
                    return `${padL(dt.getMonth() + 1)}/${padL(dt.getDate())}/${dt.getFullYear()} ${padL(dt.getHours())}:${padL(dt.getMinutes())}:${padL(dt.getSeconds())}`;
                }
            }
        ];
        this.gridOptions = app.common.GetDefaultGridOptions();
        this.gridOptions.columnDefs = columnDefs;
        this.gridOptions.suppressRowClickSelection = true;
        this.gridOptions.rowDeselection = true;


        new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);


        app.common.HideButton("goback");


        this.createButton.addEventListener('click', (evt) => {
            this.onCreateClicked();
        });

        let quickFilter = document.getElementById("quick-filter-input") as HTMLInputElement;
        quickFilter.addEventListener("input", (evt) => {
            let tb = evt.target as HTMLInputElement;

            this.gridOptions.api.setQuickFilter(tb.value);
        });


        this.loadData();
    }

    private async loadData() {
        this.gridOptions.api.showLoadingOverlay();
        const items = await axios.post(app.data.config.apiUrl + `netsuite/files`, this.data);
        this.gridOptions.api.setRowData(items.data);
    }


    private onCreateClicked() {
        let confirm = new Modals.ConfirmModal({
            heading: "Are you sure?",
            message: "This will create exports for orders or revisions",
            okButtonMessage: "Yes, create exports",
            showClose: false
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {
                this.createButton.disabled = true;

                const result = await axios.post(app.data.config.apiUrl + `netsuite/files/create`, this.data)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Exports created" });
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
                this.createButton.disabled = false;

                await this.loadData();
            }
        });

        confirm.ShowConfirm("", "", "Creating files, please wait...");
    }

}
