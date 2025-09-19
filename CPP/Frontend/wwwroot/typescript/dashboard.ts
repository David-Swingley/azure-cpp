class Dashboard {

    private data: any;
    private gridOptions: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init() {
        let heading = document.querySelector(".banner > .banner-text-large") as HTMLDivElement;
        heading.innerHTML = app.data.user.customerName;

        if (app.data.user.intranetKey) {
            let link = document.querySelector(".js-posters") as HTMLAnchorElement;
            link.href = link.href + "?key=" + app.data.user.intranetKey;
        }

        app.blockPageReady = true;
        this.getDashboard();
    }


    private async getDashboard() {
        const location = await axios.get(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/dashboard')
            .then((response) => {
                this.bindDashboard(response.data);
            })
            .catch((error) => {
                app.notifications.Show({ type: Notifications.Type.Error, text: "Error Getting Dashboard" });
            })
            .finally(() => {
                document.getElementById("preloader").style.display = "none";
            });
    }


    private bindDashboard(data) {
        if (data.activeLocations === 0) {
            let noLocations = document.querySelector(".page-messages > .no-locations-message") as HTMLDivElement;
            noLocations.style.display = "flex";
        }

        if (data.hasUpcomingRenewal) {
            let renewal = document.querySelector(".page-messages > .renewal-message") as HTMLDivElement;
            renewal.style.display = "flex";
        }

        this.gridOptions = app.common.grid.CreateDefaultGridOptions();
        this.gridOptions.sideBar = false;
        this.gridOptions.columnDefs = app.common.grid.GetDashboardColumns();


        new agGrid.Grid(document.querySelector(".grid-placeholder  > .grid"), this.gridOptions);

        this.gridOptions.api.setRowData(data.upcomingShipments);

    }
}

class MyAccount {
    private data: any;
    private saveButton: HTMLButtonElement;
    private loadingMessage: HTMLSpanElement;
    private errorMessage: HTMLElement;


    private name: HTMLInputElement;
    private email: HTMLInputElement;
    private password: HTMLInputElement;
    private sendNotifications: HTMLInputElement;
    private billToEmail: HTMLInputElement;
    private billToEmailCC1: HTMLInputElement;
    private billToEmailCC2: HTMLInputElement;
    private billToEmailCC3: HTMLInputElement;
    private billToEmailCC4: HTMLInputElement;
    private billToEmailCC5: HTMLInputElement;

    private originalData: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init() {
        this.loadingMessage = document.querySelector(".loading-message") as HTMLSpanElement;
        this.errorMessage = document.querySelector(".page-messages > .validation-message");
        app.common.setupValidation(this.errorMessage);

        this.saveButton = document.getElementById("save-button") as HTMLButtonElement;
        this.saveButton.addEventListener("click", (evt) => {
            if (this.validateInputs()) {
                this.saveUser();
            }
        });

        this.name = document.getElementById("name") as HTMLInputElement;
        this.email = document.getElementById("email") as HTMLInputElement;
        this.password = document.getElementById("password") as HTMLInputElement;
        this.sendNotifications = document.getElementById("sendNotifications") as HTMLInputElement;
        this.billToEmail = document.getElementById("bill-to-email") as HTMLInputElement;
        this.billToEmailCC1 = document.getElementById("bill-to-email-cc1") as HTMLInputElement;
        this.billToEmailCC2 = document.getElementById("bill-to-email-cc2") as HTMLInputElement;
        this.billToEmailCC3 = document.getElementById("bill-to-email-cc3") as HTMLInputElement;
        this.billToEmailCC4 = document.getElementById("bill-to-email-cc4") as HTMLInputElement;
        this.billToEmailCC5 = document.getElementById("bill-to-email-cc5") as HTMLInputElement;

        app.blockPageReady = true;
        this.getUser();
    }


    private async getUser() {
        const location = await axios.get(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/account/' + app.data.user.userId)
            .then((response) => {
                this.bindUser(response.data);
            })
            .catch((error) => {
                app.notifications.Show({ type: Notifications.Type.Error, text: "Error Getting User" });
            })
            .finally(() => {
                document.getElementById("preloader").style.display = "none";
            });
    }

    private bindUser(data) {
        this.originalData = data;

        let user = data;
        this.name.value = user.name;
        this.email.value = user.email;

        if (user.sendNotifications) {
            this.sendNotifications.checked = true;
        }

        this.billToEmail.value = user.billToEmail || '';
        this.billToEmailCC1.value = user.billToEmailCC1 || '';
        this.billToEmailCC2.value = user.billToEmailCC2 || '';
        this.billToEmailCC3.value = user.billToEmailCC3 || '';
        this.billToEmailCC4.value = user.billToEmailCC4 || '';
        this.billToEmailCC5.value = user.billToEmailCC5 || '';

        if (user.customerType != 1) {
            this.billToEmail.parentElement.classList.remove("hidden");
            this.billToEmailCC1.parentElement.classList.remove("hidden");
            this.billToEmailCC2.parentElement.classList.remove("hidden");
            this.billToEmailCC3.parentElement.classList.remove("hidden");
            this.billToEmailCC4.parentElement.classList.remove("hidden");
            this.billToEmailCC5.parentElement.classList.remove("hidden");
        }
    }

    private buildPatchItem(name: string, val: string): any {
        let patch = {} as any;
        patch.op = "replace";
        patch.path = "/" + name;
        patch.value = val;

        return patch;
    }

    private validateInputs(): boolean {
        let isValid = true;
        app.common.hideErrorMessage();


        let inputs = document.querySelectorAll(".form-panel input.pix-input") as unknown as HTMLInputElement[];
        for (let elem of inputs) {
            let valid = app.common.validateInput(elem);
            if (!valid)
                return false;
        }

        // custom page validations
        if (this.password.value.trim().length > 20) {
            app.common.createElementErrorMsg(this.password, "maxlength", 20);
            return false;
        }

        if (this.password.value.trim().length < 5 && this.password.value.trim().length != 0) {
            app.common.createElementErrorMsg(this.password, "minlength", 5);
            return false;
        }


        return isValid;
    }

    private async saveUser() {
        this.saveButton.disabled = true;
        this.loadingMessage.style.display = "flex";

        let patchRequest = [];

        if (this.originalData.name != this.name.value) {
            patchRequest.push(this.buildPatchItem("name", this.name.value));
        }

        if (this.originalData.sendNotifications != this.sendNotifications.checked) {
            patchRequest.push(this.buildPatchItem("sendNotifications", this.sendNotifications.checked.toString()));
        }

        if (this.originalData.billToEmail != this.billToEmail.value) {
            patchRequest.push(this.buildPatchItem("billToEmail", this.billToEmail.value))
        }
        if (this.originalData.billToEmailCC1 != this.billToEmailCC1.value) {
            patchRequest.push(this.buildPatchItem("billToEmailCC1", this.billToEmailCC1.value))
        }
        if (this.originalData.billToEmailCC2 != this.billToEmailCC2.value) {
            patchRequest.push(this.buildPatchItem("billToEmailCC2", this.billToEmailCC2.value))
        }
        if (this.originalData.billToEmailCC3 != this.billToEmailCC3.value) {
            patchRequest.push(this.buildPatchItem("billToEmailCC3", this.billToEmailCC3.value))
        }
        if (this.originalData.billToEmailCC4 != this.billToEmailCC4.value) {
            patchRequest.push(this.buildPatchItem("billToEmailCC4", this.billToEmailCC4.value))
        }
        if (this.originalData.billToEmailCC5 != this.billToEmailCC5.value) {
            patchRequest.push(this.buildPatchItem("billToEmailCC5", this.billToEmailCC5.value))
        }

        if (this.password.value.trim().length > 0) {
            patchRequest.push(this.buildPatchItem("password", this.password.value));
        }


        if (patchRequest.length > 0) {

            const result =
                await axios.patch(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/account/' + app.data.user.userId + '/edit', patchRequest)
                    .then((response) => {
                        if (response.status == 204) {
                            app.notifications.Show({ type: Notifications.Type.Success, text: "Account Updated Successfully" });
                            this.password.value = "";
                            this.saveButton.disabled = false;
                            this.loadingMessage.style.display = "none";
                        }
                        else {
                            app.notifications.Show({ type: Notifications.Type.Error, text: "Error Updating Account" });
                            this.saveButton.disabled = false;
                            this.loadingMessage.style.display = "none";
                        }
                    })
                    .catch((error) => {
                        app.notifications.Show({ type: Notifications.Type.Error, text: "Error Updating Account" });
                        this.saveButton.disabled = false;
                        this.loadingMessage.style.display = "none";

                    });
        }
        else {
            this.saveButton.disabled = false;
            this.loadingMessage.style.display = "none";
        }
    }
}


class Users {
    private data: any;
    private saveButton: HTMLButtonElement;
    private loadingMessage: HTMLSpanElement;
    private errorMessage: HTMLElement;

    private formControls: HTMLDivElement;
    private formTitle: HTMLDivElement;
    private pageBar: HTMLDivElement;
    private addNewButton: HTMLButtonElement;


    private name: HTMLInputElement;
    private email: HTMLInputElement;
    private password: HTMLInputElement;
    private role: HTMLSelectElement;
    private sendNotifications: HTMLInputElement;

    private originalData: any;
    private action = "";

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init() {
        this.loadingMessage = document.querySelector(".loading-message") as HTMLSpanElement;
        this.errorMessage = document.querySelector(".page-messages > .validation-message");
        app.common.setupValidation(this.errorMessage);

        this.saveButton = document.getElementById("save-button") as HTMLButtonElement;
        this.saveButton.addEventListener("click", (evt) => {
            if (this.validateInputs()) {
                if (this.action === "edit") {
                    this.saveUserEdit();
                }
                else {
                    this.saveUserAdd();
                }
            }
        });

        this.formControls = document.querySelector(".form-controls") as HTMLDivElement;
        this.formTitle = document.querySelector(".form-title") as HTMLDivElement;
        this.pageBar = document.querySelector(".page-bar") as HTMLDivElement;

        this.addNewButton = document.querySelector(".add-new-button") as HTMLButtonElement;
        this.addNewButton.addEventListener("click", (evt) => {
            this.bindNewUser();
        });


        this.name = document.getElementById("name") as HTMLInputElement;
        this.email = document.getElementById("email") as HTMLInputElement;
        this.password = document.getElementById("password") as HTMLInputElement;
        this.role = document.getElementById("role") as HTMLSelectElement;
        this.sendNotifications = document.getElementById("sendNotifications") as HTMLInputElement;

        app.blockPageReady = true;
        this.getAllUsers();
    }

    private async getAllUsers() {
        const users = await axios.get(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/accounts/')
            .then((response) => {
                var users = response.data.filter(x => x.loginId !== app.data.user.userId);

                this.buildItemRows(users);
            })
            .catch((error) => {
                app.notifications.Show({ type: Notifications.Type.Error, text: "Error Getting Users" });
            })
            .finally(() => {
                document.getElementById("preloader").style.display = "none";
            });
    }

    private buildItemRows(users: any[]) {
        let itemContainer = document.querySelector(".item-table .rows") as HTMLDivElement;

        if (users.length === 0) { //blank row
            let row = document.createElement('div');
            row.className = "no-results";

            let text = document.createTextNode("No additional users are setup");
            row.appendChild(text);

            itemContainer.appendChild(row);

            return;
        }

        for (let user of users) {
            let row = document.createElement("div");
            row.classList.add("row");

            let cell1 = document.createElement("div");
            cell1.classList.add("cell", "item");
            cell1.innerHTML = user.name;

            let cell2 = document.createElement("div");
            cell2.classList.add("cell", "desc");
            cell2.innerHTML = user.email;

            let cell3 = document.createElement("div");
            cell3.classList.add("cell", "qty");
            cell3.innerHTML = user.loginTypeString;

            let cell5 = document.createElement("div");
            cell5.classList.add("cell", "qty");
            if (user.sendNotifications) {
                cell5.innerHTML = '<div><span><svg class="icon green"><use xlink:href="/images/icons.svg#check"></use></svg></span></div>';
            }
            else {
                cell5.innerHTML = "";
            }

            let cell4 = document.createElement('div');
            cell4.classList.add("cell", "actions");

            let editButton = document.createElement('button');
            editButton.dataset.idx = user.loginId.toString();
            editButton.dataset.action = "edit";
            editButton.classList.add("action-button", "edit");
            editButton.innerHTML = '<div title="Edit"><span><svg class="action-icon"><use xlink:href="/images/icons.svg#pencil-alt"></use></svg></span></div>';
            cell4.appendChild(editButton);

            let deleteButton = document.createElement('button');
            deleteButton.dataset.idx = user.loginId.toString();
            deleteButton.dataset.action = "delete";
            deleteButton.classList.add("action-button", "delete");
            deleteButton.innerHTML = '<div title="Delete"><span><svg class="action-icon red"><use xlink:href="/images/icons.svg#times"></use></svg></span></div>';
            cell4.appendChild(deleteButton);

            row.appendChild(cell1);
            row.appendChild(cell2);
            row.appendChild(cell3);
            row.appendChild(cell5);
            row.appendChild(cell4);

            itemContainer.appendChild(row);
        }


        this.setupButtons();
    }

    private deleteUser(idx) {
        Swal.fire({
            title: 'Are you sure?',
            text: "This will permanently remove this user",
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: '#df8080',
            cancelButtonColor: '#999',
            confirmButtonText: 'Yes, remove them!'
        }).then(async (result) => {
            if (result.value) {

                const res =
                    await axios.delete(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/account/' + idx + '/delete')
                        .then((response) => {
                            if (response.status == 204) {
                                app.notifications.Queue({ type: Notifications.Type.Success, text: "User Removed Successfully" });
                                window.location.reload(); 
                            }
                            else {
                                app.notifications.Show({ type: Notifications.Type.Error, text: "Error Removing User" });
                            }
                        })
                        .catch((error) => {
                            app.notifications.Show({ type: Notifications.Type.Error, text: "Error Removing User" });

                        });


            }
        })
    }

    private setupButtons() {

        let deleteButtons = document.querySelectorAll(".action-button.delete");
        for (let d of deleteButtons) {
            d.addEventListener("click", (evt) => {
                evt.stopPropagation();
                evt.preventDefault();

                let button = evt.currentTarget as HTMLButtonElement;
                let id = button.dataset.idx;

                this.deleteUser(id);
            });
        }

        let editButtons = document.querySelectorAll(".action-button.edit");
        for (let e of editButtons) {
            e.addEventListener("click", (evt) => {
                evt.stopPropagation();
                evt.preventDefault();

                let button = evt.currentTarget as HTMLButtonElement;
                let id = button.dataset.idx;

                this.getUser(id);
            });
        }
    }

    private async getUser(idx) {
        const location = await axios.get(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/account/' + idx)
            .then((response) => {
                let user = response.data;
                this.bindExistingUser(user);
            })
            .catch((error) => {
                app.notifications.Show({ type: Notifications.Type.Error, text: "Error Getting User" });
            })
            .finally(() => {
                document.getElementById("preloader").style.display = "none";
            });
    }

    private bindExistingUser(data) {
        this.originalData = data;
        this.action = "edit";

        app.common.hideErrorMessage();


        let user = data;
        this.name.value = user.name;
        this.email.value = user.email;
        this.password.value = "";

        this.role.value = user.loginType;

        if (user.sendNotifications) {
            this.sendNotifications.checked = true;
        }
        else {
            this.sendNotifications.checked = false;
        }

        this.formTitle.innerHTML = "Edit User";
        this.formControls.style.display = "flex";
        this.pageBar.style.display = "flex";
    }

    private bindNewUser() {
        this.action = "add";

        app.common.hideErrorMessage();

        this.name.value = "";
        this.email.value = "";
        this.password.value = "";

        this.role.value = "";
        this.sendNotifications.checked = true;

        this.formTitle.innerHTML = "Add New User";
        this.formControls.style.display = "flex";
        this.pageBar.style.display = "flex";
    }

    private buildPatchItem(name: string, val: string): any {
        let patch = {} as any;
        patch.op = "replace";
        patch.path = "/" + name;
        patch.value = val;

        return patch;
    }

    private validateInputs(): boolean {
        let isValid = true;
        app.common.hideErrorMessage();


        let inputs = document.querySelectorAll(".form-panel input.pix-input") as unknown as HTMLInputElement[];
        for (let elem of inputs) {
            let valid = app.common.validateInput(elem);
            if (!valid)
                return false;
        }

        // custom page validations
        if (this.password.value.trim().length > 20) {
            app.common.createElementErrorMsg(this.password, "maxlength", 20);
            return false;
        }

        if (this.password.value.trim().length < 5 && this.password.value.trim().length != 0) {
            app.common.createElementErrorMsg(this.password, "minlength", 5);
            return false;
        }

        if (this.action === "add") {
            if (this.password.value.trim().length === 0) {
                app.common.createElementErrorMsg(this.password, "required");
                return false;
            }
        }

        if (this.role.selectedIndex === 0) {
            app.common.createElementErrorMsg(this.role, "requiredSelect");
            return false;
        }


        return isValid;
    }

    private async saveUserAdd() {
        let user = {} as any;

        user.loginId = 0;
        user.customerId = app.data.user.customerId;
        user.name = this.name.value;
        user.email = this.email.value;
        user.newPassword = this.password.value;
        user.oldPassword = this.password.value;
        user.loginType = this.role.selectedOptions[0].value;
        user.sendNotifications = this.sendNotifications.checked.toString();

        const result =
            await axios.post(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/account/add', user)
                .then((response) => {
                    if (response.status == 204) {
                        app.notifications.Queue({ type: Notifications.Type.Success, text: "Account Added Successfully" });
                        this.loadingMessage.style.display = "none";
                        window.location.reload();
                    }
                })
                .catch((error) => {
                    app.common.showErrorMessage(error.response.data);
                    app.notifications.Show({ type: Notifications.Type.Error, text: "Error Adding Account" });
                    this.saveButton.disabled = false;
                    this.loadingMessage.style.display = "none";

                });

    }


    private async saveUserEdit() {
        this.saveButton.disabled = true;
        this.loadingMessage.style.display = "flex";

        let patchRequest = [];

        if (this.originalData.name != this.name.value) {
            patchRequest.push(this.buildPatchItem("name", this.name.value));
        }

        if (this.originalData.email != this.email.value) {
            patchRequest.push(this.buildPatchItem("email", this.email.value));
        }

        if (this.originalData.sendNotifications != this.sendNotifications.checked) {
            patchRequest.push(this.buildPatchItem("sendNotifications", this.sendNotifications.checked.toString()));
        }

        if (this.password.value.trim().length > 0) {
            patchRequest.push(this.buildPatchItem("password", this.password.value));
        }


        if (this.originalData.loginType != this.role.selectedOptions[0].value) {
            patchRequest.push(this.buildPatchItem("loginType", this.role.selectedOptions[0].value));
        }

        if (patchRequest.length > 0) {

            const result =
                await axios.patch(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/account/' + this.originalData.loginId + '/edit', patchRequest)
                    .then((response) => {
                        if (response.status == 204) {
                            app.notifications.Queue({ type: Notifications.Type.Success, text: "Account Updated Successfully" });
                            this.loadingMessage.style.display = "none";
                            window.location.reload();
                        }
                    })
                    .catch((error) => {
                        app.common.showErrorMessage(error.response.data);
                        app.notifications.Show({ type: Notifications.Type.Error, text: "Error Updating Account" });
                        this.saveButton.disabled = false;
                        this.loadingMessage.style.display = "none";

                    });
        }
        else {
            this.saveButton.disabled = false;
            this.loadingMessage.style.display = "none";
        }
    }
}



class EmailLists {
    private data: any;
    private saveButton: HTMLButtonElement;
    private loadingMessage: HTMLSpanElement;
    private errorMessage: HTMLElement;

    private formControls: HTMLDivElement;
    private formTitle: HTMLDivElement;
    private pageBar: HTMLDivElement;
    private addNewButton: HTMLButtonElement;


    private name: HTMLInputElement;
    private email: HTMLInputElement;

    private originalData: any;
    private action = "";

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init() {
        this.loadingMessage = document.querySelector(".loading-message") as HTMLSpanElement;
        this.errorMessage = document.querySelector(".page-messages > .validation-message");
        app.common.setupValidation(this.errorMessage);

        this.saveButton = document.getElementById("save-button") as HTMLButtonElement;
        this.saveButton.addEventListener("click", (evt) => {
            if (this.validateInputs()) {
                if (this.action === "edit") {
                    this.saveEmailEdit();
                }
                else {
                    this.saveEmailAdd();
                }
            }
        });

        this.formControls = document.querySelector(".form-controls") as HTMLDivElement;
        this.formTitle = document.querySelector(".form-title") as HTMLDivElement;
        this.pageBar = document.querySelector(".page-bar") as HTMLDivElement;

        //this.addNewButton = document.querySelector(".add-new-button") as HTMLButtonElement;
        //this.addNewButton.addEventListener("click", (evt) => {
        //    this.bindNewUser();
        //});


        this.name = document.getElementById("name") as HTMLInputElement;
        this.email = document.getElementById("email") as HTMLInputElement;

        app.blockPageReady = true;
        this.getAllEmails();
    }

    private async getAllEmails() {
        const users = await axios.get(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/employee-emails/')
            .then((response) => {
                this.buildItemRows(response.data);
            })
            .catch((error) => {
                app.notifications.Show({ type: Notifications.Type.Error, text: "Error Getting Email List" });
            })
            .finally(() => {
                document.getElementById("preloader").style.display = "none";
            });
    }

    private buildItemRows(users: any[]) {
        let itemContainer = document.querySelector(".item-table .rows") as HTMLDivElement;

        if (users.length === 0) { //blank row
            let row = document.createElement('div');
            row.className = "no-results";

            let text = document.createTextNode("No employee emails are setup");
            row.appendChild(text);

            itemContainer.appendChild(row);

            return;
        }

        for (let user of users) {
            let row = document.createElement("div");
            row.classList.add("row");

            let cell1 = document.createElement("div");
            cell1.classList.add("cell", "item");
            cell1.innerHTML = user.name;

            let cell2 = document.createElement("div");
            cell2.classList.add("cell", "desc");
            cell2.innerHTML = user.email;

            let cell3 = document.createElement("div");
            cell3.classList.add("cell", "item");
            cell3.innerHTML = user.pdfStates;

            let cell5 = document.createElement("div");
            cell5.classList.add("cell", "item");
            cell5.innerHTML = user.pdfStatesSpanish;

            let cell6 = document.createElement("div");
            cell6.classList.add("cell", "item");
            cell6.innerHTML = new Date(user.renewalDate).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' });

            let cell4 = document.createElement('div');
            cell4.classList.add("cell", "actions");

            let editButton = document.createElement('button');
            editButton.dataset.idx = user.employeePDFId.toString();
            editButton.dataset.action = "edit";
            editButton.classList.add("action-button", "edit");
            editButton.innerHTML = '<div title="Edit"><span><svg class="action-icon"><use xlink:href="/images/icons.svg#pencil-alt"></use></svg></span></div>';
            cell4.appendChild(editButton);

            let deleteButton = document.createElement('button');
            deleteButton.dataset.idx = user.employeePDFId.toString();
            deleteButton.dataset.action = "delete";
            deleteButton.classList.add("action-button", "delete");
            deleteButton.innerHTML = '<div title="Delete"><span><svg class="action-icon red"><use xlink:href="/images/icons.svg#times"></use></svg></span></div>';
            cell4.appendChild(deleteButton);

            row.appendChild(cell1);
            row.appendChild(cell2);
            row.appendChild(cell3);
            row.appendChild(cell5);
            row.appendChild(cell6);
            row.appendChild(cell4);

            itemContainer.appendChild(row);
        }


        this.setupButtons();
    }

    private deleteEmail(idx) {
        Swal.fire({
            title: 'Are you sure?',
            text: "This will permanently remove this email",
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: '#df8080',
            cancelButtonColor: '#999',
            confirmButtonText: 'Yes, remove it!'
        }).then(async (result) => {
            if (result.value) {

                const res =
                    await axios.delete(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/employee-emails/' + idx + '/delete')
                        .then((response) => {
                            if (response.status == 204) {
                                app.notifications.Queue({ type: Notifications.Type.Success, text: "Email Removed Successfully" });
                                window.location.reload();
                            }
                            else {
                                app.notifications.Show({ type: Notifications.Type.Error, text: "Error Removing Email" });
                            }
                        })
                        .catch((error) => {
                            app.notifications.Show({ type: Notifications.Type.Error, text: "Error Removing Email" });

                        });


            }
        })
    }

    private setupButtons() {

        let deleteButtons = document.querySelectorAll(".action-button.delete");
        for (let d of deleteButtons) {
            d.addEventListener("click", (evt) => {
                evt.stopPropagation();
                evt.preventDefault();

                let button = evt.currentTarget as HTMLButtonElement;
                let id = button.dataset.idx;

                this.deleteEmail(id);
            });
        }

        let editButtons = document.querySelectorAll(".action-button.edit");
        for (let e of editButtons) {
            e.addEventListener("click", (evt) => {
                evt.stopPropagation();
                evt.preventDefault();

                let button = evt.currentTarget as HTMLButtonElement;
                let id = button.dataset.idx;

                this.getEmail(id);
            });
        }
    }

    private async getEmail(idx) {
        const location = await axios.get(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/employee-emails/' + idx)
            .then((response) => {
                let user = response.data;
                this.bindExistingEmail(user);
            })
            .catch((error) => {
                app.notifications.Show({ type: Notifications.Type.Error, text: "Error Getting Email" });
            })
            .finally(() => {
                document.getElementById("preloader").style.display = "none";
            });
    }

    private bindExistingEmail(data) {
        this.originalData = data;
        this.action = "edit";

        app.common.hideErrorMessage();


        let user = data;
        this.name.value = user.name;
        this.email.value = user.email;

        this.formTitle.innerHTML = "Edit Email";
        this.formControls.style.display = "flex";
        this.pageBar.style.display = "flex";
    }

    private bindNewEmail() {
        this.action = "add";

        app.common.hideErrorMessage();

        this.name.value = "";
        this.email.value = "";


        this.formTitle.innerHTML = "Add New Email";
        this.formControls.style.display = "flex";
        this.pageBar.style.display = "flex";
    }

    private buildPatchItem(name: string, val: string): any {
        let patch = {} as any;
        patch.op = "replace";
        patch.path = "/" + name;
        patch.value = val;

        return patch;
    }

    private validateInputs(): boolean {
        let isValid = true;
        app.common.hideErrorMessage();


        let inputs = document.querySelectorAll(".form-panel input.pix-input") as unknown as HTMLInputElement[];
        for (let elem of inputs) {
            let valid = app.common.validateInput(elem);
            if (!valid)
                return false;
        }

        return isValid;
    }

    private async saveEmailAdd() {
        let user = {} as any;

        user.loginId = 0;
        user.customerId = app.data.user.customerId;
        user.name = this.name.value;
        user.email = this.email.value;

        const result =
            await axios.post(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/employee-emails/add', user)
                .then((response) => {
                    if (response.status == 204) {
                        app.notifications.Queue({ type: Notifications.Type.Success, text: "Account Added Successfully" });
                        this.loadingMessage.style.display = "none";
                        window.location.reload();
                    }
                })
                .catch((error) => {
                    app.common.showErrorMessage(error.response.data);
                    app.notifications.Show({ type: Notifications.Type.Error, text: "Error Adding Account" });
                    this.saveButton.disabled = false;
                    this.loadingMessage.style.display = "none";

                });

    }


    private async saveEmailEdit() {
        this.saveButton.disabled = true;
        this.loadingMessage.style.display = "flex";

        let patchRequest = [];

        if (this.originalData.name != this.name.value) {
            patchRequest.push(this.buildPatchItem("name", this.name.value));
        }

        if (this.originalData.email != this.email.value) {
            patchRequest.push(this.buildPatchItem("email", this.email.value));
        }

        if (patchRequest.length > 0) {

            const result =
                await axios.patch(app.data.config.apiUrl + 'customer/' + app.data.user.customerId + '/employee-emails/' + this.originalData.employeePDFId + '/edit', patchRequest)
                    .then((response) => {
                        if (response.status == 204) {
                            app.notifications.Queue({ type: Notifications.Type.Success, text: "Email Updated Successfully" });
                            this.loadingMessage.style.display = "none";
                            window.location.reload();
                        }
                    })
                    .catch((error) => {
                        app.common.showErrorMessage(error.response.data);
                        app.notifications.Show({ type: Notifications.Type.Error, text: "Error Updating Email" });
                        this.saveButton.disabled = false;
                        this.loadingMessage.style.display = "none";

                    });
        }
        else {
            this.saveButton.disabled = false;
            this.loadingMessage.style.display = "none";
        }
    }
}