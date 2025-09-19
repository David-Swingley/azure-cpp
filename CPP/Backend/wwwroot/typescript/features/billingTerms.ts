
class BillingTermsSearch {
    private searchInput: PixComponents.SearchInput;

    private data: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {

        let columnDefs = [
            {
                headerName: "Name",
                field: "name",
                suppressSizeToFit: true,
                width: 300,
            },
            {
                headerName: "Key",
                field: "key",
                suppressSizeToFit: true,
                width: 300,
            },
            {
                headerName: "Order",
                field: "order",
                suppressSizeToFit: true,
                width: 100,
            },
        ];

        let gridOptions = app.common.GetDefaultGridOptions();
        gridOptions.columnDefs = columnDefs;

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), gridOptions);

        gridOptions.onRowDoubleClicked = (row) => {
            window.location.href = "/billing-terms/" + row.data.billingTermId + "/edit";
        };

        gridOptions.onRowClicked = (row) => {
            if (row.event.ctrlKey) {
                window.open("/billing-terms/" + row.data.billingTermId + "/edit", "_blank");
            }
        }

        if (app.data.routing.action === "index") {
            gridOptions.api.setRowData(this.data);
        }

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            width: 600,
            placeholder: "Find by Name",
            minInput: 2
        });

        this.searchInput.onReset((evt) => {
            gridOptions.api.setRowData(this.data);
        });

        this.searchInput.onSearchRequested(async event => {
            this.searchInput.Spin(true);

            const items = await axios.post(app.data.config.apiUrl + 'billing-terms/search', {
                query: event.search
            });

            gridOptions.api.setRowData(items.data);

            this.searchInput.Spin(false);
        });
    }
}

class BillingTermsDetail {
    private data: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
    }
}

class BillingTermEdit {
    private data: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        app.common.editors.Enable();
        app.common.SaveEventCallback = () => this.save();

        app.common.EnableGlobalHandling("BillingTerm", "billingTermId", "name", "billing-terms");
        app.common.HideButton("delete");
        app.common.HandleAdditions();
        app.common.HandleEdits();
    }

    private async save(): Promise<void> {
        const refreshCache = await axios.get(app.data.config.baseUrl + 'update-cache/billingTerms');
    }
}