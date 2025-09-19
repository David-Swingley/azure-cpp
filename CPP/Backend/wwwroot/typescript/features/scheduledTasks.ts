class ScheduledTaskSearch {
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
                width: 275
            },
            {
                headerName: "Description",
                field: "description",
                suppressSizeToFit: true,
                width: 400,
            },
            {
                headerName: "API Method",
                field: "apiMethod",
                width: 200
            },
            {
                headerName: "Interval",
                field: "interval",
                valueFormatter: (data) => {
                    return data.value < 60 ? data.value + 'm' : Math.round(data.value / 60) + 'h'
                },
                width: 100,
                cellStyle: { 'text-align': 'center' },
            },
            {
                headerName: "Active",
                field: "active",
                valueFormatter: (data) => {
                    return data.value ? 'Yes' : 'No';
                },
                width: 100,
                cellStyle: { 'text-align': 'center' },
            },
            {
                headerName: "Status",
                field: "status",
                valueFormatter: (data) => {
                    return data.value == 0 ? 'Idle' : data.value == 1 ? 'Running' : 'Error';
                },
                width: 100,
                cellStyle: { 'text-align': 'center' },
            },
            {
                headerName: "Last Execution Date",
                field: "lastExecutionTimestamp",
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit', hour: '2-digit', minute: '2-digit', second: '2-digit' }).replace(',', '') : '';
                },
                width: 175
            },
            {
                headerName: "Last Message",
                field: "lastErrorMessage",
                suppressSizeToFit: true,
                width: 125
            }
        ];

        let gridOptions = app.common.GetDefaultGridOptions();
        gridOptions.columnDefs = columnDefs;

        new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), gridOptions);

        if (app.data.routing.action === "index") {
            gridOptions.api.setRowData(this.data);
        }

        gridOptions.onRowClicked = (row) => {
            if (row.event.ctrlKey) {
                window.open("/scheduled-tasks/" + row.data.scheduledTaskId + "/edit", "_blank");
            }
        }

        gridOptions.onRowDoubleClicked = (row) => {
            window.location.href = "/scheduled-tasks/" + row.data.scheduledTaskId + "/edit";
        };
    }
}

class ScheduledTaskEdit {
    private data: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        app.common.editors.Enable();

        app.common.EnableGlobalHandling("ScheduledTask", "scheduledTaskId", "name", "scheduled-tasks");
        app.common.HandleDeletions();
        app.common.HandleAdditions();
        app.common.HandleEdits();
    }
}