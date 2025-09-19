
class MultiOrderAutoItemSearch {
    private searchInput: PixComponents.SearchInput;
    private gridOptions: any;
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
                width: 300,
            },
            {
                headerName: "Description",
                field: "description"
            },
            {
                headerName: "State",
                field: "state",
                suppressSizeToFit: true,
                width: 80,
            },
            {
                headerName: "Zip Count",
                field: "zipCount",
                suppressSizeToFit: true,
                width: 150,
                cellStyle: { 'text-align': 'center' },
                cellRenderer: function (params) {
                    return params.value
                }
            },
            {
                headerName: "Item Count",
                field: "itemCount",
                suppressSizeToFit: true,
                width: 150,
                cellStyle: { 'text-align': 'center' },
                cellRenderer: function (params) {
                    return params.value
                }
            },
        ];

        this.gridOptions = app.common.GetDefaultGridOptions();
        this.gridOptions.columnDefs = columnDefs;

        let grid = new agGrid.Grid(document.querySelector(".grid-placeholder > .grid"), this.gridOptions);

        this.gridOptions.onRowDoubleClicked = (row) => {
            window.location.href = "/multi-order/auto-items/" + row.data.autoItemId + "/edit";
        };


        this.gridOptions.onRowClicked = (row) => {
            if (row.event.ctrlKey) {
                window.open("/multi-order/auto-items/" + row.data.autoItemId + "/edit", "_blank");
            }
        }

        if (app.data.routing.action === "index") {
            this.gridOptions.api.setRowData(this.data);
        }

        this.searchInput = new PixComponents.SearchInput('.search-placeholder', {
            width: 600,
            placeholder: "Find by Name or Description...",
            minInput: 2
        });

        this.searchInput.onReset((evt) => {
            this.gridOptions.api.setRowData(this.data);
        });

        this.searchInput.onSearchRequested(async event => {
            this.searchInput.Spin(true);

            const items = await axios.post(app.data.config.apiUrl + 'multi-order/auto-items/search', {
                query: event.search
            });

            this.gridOptions.api.setRowData(items.data);

            this.searchInput.Spin(false);
        });
    }
}

class MultiOrderAutoItemDetail {
    private data: any;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
    }
}


class MultiOrderAutoItemEdit {
    private data: any;
    private multiSelect: any;
    private select: HTMLSelectElement;

    private currentItemCount: number;
    private areItemsChanged: boolean;

    constructor(data: any) {
        this.data = data;
        this.init();
    }

    private init(): void {
        app.common.editors.Enable();

        app.common.EnableGlobalHandling("AutoItem", "autoItemId", "name", "multi-order/auto-items");
        app.common.HandleDeletions();
        app.common.HandleAdditions();
        app.common.HandleEdits();


        if (typeof this.data.items !== 'undefined') {
            this.currentItemCount = this.data.items.length;
        }
        else {
            this.currentItemCount = 0;
        }

        this.select = document.getElementById("itemsSelect") as HTMLSelectElement;
        if (typeof this.data.items !== 'undefined') {
            for (let i = 0; i < this.select.options.length; i++) {
                let opt = this.select.options[i] as HTMLOptionElement;

                for (let z = 0; z < this.data.items.length; z++) {
                    if (this.data.items[z].itemId.toString() === opt.value) {
                        opt.selected = true;
                        break;
                    }
                }
            }
        }

        this.select.addEventListener("change", (evt) => {
            app.common.OtherEditorsChangingState = true;
            app.common.RaiseDirtyEvent();
            this.multiSelect.classList.remove("invalid");

            this.areItemsChanged = true;
        });

        this.multiSelect = multi(this.select, {
            enable_search: true,
            non_selected_header: "Available Items",
            selected_header: "Selected Items"
        });

        app.common.CustomValidationCallback = () => {
            let selectedItems = [...this.select.options].filter(option => option.selected);
            if (selectedItems.length === 0) {
                app.common.messages.Add("errors", "Items Select", "You must select at least one item from the list");
                this.multiSelect.classList.add("invalid");
                return false;
            }

            return true;
        }

        app.common.AppendDataToSubmitCallback = (entity) => {
            const selectedItems = [...this.select.options].filter(option => option.selected);

            if (app.data.routing.action === "create") {
                entity.items = [];

                for (const opt of selectedItems) {
                    let item = {} as any;
                    item.itemId = parseInt(opt.value);
                    entity.items.push(item);
                }
            }
            else if (app.data.routing.action === "edit") {         
                if (this.areItemsChanged) {
                    for (let idx = this.currentItemCount - 1; idx >= 0; idx--) {
                        let patch = {} as any;
                        patch.path = "/multiOrderAutoItemMappings/" + idx;
                        patch.op = "remove";

                        entity.push(patch);
                    }

                    let i = 0;
                    for (const opt of selectedItems) {
                        let item = {} as any;
                        item.itemId = parseInt(opt.value);
                        item.autoItemId = this.data.autoItemId

                        let patch = {} as any;
                        patch.path = "/multiOrderAutoItemMappings/-";
                        patch.op = "add";
                        patch.value = item;

                        entity.push(patch);
                        i++;
                    }
                    this.currentItemCount = i;
                }

                this.areItemsChanged = false;
                app.common.OtherEditorsChangingState = false;
            }

            return entity;
        }
    }
}