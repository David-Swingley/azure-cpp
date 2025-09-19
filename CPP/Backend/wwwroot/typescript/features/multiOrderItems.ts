
class MultiOrderItemSearch {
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
                width: 300
            },
            {
                headerName: "Description",
                field: "description"
            }
        ];

        let gridOptions = app.common.GetDefaultGridOptions();
        gridOptions.columnDefs = columnDefs;

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), gridOptions);

        gridOptions.onRowDoubleClicked = (row) => {
            window.location.href = "/multi-order/items/" + row.data.itemId + "/edit";
        };

        gridOptions.onRowClicked = (row) => {
            if (row.event.ctrlKey) {
                window.open("/multi-order/items/" + row.data.itemId + "/edit", "_blank");
            }
        }

        if (app.data.routing.action === "index") {
            gridOptions.api.setRowData(this.data);
        }

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            width: 600,
            placeholder: "Find by Name or Description...",
            minInput: 2
        });

        this.searchInput.onReset((evt) => {
            gridOptions.api.setRowData(this.data);
        });

        this.searchInput.onSearchRequested(async event => {
            this.searchInput.Spin(true);

            const items = await axios.post(app.data.config.apiUrl + 'multi-order/items/search', {
                query: event.search
            });

            gridOptions.api.setRowData(items.data);

            this.searchInput.Spin(false);
        });
    }
}

class MultiOrderItemDetail {
    private data: any;

    private roleSelect: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
    }
}


class MultiOrderItemEdit {
    private data: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        app.common.editors.Enable();
        app.common.SaveEventCallback = () => this.save();

        app.common.EnableGlobalHandling("Item", "itemId", "name", "multi-order/items");
        app.common.HandleDeletions();
        app.common.HandleAdditions();
        app.common.HandleEdits();
    }

    private async save(): Promise<void> {
        const refreshCache = await axios.get(app.data.config.baseUrl + 'update-cache/multiOrderItems');
    }
}