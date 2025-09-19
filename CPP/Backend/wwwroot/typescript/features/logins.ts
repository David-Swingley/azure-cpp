
class LoginSearch {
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
                headerName: "Email",
                field: "email"
            },
            {
                headerName: "Customer",
                field: "customerName"
            },
        ];

        let gridOptions = app.common.GetDefaultGridOptions();
        gridOptions.columnDefs = columnDefs;

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), gridOptions);

        gridOptions.onRowDoubleClicked = (row) => {
            window.location.href = "/logins/" + row.data.itemId;
        };

        gridOptions.onRowClicked = (row) => {
            if (row.event.ctrlKey) {
                window.open("/logins/" + row.data.itemId, "_blank");
            }
        }

        if (app.data.routing.action === "index") {
            gridOptions.api.setRowData(this.data);
        }

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            width: 600,
            placeholder: "Find by Email...",
            minInput: 2
        });

        this.searchInput.onReset((evt) => {
            gridOptions.api.setRowData(this.data);
        });

        this.searchInput.onSearchRequested(async event => {
            this.searchInput.Spin(true);

            const items = await axios.post(app.data.config.apiUrl + 'logins/search', {
                query: event.search
            });

            gridOptions.api.setRowData(items.data);

            this.searchInput.Spin(false);
        });
    }
}

class LoginDetail {
    private data: any;

    private roleSelect: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
    }
}


class LoginEdit {
    private data: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        let customerSelect = document.getElementById("customerId") as HTMLSelectElement;

        if (app.data.routing.action === "create") {
            if (this.data.customerId > 0) {
                customerSelect.disabled = true;
            }
            else {
                customerSelect.setAttribute("value", "");
                customerSelect.setAttribute("data-old-value", "");
            }
        }
        else if (app.data.routing.action === "edit") {
            customerSelect.disabled = true;
        }

        app.common.editors.Enable();

        app.common.EnableGlobalHandling("CustomerLogin", "loginId", "email", "logins");
        app.common.HandleDeletions();
        app.common.HandleAdditions();
        app.common.HandleEdits();
        app.common.IgnoreCreateRedirects = true;
        app.common.SaveSuccessEventCallback = () => this.saveSuccess();
    }

    private async saveSuccess(): Promise<void> {
        let message = "Login updated SUCCESSFULLY";
        app.notifications.Queue({ type: Notifications.Type.Success, text: message });

        window.location.href = "/customers/" + this.data.customerId;
    }

}