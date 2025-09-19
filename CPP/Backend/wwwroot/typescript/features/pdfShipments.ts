
class PDFShipmentsSearch {
    private searchInput: PixComponents.SearchInput;
    private data: any;
    private gridOptions: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        let columnDefs = [
            {
                headerName: "Name",
                field: "name",
                width: 300
            },
            {
                headerName: "State",
                field: "state",
                width: 100
            },
            {
                headerName: "Created",
                field: "createdDate",
                suppressMenu: true,
                valueFormatter: (data) => {
                    return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit', hour: '2-digit', minute: '2-digit', second: '2-digit' }).replace(',', '') : '';
                },
                suppressSizeToFit: true,
                width: 160
            },
            {
                headerName: "Email Sent",
                field: "emailSent",
                suppressSizeToFit: true,
                suppressMenu: true,
                width: 100,
                cellStyle: { 'text-align': 'center' },
                cellRenderer: function (params) {
                    if (params.value === true) {
                        return '<svg class="table-icon orange"><use xlink:href="/images/icons.svg#envelope"></use></svg>'
                    }
                    else {
                        return null;
                    }
                }
            },
            {
                headerName: "Email Template",
                field: "emailTemplate",
                suppressSizeToFit: true,
                suppressMenu: true,
                width: 120,
                cellStyle: { 'text-align': 'center' },
                cellRenderer: (params) => {
                    var btn = document.createElement('button');
                    btn.dataset.id = params.data.pdfShipmentId;
                    btn.classList.add("icon-button");
                    btn.innerHTML = '<div><span><svg class="table-icon grey"><use xlink:href="/images/icons.svg#envelope"></use></svg></span><span class="text">Manage</span></div>';
                    btn.addEventListener('click', (evt) => {
                        let button = evt.currentTarget as HTMLButtonElement;

                        let id = button.dataset.id;

                        this.manageEmail(id);
                    });

                    return btn;
                }
            }
        ];

        this.gridOptions = app.common.GetDefaultGridOptions();
        this.gridOptions.columnDefs = columnDefs;

        new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.onRowDoubleClicked = (row) => {
            window.location.href = "/pdf-shipments/" + row.data.pdfShipmentId + "/edit";
        };

        this.gridOptions.onRowClicked = (row) => {
            if (row.event.ctrlKey) {
                window.open("/pdf-shipments/" + row.data.pdfShipmentId + "/edit", "_blank");
            }
        }


        if (app.data.routing.action === "index") {
            this.gridOptions.api.setRowData(this.data);
        }

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            width: 600,
            placeholder: "Find by Name...",
            minInput: 2
        });

        this.searchInput.onReset((evt) => {
            this.gridOptions.api.setRowData(this.data);
        });

        this.searchInput.onSearchRequested(async event => {
            this.searchInput.Spin(true);

            const shipments = await axios.post(app.data.config.apiUrl + 'pdf-shipments/search', {
                query: event.search
            });

            this.gridOptions.api.setRowData(shipments.data);

            this.searchInput.Spin(false);
        });
    }


    private manageEmail(pdfShipmentId: string) {
        window.location.href = "/pdf-shipments/" + pdfShipmentId + "/email";
    }
}


class PDFShipmentDetail {
    private data: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        //this.common.raiseDirtyEvent();
    }
}


class PDFShipmentEdit {
    private data: any;

    private select: HTMLSelectElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        app.common.editors.Enable();

        app.common.EnableGlobalHandling("PDFShipment", "pdfShipmentId", "name", "pdf-shipments");
        app.common.HandleDeletions();
        app.common.HandleAdditions();
        app.common.HandleEdits();

    }
}


class PDFShipmentEmail {
    private data: any;
    private quill: any;
    private Delta: any;

    private previewButton: HTMLButtonElement;
    private sendButton: HTMLButtonElement;

    private change: any;
    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        app.common.SaveEventCallback = () => this.save();

        this.previewButton = document.getElementById("preview-button") as HTMLButtonElement;
        this.sendButton = document.getElementById("send-button") as HTMLButtonElement;

        this.buildControls();

        this.Delta = Quill.import('delta');
        let SizeStyle = Quill.import('attributors/style/size');
        let ColorClass = Quill.import('attributors/class/color');

        Quill.register("modules/htmlEditButton", htmlEditButton);
        Quill.register(SizeStyle, true);
        Quill.register(ColorClass, true);

        this.quill = new Quill('#editor', {
            modules: {
                toolbar: '#toolbar-container',
                htmlEditButton: {}
            },
            placeholder: 'Compose your email here...',
            theme: 'snow'  // or 'bubble'
        });

        this.change = new this.Delta();
        this.quill.on('text-change', (delta) => {

            app.common.HideButton("goback");
            app.common.ShowButton("cancel");

            app.common.RaiseDirtyEvent();
            this.change = this.change.compose(delta);
        });

        this.previewButton.addEventListener("click", (evt) => {
            let form = document.getElementsByName("previewForm")[0] as HTMLFormElement;
            let data = document.getElementById("previewHTML") as HTMLInputElement;
            data.value = this.quill.root.innerHTML;
            form.submit();
        });


        this.sendButton.addEventListener("click", (evt) => {
            if (this.change.length() > 0) {
                alert("You have unsaved changes.  Please save your template or cancel the changes before sending the email.")
            }
            else {
                this.promptUser(this.data.pdfShipmentId, this.data.name);
            }
        });
    }

    private async save(): Promise<void> {
        app.common.messages.Hide("errors");

        let patch = [];
        let op = {} as any;
        op.op = "replace";
        op.path = "/emailTemplate";
        op.value = this.quill.root.innerHTML;

        patch.push(op);


        const result =
            await axios.patch(app.data.config.apiUrl + "pdf-shipments/" + this.data.pdfShipmentId, patch)
                .then((response) => {
                    if (response.status === 204) {
                        let message = "PDF Update Email Template successfully UPDATED";
                        app.notifications.Show({ type: Notifications.Type.Success, text: message });

                        this.saveSuccess();
                        this.change = new this.Delta();
                    }
                    else {
                        app.notifications.Show({ type: Notifications.Type.Error, text: "Error saving email template" });
                    }
                })
                .catch((error) => {
                    console.log("error");
                });
    }


    private async saveSuccess(): Promise<void> {
        this.buildControls();
    }

    private buildControls() {
        app.common.ResetDirtyState();
        app.common.OverrideButton("edit");
        app.common.OverrideButton("save");
        app.common.OverrideButton("cancel");
        app.common.HideButton("cancel");
    }



    private promptUser(pdfShipmentId: string, shipmentName: string): void {

        let confirm = new Modals.ConfirmModal({
            heading: "Are you sure?",
            message: "This will send an email to all customers for this pdf.",
            okButtonMessage: "Yes, send email",
            showClose: false
        });

        confirm.onActionFired(async action => {
            if (action.confirm) {

                let item = {
                    id: pdfShipmentId
                };

                const result = await axios.post(app.data.config.apiUrl + "pdf-shipments/send-email/", item)
                    .then((response) => {
                        if (response.status == 200) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "PDF update email sent" });
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error");
                    });

                confirm.destroy();
            }
        });

        confirm.ShowConfirm("PDF Update Email", shipmentName, "Sending emails...");
    }
}
