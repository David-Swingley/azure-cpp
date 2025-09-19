
class RoleSearch {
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
                field: "name"
            },
            {
                headerName: "Description",
                field: "description"
            },
            {
                headerName: "Dashboard",
                field: "dashboard.name"
            },
            {
                headerName: "Menu",
                field: "menu.name"
            },
            {
                headerName: "User Count",
                field: "userCount",
                headerClass: 'center',
                cellStyle: { 'text-align': 'center' }
            }
        ];

        let gridOptions = app.common.GetDefaultGridOptions();
        gridOptions.columnDefs = columnDefs;

        new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), gridOptions);

        gridOptions.onRowDoubleClicked = (row) => {
            window.location.href = "/security/roles/" + row.data.roleId;
        };

        if (app.data.routing.action === "index") {
            gridOptions.api.setRowData(this.data);
        }

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            width: 600,
            placeholder: "Find by Role Name...",
            minInput: 2
        });


        this.searchInput.onReset((evt) => {
            gridOptions.api.setRowData(this.data);
        });


        this.searchInput.onSearchRequested(async event => {
            this.searchInput.Spin(true);

            const roles = await axios.post(app.data.config.apiUrl + 'roles/search', {
                query: event.search
            });

            gridOptions.api.setRowData(roles.data);

            this.searchInput.Spin(false);
        });
    }
}

class RoleDetail {
    private data: any;

    private dashboardSelect: any;
    private menuSelect: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        //this.common.raiseDirtyEvent();
    }
}


class RoleEdit {
    private data: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        app.common.editors.Enable();
        app.common.SaveEventCallback = () => this.save();

        app.common.EnableGlobalHandling("Role", "roleId", "name", "roles");
        app.common.HandleDeletions();
        app.common.HandleAdditions();
        app.common.HandleEdits();
    }

    private async save(): Promise<void> {
        const refreshCache = await axios.get(app.data.config.baseUrl + 'update-cache/roles');
    }
}