
class IntranetSearch {

    private data: any;
    private searchText: HTMLInputElement;
    private searchButton: HTMLButtonElement;

    private itemTable: HTMLDivElement;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        this.searchText = document.getElementById("search-text") as HTMLInputElement;
        this.searchButton = document.getElementById("search-button") as HTMLButtonElement;

        this.itemTable = document.querySelector(".item-table") as HTMLDivElement;

        this.searchButton.addEventListener("click", (event) => {
            if (this.searchText.value.length > 0) {
                this.searchLocations();
            }
            else {
                this.itemTable.style.display = "none";
            }
        });


        this.searchText.addEventListener("keydown", (event) => {
            if (event.key === "Enter") {
                event.preventDefault();

                if (this.searchText.value.length > 0) {
                    this.searchLocations();
                }
                else {
                    this.itemTable.style.display = "none";
                }
            }
        });
    }

    private async searchLocations() {
        this.searchButton.disabled = true;

        const locations = await axios.post(app.data.config.apiUrl + 'customer/' + this.data + '/locations/search', {
            query: this.searchText.value
        });

        this.buildTable(locations.data);
    }

    private buildTable(items: any[]) {
        this.itemTable.style.display = "flex";

        let itemContainer = document.querySelector(".item-table .rows") as HTMLDivElement;
        itemContainer.innerHTML = "";

        var urlParams = new URLSearchParams(window.location.search);
        let key = urlParams.get("key");

        if (items.length == 1) {  // go to replace page
            window.location.href = "intranet-replace/" + items[0].locationId + "?key=" + key;
        }
        else if (items.length > 0) {  // show table
            let i = 0;

            for (let item of items) {
                let row = document.createElement("div");
                row.classList.add("row");
                row.setAttribute("data-idx", i.toString());

                let cell2 = document.createElement("div");
                cell2.classList.add("cell", "desc");
                cell2.innerHTML = item.name + ", " + item.address1 + ", " + item.city + ", " + item.state + ", " + item.zip;

                let cell4 = document.createElement("div");
                cell4.classList.add("cell", "qtyReplace");

                let link = document.createElement("a");
                link.href = "intranet-replace/" + item.locationId + "?key=" + key;
                link.innerHTML = "Order Replacements";

                cell4.appendChild(link);

                row.appendChild(cell2);
                row.appendChild(cell4);

                itemContainer.appendChild(row);

                i = i + 1;
            }

        }
        else {  // no results
            itemContainer.innerHTML = "<div style='padding: 10px; text-align: center; background: #fff;'>No locations match your search...</div>"
        }

        this.searchButton.disabled = false;
    }
}


class IntranetReplace {

    private data: any;
    private replaceButton: HTMLButtonElement;
    private loadingMessage: HTMLSpanElement;
    private errorMessage: HTMLElement;

    private name: HTMLInputElement;
    private attention: HTMLInputElement;
    private phone: HTMLInputElement;
    private address1: HTMLInputElement;
    private address2: HTMLInputElement;
    private city: HTMLInputElement;
    private stateSelect: HTMLSelectElement;
    private zip: HTMLInputElement;
    private invoiceNumber: HTMLInputElement;
    private specialInstructions: HTMLInputElement;

    private replacementWithin60Days: boolean = false;
    private recentOrUpcomingShipment: boolean = false;

    private checkboxAll: HTMLInputElement;
    private allInputs: any[];

    private referrer: string;
    private originalData: any;

    private customerId: string;
    private locationId: string;


    constructor(data: any) {
        this.data = data;

        this.customerId = data.customerId;
        this.locationId = data.locationId;

        this.init();
    }

    private init(): void {
        this.loadingMessage = document.querySelector(".loading-message") as HTMLSpanElement;
        this.errorMessage = document.querySelector(".page-messages > .validation-message");
        app.common.setupValidation(this.errorMessage);

        this.replaceButton = document.getElementById("save-button") as HTMLButtonElement;
        this.replaceButton.addEventListener("click", (evt) => {
            if (this.validateInputs()) {

                if (this.replacementWithin60Days) {
                    Swal.fire({
                        title: 'Approval Required',
                        html:  "There was a previous replacement request within the last 60 days for this location</br></br> Do you want to request approval to order this replacement poster?",
                        icon: 'question',
                        showCancelButton: true,
                        confirmButtonColor: '#df8080',
                        cancelButtonColor: '#999',
                        confirmButtonText: 'Yes, request approval!'
                    }).then(async (result) => {
                        if (result.value) {
                            this.replaceButton.disabled = true;
                            this.loadingMessage.style.display = "flex";

                            const result =
                                await axios.post(app.data.config.apiUrl + 'customer/' + this.customerId + '/locations/' + this.locationId + '/replace-approval', {})
                                    .then((response) => {
                                        if (response.status == 204) {
                                            app.notifications.Queue({ type: Notifications.Type.Success, text: "Order Approval Requested" });
                                            window.location.href = this.referrer;
                                        }
                                        else {
                                            app.notifications.Show({ type: Notifications.Type.Error, text: "Error Creating Approval Request" });
                                            this.replaceButton.disabled = false;
                                            this.loadingMessage.style.display = "none";
                                        }
                                    })
                                    .catch((error) => {
                                        app.notifications.Show({ type: Notifications.Type.Error, text: "Error Requesting Approval" });

                                    });
                        }
                    });
                }
                else if (this.recentOrUpcomingShipment) {
                    Swal.fire({
                        title: 'Approval Required',
                        html: "We have recently shipped, or will soon be shipping an updated poster to this location.  Replacements can not be ordered at this time</br></br> Do you want to request approval to order a replacement anyway?",
                        icon: 'question',
                        showCancelButton: true,
                        confirmButtonColor: '#df8080',
                        cancelButtonColor: '#999',
                        confirmButtonText: 'Yes, request approval!'
                    }).then(async (result) => {
                        if (result.value) {
                            this.replaceButton.disabled = true;
                            this.loadingMessage.style.display = "flex";

                            const result =
                                await axios.post(app.data.config.apiUrl + 'customer/' + this.customerId + '/locations/' + this.locationId + '/replace-approval', {})
                                    .then((response) => {
                                        if (response.status == 204) {
                                            app.notifications.Queue({ type: Notifications.Type.Success, text: "Order Approval Requested" });
                                            window.location.href = this.referrer;
                                        }
                                        else {
                                            app.notifications.Show({ type: Notifications.Type.Error, text: "Error Creating Approval Request" });
                                            this.replaceButton.disabled = false;
                                            this.loadingMessage.style.display = "none";
                                        }
                                    })
                                    .catch((error) => {
                                        app.notifications.Show({ type: Notifications.Type.Error, text: "Error Requesting Approval" });

                                    });
                        }
                    });
                }
                else {
                    this.createReplacement();
                }
            }
        });

        this.name = document.getElementById("name") as HTMLInputElement;
        this.attention = document.getElementById("attention") as HTMLInputElement;
        this.phone = document.getElementById("phone") as HTMLInputElement;
        this.address1 = document.getElementById("address1") as HTMLInputElement;
        this.address2 = document.getElementById("address2") as HTMLInputElement;
        this.city = document.getElementById("city") as HTMLInputElement;
        this.stateSelect = document.getElementById("state") as HTMLSelectElement;
        this.zip = document.getElementById("zip") as HTMLInputElement;
        this.invoiceNumber = document.getElementById("invoiceNumber") as HTMLInputElement;
        this.specialInstructions = document.getElementById("specialInstructions") as HTMLInputElement;

        this.stateSelect.value = "";

        this.referrer = document.referrer;

        app.blockPageReady = true;
        this.getLocation();

        this.zip.addEventListener("keypress", (evt: KeyboardEvent) => {
            let val = String.fromCharCode(evt.keyCode);
            var regex = /[0-9,-]/;
            if (!regex.test(val)) {
                evt.returnValue = false;
                evt.preventDefault();
            }
        });
    }

    private async getLocation() {
        const location = await axios.get(app.data.config.apiUrl + 'customer/' + this.customerId + '/location/' + this.locationId)
            .then((response) => {
                this.bindLocation(response.data);
            })
            .catch((error) => {
                app.notifications.Show({ type: Notifications.Type.Error, text: "Error Getting Location" });
            })
            .finally(() => {
                document.getElementById("preloader").style.display = "none";
            });


        let shipments = await axios.get(app.data.config.apiUrl + "customer/" + this.customerId + "/shipment-history/details/" + this.locationId)
            .then((response) => {
               this.bindShipments(response.data);
            });
    }


    private bindShipments(data: any[]) {
        if (data.length > 0) {

            let itemContainer = document.querySelector(".item-table.shipments .rows") as HTMLDivElement;

            let i = 0;
            for (let item of data) {
                let row = document.createElement("div");
                row.classList.add("row");
                row.setAttribute("data-idx", i.toString());

                let cell1 = document.createElement("div");
                cell1.classList.add("cell", "item2");

                if (typeof item.trackingNumber != 'undefined') {
                    const courier = TNV.getCourier(item.trackingNumber).toString();

                    if (courier) {
                        const url = TNV.getTrackingUrl(item.trackingNumber, courier);

                        cell1.innerHTML = "<a href='" + url + "' target='_blank'>" + item.trackingNumber + "</a>";
                    }
                    else {
                        cell1.innerHTML = "";
                    }
                }


                let cell2 = document.createElement("div");
                cell2.classList.add("cell", "item");
                cell2.innerHTML = item.dateProcessedString;

                let cell3 = document.createElement("div");
                cell3.classList.add("cell", "desc");
                cell3.innerHTML = item.shipmentDescription;

                let cell4 = document.createElement("div");
                cell4.classList.add("cell", "desc");
                cell4.innerHTML = item.itemsString;

                row.appendChild(cell1);
                row.appendChild(cell2);
                row.appendChild(cell3);
                row.appendChild(cell4);

                itemContainer.appendChild(row);

                i = i + 1;
            }




            itemContainer.style.display = "flex";

        }
    }

    private bindLocation(data: any) {
        this.originalData = data;

        let location = data;
        this.name.value = location.name;

        if (location.attention) {
            this.attention.value = location.attention;
        }

        if (location.phone) {
            this.phone.value = location.phone;
        }

        this.address1.value = location.address1;

        if (location.address2) {
            this.address2.value = location.address2;
        }

        this.city.value = location.city;
        this.stateSelect.value = location.state;
        this.zip.value = location.zip;

        if (location.invoiceNumber) {
            this.invoiceNumber.value = location.invoiceNumber;
        }

        if (location.specialInstructions) {
            this.specialInstructions.value = location.specialInstructions;
        }

        this.replacementWithin60Days = location.replacementWithin60Days;

        this.recentOrUpcomingShipment = location.recentOrUpcomingShipment;

        this.buildItemRows(location.items);
        this.setupRowEvents();
    }


    private buildItemRows(items: any[]) {
        let itemContainer = document.querySelector(".item-table.items .rows") as HTMLDivElement;

        let i = 0;
        for (let item of items) {
            let row = document.createElement("div");
            row.classList.add("row");
            row.setAttribute("data-idx", i.toString());

            let cell0 = document.createElement("div");
            cell0.classList.add("cell", "ckbox");

            let fe1 = document.createElement("div");
            fe1.classList.add("form-element", "checkBox");

            let pixCB1 = document.createElement("div");
            pixCB1.classList.add("pix-checkbox");

            let cb1 = document.createElement("input");
            cb1.type = "checkbox";
            cb1.id = "checkbox-" + i;

            let lbl1 = document.createElement("label");
            lbl1.htmlFor = "checkbox-" + i;

            pixCB1.appendChild(cb1);
            pixCB1.appendChild(lbl1);

            fe1.appendChild(pixCB1);
            cell0.appendChild(fe1);


            let cell1 = document.createElement("div");
            cell1.classList.add("cell", "item");
            cell1.innerHTML = item.item;

            let cell2 = document.createElement("div");
            cell2.classList.add("cell", "desc");
            cell2.innerHTML = item.description;

            let cell3 = document.createElement("div");
            cell3.classList.add("cell", "qty");
            cell3.innerHTML = item.quantity;

            let cell4 = document.createElement("div");
            cell4.classList.add("cell", "qtyReplace");

            let fe2 = document.createElement("div");
            fe2.classList.add("form-element");

            let ip1 = document.createElement("input");
            ip1.type = "hidden";
            ip1.id = "item-id-" + i;
            ip1.value = item.locationItemId;

            let ip2 = document.createElement("input");
            ip2.classList.add("pix-input", "qtyToReplace");
            ip2.type = "text";
            ip2.id = "qty-input-" + i;
            ip2.value = "0";
            ip2.setAttribute("data-max", item.quantity);
            ip2.maxLength = 1;
            ip2.disabled = true;

            fe2.appendChild(ip1);
            fe2.appendChild(ip2);

            cell4.appendChild(fe2);




            row.appendChild(cell0);
            row.appendChild(cell1);
            row.appendChild(cell2);
            row.appendChild(cell3);
            row.appendChild(cell4);

            itemContainer.appendChild(row);

            i = i + 1;
        }
    }

    private setupRowEvents() {
        let allCheckBoxes = document.querySelectorAll(".item-table.items .rows input[type='checkbox']") as unknown as HTMLInputElement[];
        this.allInputs = document.querySelectorAll(".item-table.items .rows input[type='text']") as unknown as HTMLInputElement[];
        this.checkboxAll = document.getElementById("checkbox-header") as HTMLInputElement;

        for (const ck of allCheckBoxes) {
            ck.addEventListener("change", (evt) => {
                let ckbox = evt.srcElement as HTMLInputElement;

                let idx = ckbox.id.replace("checkbox-", "");

                let tb = document.getElementById("qty-input-" + idx) as HTMLInputElement;

                if (ckbox.checked) {
                    tb.disabled = false;
                }
                else {
                    tb.value = "0";
                    tb.classList.remove("invalid");
                    tb.disabled = true;
                }

            });
        }


        for (const tb of this.allInputs) {
            tb.addEventListener("keypress", (evt: KeyboardEvent) => {
                let val = String.fromCharCode(evt.keyCode);
                var regex = /[0-9]/;
                if (!regex.test(val)) {
                    evt.returnValue = false;
                    evt.preventDefault();
                }
            });
        }


        this.checkboxAll.addEventListener("change", (evt) => {
            for (var i = 0; i < allCheckBoxes.length; i++) {
                allCheckBoxes[i].checked = this.checkboxAll.checked;

                var evt = document.createEvent("HTMLEvents");
                evt.initEvent("change", false, true);
                allCheckBoxes[i].dispatchEvent(evt);
            }
        });
    }


    private validateInputs(): boolean {
        let isValid = true;
        app.common.hideErrorMessage();

        for (let tb of this.allInputs) {
            tb.classList.remove("invalid");
        }

        let inputs = document.querySelectorAll(".form-panel input.pix-input") as unknown as HTMLInputElement[];
        for (let elem of inputs) {
            let valid = app.common.validateInput(elem);
            if (!valid)
                return false;
        }

        // custom page validations
        if (this.stateSelect.selectedIndex === 0) {
            app.common.createElementErrorMsg(this.stateSelect, "requiredSelect");
            return false;
        }

        if (!app.common.validateZipCode(this.zip)) {
            app.common.createElementErrorMsg(this.zip, "custom", 0, "The Zip code does not appear to be valid");
            return false;
        }

        isValid = this.validateGridInputs();

        return isValid;
    }


    private validateGridInputs(): boolean {
        let anyFailed = false;

        let count = 0;

        for (let tb of this.allInputs) {
            if (tb.disabled === false) {
                if (tb.value.trim().length <= 0) {
                    tb.classList.add("invalid");
                    app.common.createElementErrorMsg(tb, "custom", 0, "The replacement quantity is required");
                    anyFailed = true;
                }

                if (isNaN(parseInt(tb.value.trim()))) {
                    tb.classList.add("invalid");
                    app.common.createElementErrorMsg(tb, "custom", 0, "The replacement quantity must be a number");
                    return false;
                }

                if (parseInt(tb.value.trim()) > parseInt(tb.getAttribute('data-max'))) {
                    tb.classList.add("invalid");
                    app.common.createElementErrorMsg(tb, "custom", 0, "The replacement quantity may not be greater than the original order quantity");
                    anyFailed = true;
                }

                if (parseInt(tb.value.trim()) <= 0) {
                    tb.classList.add("invalid");
                    app.common.createElementErrorMsg(tb, "custom", 0, "The replacement quantity must be greater than 0");
                    anyFailed = true;
                }

                count += 1;
            }
        }

        if (count < 1) {
            anyFailed = true;
        }

        return !anyFailed;
    }



    private buildPatchItem(name: string, val: string): any {
        let patch = {} as any;
        patch.op = "replace";
        patch.path = "/" + name;
        patch.value = val;

        return patch;
    }


    private async createReplacement() {
        this.replaceButton.disabled = true;
        this.loadingMessage.style.display = "flex";

        let repRequest = {} as any;

        let patchRequest = [];

        if (this.originalData.name != this.name.value) {
            patchRequest.push(this.buildPatchItem("name", this.name.value));
        }

        if (this.originalData.attention != this.attention.value) {
            patchRequest.push(this.buildPatchItem("attention", this.attention.value));
        }

        if (this.originalData.address1 != this.address1.value) {
            patchRequest.push(this.buildPatchItem("address1", this.address1.value));
        }

        if (this.originalData.address2 != this.address2.value) {
            patchRequest.push(this.buildPatchItem("address2", this.address2.value));
        }

        if (this.originalData.city != this.city.value) {
            patchRequest.push(this.buildPatchItem("city", this.city.value));
        }

        if (this.originalData.state != this.stateSelect.selectedOptions[0].value) {
            patchRequest.push(this.buildPatchItem("state", this.stateSelect.value));
        }

        if (this.originalData.zip != this.zip.value) {
            patchRequest.push(this.buildPatchItem("zip", this.zip.value));
        }

        if (this.originalData.phone != this.phone.value) {
            patchRequest.push(this.buildPatchItem("phone", this.phone.value));
        }

        if (this.originalData.specialInstructions != this.specialInstructions.value) {
            patchRequest.push(this.buildPatchItem("specialInstructions", this.specialInstructions.value));
        }


        repRequest.editPatch = patchRequest;
        repRequest.items = [];

        for (let tb of this.allInputs) {
            if (tb.disabled === false) {
                let idx = tb.id.replace("qty-input-", "");
                let itemId = document.getElementById("item-id-" + idx) as HTMLInputElement;

                let item = {} as any;

                item.ItemId = itemId.value;
                item.Quantity = tb.value;

                repRequest.items.push(item);
            }
        }



        if (repRequest.items.length > 0) {

            const result =
                await axios.post(app.data.config.apiUrl + 'intranet/customer/' + this.customerId + '/locations/' + this.locationId + '/replace', repRequest)
                    .then((response) => {
                        if (response.status == 204) {
                            app.notifications.Queue({ type: Notifications.Type.Success, text: "Replacement Order Created" });

                            window.location.href = this.referrer;
                        }
                        else {
                            app.notifications.Show({ type: Notifications.Type.Error, text: "Error Creating Replacement" });
                            this.replaceButton.disabled = false;
                            this.loadingMessage.style.display = "none";
                        }
                    })
                    .catch((error) => {
                        app.notifications.Show({ type: Notifications.Type.Error, text: "Error Creating Replacement" });
                        this.replaceButton.disabled = false;
                        this.loadingMessage.style.display = "none";

                    });
        }
        else {
            this.replaceButton.disabled = false;
            this.loadingMessage.style.display = "none";
        }
    }
}
