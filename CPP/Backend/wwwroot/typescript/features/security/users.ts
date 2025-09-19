
class UserSearch {
    private searchInput: PixComponents.SearchInput;

    private data: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {

        let columnDefs = [
            {
                headerName: "Username",
                field: "userName"
            },
            {
                headerName: "First Name",
                field: "firstName"
            },
            {
                headerName: "Last Name",
                field: "lastName"
            },
            {
                headerName: "Email",
                field: "email"
            },
            {
                headerName: "Role",
                field: "role.name"
            },
            {
                headerName: "Active",
                field: "active",
                headerClass: 'center',
                cellStyle: { 'text-align': 'center' },
                cellRenderer: function (params) {
                    if (params.value === true) {
                        return '<svg class="table-icon green"><use xlink:href="/images/icons.svg#check"></use></svg>'
                    }
                    else {
                        return null;
                    }
                }
            }
        ];

        let gridOptions = app.common.GetDefaultGridOptions();
        gridOptions.columnDefs = columnDefs;

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), gridOptions);

        gridOptions.onRowDoubleClicked = (row) => {
            window.location.href = "/security/users/" + row.data.userId;
        };


        if (app.data.routing.action === "index") {
            gridOptions.api.setRowData(this.data);
        }

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            width: 600,
            placeholder: "Find by Name, UserName, or Email Address...",
            minInput: 2
        });

        this.searchInput.onReset((evt) => {
            gridOptions.api.setRowData(this.data);
        });

        this.searchInput.onSearchRequested(async event => {
            this.searchInput.Spin(true);

            const users = await axios.post(app.data.config.apiUrl + 'users/search', {
                query: event.search
            });

            gridOptions.api.setRowData(users.data);

            this.searchInput.Spin(false);
        });
    }
}

class UserDetail {
    private data: any;

    private roleSelect: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        //this.roleSelect = new SlimSelect({
        //    select: '#role-select',
        //    allowDeselect: false,
        //    showSearch: false,
        //    deselectLabel: '<span class="red">✖</span>',
        //    data: [
        //        { text: 'System Admin', value: 1 },
        //        { text: 'Sales', value: 2 }
        //    ]
        //})

        //this.roleSelect.set(1)
    }
}


class UserEdit {
    private data: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        app.common.editors.Enable();
        //app.common.SaveEventCallback = () => this.save();

        app.common.EnableGlobalHandling("User", "userId", "userName", "users");
        app.common.HandleDeletions();
        app.common.HandleAdditions();
        app.common.HandleEdits();
    }

    //private async save(): Promise<void> {

    //}
}