class AddressGroupDetail {
    private data: any;

    private roleSelect: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        app.common.editors.Enable();
    }
}

class AddressGroupEdit {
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

        app.common.EnableGlobalHandling("AddressGroup", "addressGroupId", "name", "address-groups");
        app.common.HideButton("delete");
        app.common.HandleAdditions();
        app.common.HandleEdits();
        app.common.IgnoreCreateRedirects = true;
        app.common.SaveSuccessEventCallback = () => this.saveSuccess();
    }

    private async saveSuccess(): Promise<void> {
        let message = "Address group updated SUCCESSFULLY";
        app.notifications.Queue({ type: Notifications.Type.Success, text: message });

        window.location.href = "/customers/" + this.data.customerId;
    }
}