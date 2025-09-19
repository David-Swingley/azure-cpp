/** Grid for list of locations */

class LocationsList {

    /**
     * Initialies the information much of which is related to
     * the table
     * @constructor
     * @param {*} data - Raw html of json serialized data
     */
    constructor(data) {

        this.columnDefsLocationsList = [
            {headerName: "Exp. Date", field: "expirationDate", cellClass: ['table-column'], width: 110},
            {
                headerName: "Edit/View", 
                field: "editOrView", 
                cellClass: ["center-column", 'table-column', "pointer"], 
                width: 120,
                suppressContextMenu: true,
                cellRenderer: function(params) {
                    return '<span><img src="../../images/editviewicon.svg" alt="edit-view-icon"></span>';
                }
            },
            {
                headerName: "Inactivate", 
                field: "inactivate", 
                cellClass: ["center-column", "table-column", "pointer"], 
                width: 120,
                suppressContextMenu: true,
                cellRenderer: function(params) {
                    return '<span><img src="../../images/inactivateicon.svg" alt="inactivate-icon"></span>';
                }
            },
            {headerName: "Replace", field: "replace", cellClass: ["replace-column", "open-sans-bold", "center-column", "pointer"], width: 100}
        ];
        this.customerId = new CookieHandler().getCookies().customerId;
        
        this.init();
        // for (let i = 0; i < 999999; ++i){
        //     console.log(i)
        // }
    }

    /**
     * Adds main js comonents and fetches the list of locations
     */
    init = () => {
        new CompanyHeader();
        new NavBar(true, false, "locations-list-opt");
        this.initializeTable();
        axios.get(app.data.config.apiUrl + "customer/" + this.customerId + "/locations")
            .then(res => {
                //console.log(res.data)
                const { data } = res;
                this.rowData = [];

                for (let i = 0; i < data.length; ++i) {
                    let {
                        startDate,
                        locationId,
                        name,
                        address1,
                        address2,
                        attention,
                        city,
                        phone,
                        customerMemo,
                        specialInstructions,
                        invoiceNumber,
                        endDate,
                        planYear,
                        state,
                        zip,
                        items
                    } = data[i];
                    const date = new Date(endDate);
                    if (address2) { //address 2 isn't blank/undefined
                        address2 = address2 + ",";
                    } else {
                        address2 = "";
                    }
                    this.rowData.push({
                        addrID: locationId,
                        invoiceNumber,
                        companyName: name,
                        address1,
                        address2,
                        attentionPerson: attention,
                        city,
                        phone,
                        state,
                        specialInstructions,
                        customerMemo,
                        zip,
                        planYear,
                        startDate,
                        shipToAddress: `${name}, ${attention}, ${address1}, ${address2} ${city}, ${state}, ${zip}`,
                        expirationDate: `${date.getMonth() + 1}/${date.getDate()}/${date.getFullYear()}`,
                        replace: 'Replace',
                        items
                    });
                }
                this.fillTable();
                let gh = new GridHeadings(this.locationsListTable.getGridOptions(), "List of Locations", this.rowData);
                gh.setExportButton("locations-list-active", "Locations");
            })
            .catch(err => {
                console.log(err);
            });
    }
    
    /**
     * Initalizes the table
     */
    initializeTable = () => {
        const optionToAdd = {
            onCellClicked: info => {
                const { colId } = info.column;
                const { addrID: locId } = info.data;
                if (colId === "editOrView") {
                    axios.get(app.data.config.apiUrl + "customer/" + this.customerId + "/locations/" + locId)
                        .then(res => {
                            window.localStorage.setItem('locationData', JSON.stringify(res.data));
                            window.location = `https://${window.location.host}/EditOrder`;
                        })
                        .catch(err => {
                            console.log(err);
                        });
                } else if (colId === "inactivate") {
                    if (confirm("Are you sure you would like to inactivate this location?")) {
                        axios.post(app.data.config.apiUrl + "customer/" + this.customerId + "/locations/" + locId + "/inactivate", {})
                            .then(res => {
                                this.rowData = this.rowData.filter(function ({ addrID }) {
                                    return addrID !== locId;
                                });
                                this.fillTable();
                            })
                            .catch(err => {
                                console.log(err);
                            });
                    }
                } else if (colId === "replace") {
                    axios.get(app.data.config.apiUrl + "customer/" + this.customerId + "/locations/" + locId)
                        .then(res => {
                            window.localStorage.setItem('locationData', JSON.stringify(res.data));
                            window.location = `https://${window.location.host}/ReplaceOrder`;
                        })
                        .catch(err => {
                            console.log(err);
                        });
                }
            },
            suppressPaginationPanel: true
        };
        this.locationsListTable = new AddressTable(
            this.columnDefsLocationsList,
            document.getElementById('locations-list-grid'),
            optionToAdd
        );
    }

    /**
     * populates table data
     */
    fillTable = () =>{
        this.locationsListTable.createTable(this.rowData);
        //this.locationsListTable.getGridOptions().api.paginationGoToPage(4);
    }

}
