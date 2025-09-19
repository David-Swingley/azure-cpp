/** class for the homepage page */
class Homepage {
    /**
     * Initializes the tables' columns
     *
     */
    constructor() {
        this.columnDefsShipmentsTable = [{
                headerName: "State",
                field: "state",
                cellClass: ["state-column", "table-column"],
            },
            {
                headerName: "Approximate Arrival Time",
                field: "month",
                cellClass: ["table-column"],
            },
            {
                headerName: "Reason",
                field: "reason",
                cellClass: ["table-column"],
                width: 350,
            },
            {
                headerName: "Description",
                field: "description",
                cellClass: ["table-column"],
                width: 600,
            },
        ];

        this.columnDefsRenewalDates = [{
                headerName: "Renew",
                field: "renew",
                cellClass: ["center-column", "table-column", "pointer"],
                width: 90,
                suppressContextMenu: true,
                suppressCellSelection: true,
                checkboxSelection: true,
            },
            {
                headerName: "Invoice Number",
                field: "invoiceNumber",
                cellClass: ["table-column"],
                width: 150,
            },
            {
                headerName: "Company Name",
                field: "companyName",
                hide: true,
                width: 0,
            },
            { headerName: "Address 1", field: "address1", hide: true, width: 0 },
            { headerName: "Address 2", field: "address2", hide: true, width: 0 },
            {
                headerName: "Attention Person",
                field: "attentionPerson",
                hide: true,
                width: 0,
            },
            { headerName: "City", field: "city", hide: true, width: 0 },
            { headerName: "State", field: "state", hide: true, width: 0 },
            { headerName: "Zipcode", field: "zip", hide: true, width: 0 },
            {
                headerName: "Address",
                field: "shipToAddress",
                cellClass: ["table-column"],
                width: 600,
            },
            {
                headerName: "Exp. Date",
                field: "expirationDate",
                cellClass: ["table-column"],
                width: 110,
            },
            {
                headerName: "Edit/View",
                field: "editOrView",
                cellClass: ["center-column", "table-column", "pointer"],
                width: 120,
                suppressContextMenu: true,
                cellRenderer: function(params) {
                    return '<span><img src="../../images/editviewicon.svg" alt="edit-view-icon"></span>';
                },
            },
        ];
        const cookies = new CookieHandler().getCookies();
        this.customerId = cookies.customerId;
        this.customerName = cookies.customerName;
        this.addChangeQuarterEvent = this.addChangeQuarterEvent.bind(this);
        this.initializeQuarterTabs = this.initializeQuarterTabs.bind(this);
        this.init();
    }

    /**
     * Adds main js components and sends api request for both the tables data
     */
    init() {
        console.log(new CookieHandler().getCookies());
        new CompanyHeader();
        new NavBar(false, false);
        document.getElementById("company-name-banner").innerText =
            this.customerName + ",";

        const urlStem =
            app.data.config.apiUrl + "customer/" + this.customerId + "/upcoming-";
        const upcomingShipmentsGet = axios.get(`${urlStem}shipments`);
        const renewalDatesGet = axios.get(`${urlStem}renewals`);
        axios
            .all([upcomingShipmentsGet, renewalDatesGet])
            .then(
                axios.spread((...responses) => {
                    const upcomingShipments = responses[0].data;
                    if (upcomingShipments.length === 0) {
                        const noRows = document.getElementById("nothing-to-show");
                        noRows.style.display = "block";
                        new Table([], this.columnDefsShipmentsTable, noRows).createTable();
                    }
                    const shipmentsExtracted = {};
                    const firstQuarter = ["january", "february", "march"];
                    const secondQuarter = ["april", "may", "june"];
                    const thirdQuarter = ["july", "august", "september"];
                    const extractShipment = (period, shipment) => {
                        if (shipmentsExtracted[period]) {
                            shipmentsExtracted[period] = [
                                ...shipmentsExtracted[period],
                                shipment,
                            ];
                        } else {
                            shipmentsExtracted[period] = [shipment];
                        }
                    };
                    for (const shipment of upcomingShipments) {
                        const { month, year } = shipment;
                        if (firstQuarter.includes(month.toLowerCase())) {
                            extractShipment(`1 ${year}`, shipment);
                        } else if (secondQuarter.includes(month.toLowerCase())) {
                            extractShipment(`2 ${year}`, shipment);
                        } else if (thirdQuarter.includes(month.toLowerCase())) {
                            extractShipment(`3 ${year}`, shipment);
                        } else {
                            extractShipment(`4 ${year}`, shipment);
                        }
                    }

                    const upcomingShipmentsTabs = document.getElementById(
                        "quarter-selector-container"
                    );
                    const upcomingShipmentsContainer = document.getElementById(
                        "upcoming-shipments-container"
                    );
                    const upcomingShipmentsIds = [];
                    const createTableDiv = function(periodAndYear, counter) {
                        const splitName = periodAndYear.split(" ");
                        const quarter = parseInt(splitName[0]);
                        const year = parseInt(splitName[1]);
                        const id = `${year}-quarter${quarter}`;
                        const upcomingShipmentsTabId = `${id}-tab`;
                        const upcomingShipmentTableId = `upcoming-shipments-${id}`;
                        if (counter == 0) {
                            upcomingShipmentsTabs.innerHTML += `
                        <div id="${upcomingShipmentsTabId}" class="selected-quarter"></div>
                    `;
                            upcomingShipmentsContainer.innerHTML += `
                        <div id="${upcomingShipmentTableId}" class="upcoming-shipments-grid tables"></div>
                    `;
                        } else {
                            upcomingShipmentsTabs.innerHTML += `
                        <div id="${upcomingShipmentsTabId}"></div>
                    `;
                            upcomingShipmentsContainer.innerHTML += `
                        <div id="${upcomingShipmentTableId}" class="upcoming-shipments-grid tables" style="display: none;"></div>
                    `;
                        }
                        upcomingShipmentsIds.push({
                            tabId: upcomingShipmentsTabId,
                            tableId: upcomingShipmentTableId,
                            quarter: quarter,
                            year: year,
                        });
                    };
                    let counter = 0;
                    for (const shipments in shipmentsExtracted) {
                        createTableDiv(shipments, counter);
                        counter += 1;
                    }

                    const renewalDates = responses[1].data;
                    let address2Exists = false;
                    const rowDataRenewalDates = [];
                    for (let i = 0; i < renewalDates.length; ++i) {
                        if (i < 6) {
                            let {
                                locationId,
                                name,
                                address1,
                                address2,
                                attention,
                                city,
                                endDate,
                                state,
                                zip,
                            } = renewalDates[i];
                            const date = new Date(endDate);
                            if (address2) {
                                //address 2 isn't blank/undefined
                                address2 = address2 + ",";
                                address2Exists = true;
                            } else {
                                address2 = "";
                            }
                            rowDataRenewalDates.push({
                                addrID: locationId,
                                invoiceNumber: 831779,
                                companyName: name,
                                address1: address1,
                                address2: address2,
                                attentionPerson: attention,
                                city: city,
                                state: state,
                                zip: zip,
                                shipToAddress: `${name}, ${attention}, ${address1}, ${address2} ${city}, ${state}, ${zip}`,
                                expirationDate: `${
                  date.getMonth() + 1
                }/${date.getDate()}/${date.getFullYear()}`,
                            });
                        } else {
                            break;
                        }
                    }
                    this.createTables(
                        rowDataRenewalDates,
                        address2Exists,
                        shipmentsExtracted,
                        upcomingShipmentsIds
                    );
                })
            )
            .catch((errors) => {
                console.log(errors);
            });

        const _this = this;
        document
            .getElementById("renew-locations-button")
            .addEventListener("click", function() {
                const { api: gridApi } = _this.renewalDatesTable.getGridOptions();
                const selectedRows = gridApi.getSelectedRows();
                const renewRequests = [];
                for (const { addrID }
                    of selectedRows) {
                    renewRequests.push({
                        id: addrID,
                    });
                }
                if (renewRequests.length > 0) {
                    axios
                        .post(
                            app.data.config.apiUrl +
                            "customer/" +
                            _this.customerId +
                            "/locations/renew",
                            renewRequests
                        )
                        .then((res) => {
                            window.location = window.location.origin + "/RenewalConfirmation";
                        })
                        .catch((err) => {
                            console.log(err);
                        });
                }
            });
    };

    /**
     * Adds the text and events to the tabs for users to
     * click to see certain quarters
     *
     * @param {Array} quarterTabs - array of all the elements representing
     * quarters for the user to click and see
     * @return {void}
     */
    initializeQuarterTabs(quarterTabs){
        const quarterTabsElements = this.setQuarterTabs(quarterTabs);
        for (let i = 0; i < quarterTabsElements.length; i++) {
            this.addChangeQuarterEvent(quarterTabsElements[i], quarterTabsElements);
        }
    };

    /**
     * Adds the click event that makes the tabs styling change,
     * removes the selected styling from the previously selected
     * tab and creates a new table for the quarter
     *
     * @param {Object} element - an element retrieved from document.getElementById
     * @param {Array} quarterTabs - array of all the elements representing
     * quarters for the user to click and see
     * @return {void}
     */
    addChangeQuarterEvent({ tabElement }, quarterTabs){
        // const shipmentTable = this.shipmentTableElements
        tabElement.addEventListener("click", function() {
            // only activate if the clicked class isn't currently selected
            if (!tabElement.classList.contains("selected-quarter")) {
                for (let i = 0; i < quarterTabs.length; i++) {
                    const otherTabElement = quarterTabs[i].tabElement;
                    const { tableElement } = quarterTabs[i];
                    if (otherTabElement.classList.contains("selected-quarter")) {
                        otherTabElement.classList.remove("selected-quarter");
                        tableElement.style.display = "none";
                    } else if (otherTabElement == tabElement) {
                        otherTabElement.classList.add("selected-quarter");
                        tableElement.style.display = "block";
                    }
                }
            }
        });
    };

    /**
     * Initalizes and renders the tables
     * @param {array} rowDataRenewalDates - the data for the renewal
     * dates table
     * @param {boolean} address2Exists - whether or not there is a
     * non blank address 2
     * @param {array} shipmentsExtracted - the upcoming shipments divided by quarter
     * @param {array} upcomingShipmentsIds - the ids for each quarter table
     */
    createTables(
        rowDataRenewalDates,
        address2Exists,
        shipmentsExtracted,
        upcomingShipmentsIds
    ) {
        let counter = 0;
        for (const shipment in shipmentsExtracted) {
            new Table(
                shipmentsExtracted[shipment],
                this.columnDefsShipmentsTable,
                document.getElementById(upcomingShipmentsIds[counter].tableId)
            ).createTable();

            counter += 1;
        }

        const optionToAddRenewal = {
            onCellClicked: (info) => {
                const { colId } = info.column;
                const { addrID: locId } = info.data;
                if (colId === "editOrView") {
                    axios
                        .get(
                            app.data.config.apiUrl +
                            "customer/" +
                            this.customerId +
                            "/locations/" +
                            locId
                        )
                        .then((res) => {
                            window.localStorage.setItem(
                                "locationData",
                                JSON.stringify(res.data)
                            );
                            window.location = `https://${window.location.host}/EditOrder`;
                        })
                        .catch((err) => {
                            console.log(err);
                        });
                } else if (colId === "inactivate") {
                    axios
                        .post(
                            app.data.config.apiUrl +
                            "customer/" +
                            this.customerId +
                            "/locations/" +
                            locId +
                            "/inactivate", {}
                        )
                        .then((res) => {
                            this.rowData = this.rowData.filter(function({ addrID }) {
                                return addrID !== locId;
                            });
                            this.fillTable();
                        })
                        .catch((err) => {
                            console.log(err);
                        });
                }
            },
            rowSelection: "multiple",
        };

        this.renewalDatesTable = new Table(
            rowDataRenewalDates,
            this.columnDefsRenewalDates,
            document.getElementById("approaching-renewal-dates-grid"),
            optionToAddRenewal
        );
        this.renewalDatesTable.createTable();
        this.initializeQuarterTabs(upcomingShipmentsIds);
    };

    /**
     * Sets the tabs for users to click in order to see
     * upcoming shipments for the specified quarter
     * @param {array} quarterTabs - list of Ids for each quarter table
     */
    setQuarterTabs (quarterTabs) {
        const quarterTabElements = [];
        for (const { tableId, tabId, quarter, year }
            of quarterTabs) {
            let tabName = "";
            if (quarter === 1) {
                tabName = `1<sup>st</sup>&nbsp;Quarter - ${year}`;
            } else if (quarter === 2) {
                tabName = `2<sup>nd</sup>&nbsp;Quarter - ${year}`;
            } else if (quarter === 3) {
                tabName = `3<sup>rd</sup>&nbsp;Quarter - ${year}`;
            } else {
                tabName = `4<sup>th</sup>&nbsp;Quarter - ${year}`;
            }
            document.getElementById(tabId).innerHTML = tabName;
            quarterTabElements.push({
                tabElement: document.getElementById(tabId),
                tableElement: document.getElementById(tableId),
            });
        }
        return quarterTabElements;
    };
}