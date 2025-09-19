
class Common {

    private cancelButton: HTMLButtonElement;
    private goBackButton: HTMLButtonElement;
    private createButton: HTMLButtonElement;
    private saveButton: HTMLButtonElement;
    private deleteButton: HTMLButtonElement;
    private editButton: HTMLButtonElement;

    private deleteConfirmYes: HTMLButtonElement;
    private deleteConfirmNo: HTMLButtonElement;

    private buttonBarSecondary: HTMLDivElement;

    private saveOnIndex: boolean;

    public SaveEventCallback: () => void;
    public DeleteEventCallback: () => void;
    public SaveSuccessEventCallback: () => void;
    public CustomValidationCallback: () => boolean;
    public AppendDataToSubmitCallback: (entity: any) => any;
    public OtherEditorsChangingState: boolean = false;

    public messages: Messages;
    public editors: Editors;

    private isDirty: boolean = false;

    private deletionsEnabled = false;
    private deletionRoute: string;
    private additionsEnabled = false;
    private additionRoute: string;
    private editsEnabled = false;
    private editRoute: string;
    private gloableHandlingEnabled = false;
    private entityId: number;
    private entityType: string;
    private entityIdIdentifier: string;
    private entityNameIdentifier: string;

    public IgnoreCreateRedirects: boolean = false;


    constructor(saveOnIndex: boolean = false) {
        this.saveOnIndex = saveOnIndex;
        this.init();
    }

    private init(): void {
        this.cancelButton = document.getElementById("cancel-button") as HTMLButtonElement;
        this.goBackButton = document.getElementById("go-back-button") as HTMLButtonElement;
        this.createButton = document.getElementById("create-button") as HTMLButtonElement;
        this.saveButton = document.getElementById("save-button") as HTMLButtonElement;
        this.deleteButton = document.getElementById("delete-button") as HTMLButtonElement;
        this.editButton = document.getElementById("edit-button") as HTMLButtonElement;

        this.buttonBarSecondary = document.querySelector(".button-bar-secondary") as HTMLDivElement;
        this.deleteConfirmYes = document.getElementById("delete-confirm-button-yes") as HTMLButtonElement;
        this.deleteConfirmNo = document.getElementById("delete-confirm-button-no") as HTMLButtonElement;

        this.setupDefaultActionButtons();

        this.messages = new Messages();
        this.editors = new Editors(this);
    }

    get AreEditorsDirty(): boolean {
        return this.isDirty;
    }

    public HidePageHeaderBar(): void{
        let header = document.querySelector(".page-header-bar") as HTMLDivElement;
        let bar = document.querySelector(".page-header-bar > .button-bar") as HTMLDivElement;
        let bar2 = document.querySelector(".page-header-bar > .button-bar-secondary") as HTMLDivElement;

        header.style.visibility = "hidden";
        bar.style.display = "none";
        bar2.style.display = "none";
    }

    public GetDefaultGridOptions(): any {
        let gridOptions = {
            defaultColDef: {
                sortable: true,
                resizable: true,
                filter: true
            },
            columnDefs: [],
            rowData: [],
            multiSortKey: 'ctrl',
            suppressCellSelection: true,
            animateRows: true,
            rowHeight: 30,
            suppressContextMenu: true,
            enableCellTextSelection: true,
            sideBar: {
                toolPanels: [
                    {
                        id: 'columns',
                        labelDefault: 'Columns',
                        labelKey: 'columns',
                        iconKey: 'columns',
                        toolPanel: 'agColumnsToolPanel',
                        toolPanelParams: {
                            suppressRowGroups: true,
                            suppressValues: true,
                            suppressPivots: true,
                            suppressPivotMode: true,
                            suppressSideButtons: true,
                            suppressColumnFilter: true,
                            suppressColumnSelectAll: true,
                            suppressColumnExpandAll: true
                        }
                    },
                    {
                        id: 'filters',
                        labelDefault: 'Filters',
                        labelKey: 'filters',
                        iconKey: 'filter',
                        toolPanel: 'agFiltersToolPanel',
                    }]
            },
            statusBar: {
                statusPanels: [
                    { statusPanel: 'agTotalAndFilteredRowCountComponent' }
                ]
            },
            rowSelection: 'single',
            onGridReady: () => {
                gridOptions.api.sizeColumnsToFit();
            },
            onFirstDataRendered: (params) => {
                params.api.sizeColumnsToFit();
            },
        } as any;

        return gridOptions;
    }

    public HideButton(name: string) {
        if (name === "goback") {
            this.modifyButtonState(this.goBackButton, false, false);
        }
        else if (name === "create") {
            this.modifyButtonState(this.createButton, false, false);
        }
        else if (name === "cancel") {
            this.modifyButtonState(this.cancelButton, false, false);
        }
        else if (name === "delete") {
            this.modifyButtonState(this.deleteButton, false, false);
        }
    }


    public ShowButton(name: string) {
        if (name === "cancel") {
            this.modifyButtonState(this.cancelButton, true, true);
        }
    }

    public DisableButton(name: string) {
        if (name === "save") {
            this.modifyButtonState(this.saveButton, true, false);
        }
        else if (name === "cancel") {
            this.modifyButtonState(this.cancelButton, true, false);
        }
    }

    public EnableButton(name: string) {
        if (name === "save") {
            this.modifyButtonState(this.saveButton, true, true);
        }
        else if (name === "cancel") {
            this.modifyButtonState(this.cancelButton, true, true);
        }
    }

    public OverrideButton(name: string) {
        if (name === "edit") {
            this.modifyButtonState(this.editButton, true, false);
            this.setEditButtonText(true);
        }
        else if (name === "cancel") {
            this.modifyButtonState(this.cancelButton, true, false);
        }
        else if (name === "save") {
            this.modifyButtonState(this.saveButton, true, false);
        }
    }

    private modifyButtonState(el: HTMLButtonElement, visible:boolean, enabled:boolean) {
        if (el !== null) {
            if (visible) {
                el.style.display = "inline-block";
            }
            else {
                el.style.display = "none";
            }

            el.disabled = !enabled;
        }
    };

    private setupDefaultActionButtons(): void {

        if (app.data.routing === undefined)
            return;

        switch (app.data.routing.action) {
            case "index":
                if (this.saveOnIndex) {
                    this.modifyButtonState(this.cancelButton, true, false);
                    this.modifyButtonState(this.saveButton, true, false);
                }
                else {
                    this.modifyButtonState(this.cancelButton, false, true);
                    this.modifyButtonState(this.saveButton, false, true);
                }
                this.modifyButtonState(this.goBackButton, false, true);
                this.modifyButtonState(this.createButton, true, true);
                this.modifyButtonState(this.deleteButton, false, false);
                this.modifyButtonState(this.editButton, false, false);
                break;

            case "create":
                this.modifyButtonState(this.cancelButton, true, true);
                this.modifyButtonState(this.goBackButton, false, false);
                this.modifyButtonState(this.saveButton, true, false);
                this.modifyButtonState(this.createButton, false, false);
                this.modifyButtonState(this.deleteButton, false, false);
                this.modifyButtonState(this.editButton, true, false);
                this.setEditButtonText(true);
                this.setGoBackButtonText(false);
                break;

            case "detail":
                this.modifyButtonState(this.cancelButton, false, false);
                this.modifyButtonState(this.goBackButton, true, true);
                this.modifyButtonState(this.saveButton, false, false);
                this.modifyButtonState(this.createButton, false, false);
                this.modifyButtonState(this.deleteButton, false, false);
                this.modifyButtonState(this.editButton, true, true);
                this.setEditButtonText(false);
                this.setGoBackButtonText(false);
                break;

            case "edit":
                this.modifyButtonState(this.cancelButton, false, false);
                this.modifyButtonState(this.goBackButton, true, true);
                this.modifyButtonState(this.saveButton, true, false);
                this.modifyButtonState(this.createButton, false, false);
                this.modifyButtonState(this.deleteButton, true, true);
                this.modifyButtonState(this.editButton, true, false);
                this.setEditButtonText(true);
                this.setGoBackButtonText(true);
                break;

            default:
                this.modifyButtonState(this.cancelButton, false, false);
                this.modifyButtonState(this.goBackButton, true, true);
                this.modifyButtonState(this.saveButton, false, false);
                this.modifyButtonState(this.createButton, false, false);
                this.modifyButtonState(this.deleteButton, false, false);
                this.modifyButtonState(this.editButton, false, false);
                this.setGoBackButtonText(false);
                break;
        }

        if (this.cancelButton !== null) {
            this.cancelButton.addEventListener("click", () => {
                if (app.data.routing.action == "create" /*|| app.data.routing.action == "edit"*/) {  // just go back, since we are cancelling a creation
                    if (document.referrer.indexOf("login?") > -1) { // user came from login screen redirect
                        window.location.href = "/";
                    }
                    else {
                        history.go(-1);
                    }
                }
                else {
                    window.location.reload();
                }
            });
        }

        if (this.goBackButton !== null) {
            this.goBackButton.addEventListener("click", () => {
                if (document.referrer.endsWith("/create")) {
                    history.go(-2);
                }
                else {
                    if (document.referrer.indexOf("login?") > -1){ // user came from login screen redirect
                        window.location.href = "/";
                    }
                    else {
                        history.go(-1);
                    }
                }
            });
        }

        if (this.createButton !== null) {
            this.createButton.addEventListener("click", () => {
                var url = this.createButton.getAttribute("data-url");
                window.location.href = url;
            });
        }

        if (this.editButton !== null) {
            this.editButton.addEventListener("click", () => {
                var url = this.editButton.getAttribute("data-url");
                window.location.href = url;
            });
        }

        if (this.deleteButton !== null) {
            this.deleteButton.addEventListener("click", () => this.deleteButtonClicked());
        }

        if (this.deleteConfirmYes !== null) {
            this.deleteConfirmYes.addEventListener("click", () => this.deleteConfirmYesClicked());
        }

        if (this.deleteConfirmNo !== null) {
            this.deleteConfirmNo.addEventListener("click", () => this.deleteConfirmNoClicked());
        }

        if (this.saveButton !== null) {
            this.saveButton.addEventListener("click", () => this.saveButtonClicked());
        }
    };

    private setEditButtonText(isEditing: boolean = false): void {
        if (isEditing) {
            this.editButton.innerHTML = "Edit: ON";
        }
        else {
            this.editButton.innerHTML = "Edit";
        }
    }

    private setGoBackButtonText(isEditing: boolean = false): void {
        if (isEditing) {
            this.goBackButton.innerHTML = "Exit Edit";
        }
        else {
            this.goBackButton.innerHTML = "Go Back";
        }
    }

    public RaiseDirtyEvent(): void {
        this.modifyButtonState(this.cancelButton, true, true);
        this.modifyButtonState(this.goBackButton, false, false);
        this.modifyButtonState(this.saveButton, true, true);
        this.isDirty = true;
    };

    public ResetDirtyState(): void {
        this.modifyButtonState(this.saveButton, true, false);
        this.modifyButtonState(this.cancelButton, false, false);
        this.modifyButtonState(this.goBackButton, true, true);
        this.isDirty = false;
    }

    public EnableGlobalHandling(type: string, idIdentifier: string, nameIdentifier: string, apiRoute: string, ) {
        this.entityType = type;
        this.entityIdIdentifier = idIdentifier;
        this.entityNameIdentifier = nameIdentifier;

        this.additionRoute = apiRoute;
        this.deletionRoute = apiRoute;
        this.editRoute = apiRoute;

        this.gloableHandlingEnabled = true;
    }

    public HandleDeletions(route: string = null) {
        if (route != null)
            this.deletionRoute = route;

        this.deletionsEnabled = true;
    }

    public HandleAdditions(route: string = null) {
        if (route != null)
            this.additionRoute = route;

        this.additionsEnabled = true;
    }

    public HandleEdits(route: string = null) {
        if (route != null)
            this.editRoute = route;

        this.editsEnabled = true;
    }

    public GetTrackingStatusStyles(status: string = null) {
        switch (status) {
            case "Shipment created":
            case "In transit":
                return { color: "#9c00ff" };
            case "Delivered":
                return { color: "green" };
            case "Lost/Damaged/Other":
                return { color: "#da8b99" };
            case "Expired":
                return { color: "grey" };
            case "Reshipment created":
                return { color: "#008da6" };
            case "Returned":
                return { color: "#9b0000" };
            default:
                return null;
        }
    }

    public FormatDate(date: string = null) {
        return date ? (new Date(date)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
    }

    private async saveButtonClicked(): Promise<void> {

        if (this.gloableHandlingEnabled && this.HandleAdditions && app.data.routing.action == "create") {

            let areEditorsValid = this.editors.IsValid();
            let areCustomEditorsValid = true;

            if (this.CustomValidationCallback != null) {
                areCustomEditorsValid = this.CustomValidationCallback();
            }


            if (areEditorsValid && areCustomEditorsValid) {
                this.messages.Hide("errors");
                let entity = this.editors.MapEditorsToJObject();


                if (this.AppendDataToSubmitCallback != null) {
                    entity = this.AppendDataToSubmitCallback(entity);
                }


                const result =
                    await axios.post(app.data.config.apiUrl + this.additionRoute, entity)
                        .then((response) => {
                            if (response.status == 201) {
                                let newId = response.data[this.entityIdIdentifier];

                                let message = "New item successfully CREATED";

                                if (this.entityNameIdentifier != null) {
                                    let nameField = document.querySelector(".content .pix-input[name='" + this.entityNameIdentifier + "']") as HTMLInputElement;
                                    if (nameField != null) {
                                        let name = nameField.value;
                                        if (name != "") {
                                            message = this.entityType + " '" + name + "' successfully CREATED";
                                        }
                                    }
                                }

                                app.notifications.Queue({ type: Notifications.Type.Success, text: message });

                                if (this.IgnoreCreateRedirects) {
                                    if (this.SaveSuccessEventCallback != null) {
                                        this.SaveSuccessEventCallback();
                                    }
                                }
                                else {
                                    var currentUrl = document.location.href.slice(0, -7);  //remove /create
                                    window.location.href = currentUrl + "/" + newId + "/edit";
                                }

                            }
                            else {
                                console.log("bad request");
                            }
                        })
                        .catch((error) => {
                            console.log("error");
                        });

            }
            else {
                this.messages.Show("errors");
            }
        }
        else if (this.gloableHandlingEnabled && this.HandleEdits && app.data.routing.action == "edit") {
            let areEditorsValid = this.editors.IsValid();
            let areCustomEditorsValid = true;

            if (this.CustomValidationCallback != null) {
                areCustomEditorsValid = this.CustomValidationCallback();
            }

            if (areEditorsValid && areCustomEditorsValid) {
                this.messages.Hide("errors");

                if (this.entityIdIdentifier != null) {
                    let idField = document.querySelector(".content .pix-id.master[name='" + this.entityIdIdentifier + "']") as HTMLInputElement;
                    if (idField != null) {
                        this.entityId = parseInt(idField.value);
                    }
                }

                let entity = this.editors.MapEditorsToPatch();

                if (this.AppendDataToSubmitCallback != null) {
                    entity = this.AppendDataToSubmitCallback(entity);
                }

                if (entity.length > 0) {
                    const result =
                        await axios.patch(app.data.config.apiUrl + this.editRoute + "/" + this.entityId, entity)
                            .then((response) => {
                                if (response.status === 204) {
                                    let message = "Item successfully UPDATED";

                                    if (this.entityNameIdentifier != null) {
                                        let nameField = document.querySelector(".content .pix-input[name='" + this.entityNameIdentifier + "']") as HTMLInputElement;
                                        if (nameField != null) {
                                            let name = nameField.value;
                                            if (name != "") {
                                                message = this.entityType + " '" + name + "' successfully UPDATED";
                                            }

                                            let pageHeaderName = document.querySelector(".page-header > h3 > .entity-id") as HTMLSpanElement;
                                            if (pageHeaderName !== null) {
                                                pageHeaderName.textContent = name;
                                            }
                                        }
                                    }

                                    app.notifications.Show({ type: Notifications.Type.Success, text: message });

                                    this.editors.SetCurrentAsNew();

                                    if (this.SaveSuccessEventCallback != null) {
                                        this.SaveSuccessEventCallback();
                                    }


                                    //this.editors();
                                }
                                else {
                                    console.log("bad request");
                                }
                            })
                            .catch((error) => {
                                if (error.response.status === 412) {
                                    app.common.messages.Add("errors", "Ecompliance Location", "Another location is already set as the default eCompliance location for this customer");
                                    app.common.messages.Show("errors");
                                }
                                else {
                                    console.log(error);
                                }
                            });
                }
            }
            else {
                this.messages.Show("errors");
            }
        }

        if (this.SaveEventCallback != null) {
            this.SaveEventCallback();
        }
    }

    private deleteButtonClicked(): void {
        if (this.deleteButton.classList.contains("pressed")) {  //hide menu
            this.deleteButton.classList.remove("pressed");
            this.buttonBarSecondary.classList.remove("show");
        }
        else {  //show menu
            this.deleteButton.classList.add("pressed");
            this.buttonBarSecondary.classList.add("show");
        } 
    }

    private async deleteConfirmYesClicked(): Promise<void> {
        this.modifyButtonState(this.saveButton, true, false);
        if (this.isDirty) {
            this.modifyButtonState(this.cancelButton, true, false);
        }
        else {
            this.modifyButtonState(this.goBackButton, true, false);
        }

        if (this.gloableHandlingEnabled && this.deletionsEnabled) {

            if (this.entityIdIdentifier != null) {
                let idField = document.querySelector(".content .pix-id.master[name='" + this.entityIdIdentifier + "']") as HTMLInputElement;
                if (idField != null) {
                    this.entityId = parseInt(idField.value);
                }
            }

            const d =
                await axios.delete(app.data.config.apiUrl + this.deletionRoute + "/" + this.entityId)
                    .then((response) => {
                        if (response.status === 204) {
                            //redirect back
                            let message = "Item successfully DELETED";

                            if (this.entityNameIdentifier != null) {
                                let nameField = document.querySelector(".content .pix-input[name='" + this.entityNameIdentifier + "']") as HTMLInputElement;
                                if (nameField != null) {
                                    let name = nameField.getAttribute("data-old-value");
                                    if (name != "") {
                                        message = this.entityType + " '" + name + "' successfully DELETED";
                                    }
                                }
                            }

                            app.notifications.Queue({ type: Notifications.Type.Success, text: message });

                            var currentUrl = document.location.href.slice(0, -5);  //remove /edit

                            if (document.referrer.endsWith("/create") || document.referrer === currentUrl) {
                                history.go(-2);
                            }
                            else {
                                history.go(-1);
                            }

                            if (this.DeleteEventCallback != null) {
                                this.DeleteEventCallback();
                            }
                        }
                        else {
                            console.log("bad request");
                        }
                    })
                    .catch((error) => {
                        console.log("error in delete");
                    });
        }
        else {
            if (this.DeleteEventCallback != null) {
                this.DeleteEventCallback();
            }
        }
    }


    private deleteConfirmNoClicked(): void {
        if (this.deleteButton.classList.contains("pressed")) {  //hide menu
            this.deleteButton.classList.remove("pressed");
            this.buttonBarSecondary.classList.remove("show");
        }
    }
}
