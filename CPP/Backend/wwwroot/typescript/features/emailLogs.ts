class EmailLogSearch {
    private data: any;

    private searchInput: PixComponents.SearchInput;
    private emailTypeSelect: HTMLSelectElement;
    private recipient: HTMLInputElement;
    private gridOptions: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        app.common.HideButton("create");

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            width: 600,
            placeholder: "Find by Subject, Body...",
            minInput: 0
        });
        this.searchInput.onSearchRequested(async event => {
            this.executeSearch(
                event.search,
                this.emailTypeSelect.selectedOptions[0].value,
                this.recipient.value
            );
        });

        this.emailTypeSelect = document.getElementById("emailType") as HTMLSelectElement;
        this.emailTypeSelect.setAttribute("value", "");
        this.emailTypeSelect.setAttribute("data-old-value", "");
        new SlimSelect({
            select: this.emailTypeSelect,
            deselectLabel: '<span class="red">✖</span>',
            showSearch: true,
            closeOnSelect: true,
            allowDeselect: true
        });

        this.recipient = document.getElementById("recipient") as HTMLInputElement;

        let columnDefs = [
            {
                headerName: "Subject",
                field: "subject",
                width: 175
            },
            {
                headerName: "Body",
                field: "body",
                suppressSizeToFit: true,
                width: 200
            },
            {
                headerName: "Type",
                field: "typeString",
                width: 175,
                cellStyle: { 'text-align': 'center' },
            },
            {
                headerName: "Status",
                field: "statusString",
                width: 100,
                cellStyle: { 'text-align': 'center' },
            },
            {
                headerName: "Sender",
                field: "sender",
                width: 200
            },
            {
                headerName: "Recipients",
                field: "recipients",
                width: 200
            },
            {
                headerName: "Created",
                field: "created",
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit', hour: '2-digit', minute: '2-digit', second: '2-digit' }).replace(',', '') : '';
                },
                width: 150
            }
        ];
        this.gridOptions = app.common.GetDefaultGridOptions();
        this.gridOptions.columnDefs = columnDefs;

        new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.executeSearch(
            this.searchInput.value,
            this.emailTypeSelect.selectedOptions[0].value,
            this.recipient.value
        );
    }

    private async executeSearch(query: string, emailType: string, recipient: string) {
        this.searchInput.Spin(true);

        this.gridOptions.api.setRowData([]);

        const orders = await axios.post(app.data.config.apiUrl + 'email-logs/search', {
            query: query,
            emailType: emailType,
            recipient: recipient
        });

        this.gridOptions.api.setRowData(orders.data);

        this.searchInput.Spin(false);
    }
}
