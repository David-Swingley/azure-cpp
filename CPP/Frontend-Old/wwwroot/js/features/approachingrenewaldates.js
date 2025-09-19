/** class for the homepage page */
class ApproachingRenewalDates {
  /**
   * Initializes the tables' columns
   *
   */
  constructor() {
    this.columnDefsShipmentsTable = [
      {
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

    this.columnDefsRenewalDates = [
      {
        headerName: "Renew",
        field: "renew",
        cellClass: ["center-column", "table-column", "pointer"],
        width: 90,
        suppressContextMenu: true,
        suppressCellSelection: true,
        checkboxSelection: true,
      },
      {
        headerName: "Location Id",
        field: "addrID",
        cellClass: ["table-column"],
        width: 120,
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
        cellRenderer: function (params) {
          return '<span><img src="../../images/editviewicon.svg" alt="edit-view-icon"></span>';
        },
      },
    ];
    const cookies = new CookieHandler().getCookies();
    this.customerId = cookies.customerId;
    this.customerName = cookies.customerName;
    this.init();
  }

  /**
   * Adds main js components and sends api request for both the tables data
   */
  init = () => {
    new CompanyHeader();
    new NavBar(true, false, "renewal-dates-opt");
    axios
      .get(
        app.data.config.apiUrl +
          "customer/" +
          this.customerId +
          "/upcoming-renewals"
      )
      .then((res) => {
        const renewalDates = res.data;
        const rowDataRenewalDates = [];
        for (let i = 0; i < renewalDates.length; ++i) {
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
            //address2Exists = true;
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
        }
        this.createTables(rowDataRenewalDates);
        let gh = new GridHeadings(
          this.renewalDatesTable.getGridOptions(),
          "Upcoming Renewals",
          rowDataRenewalDates,
          `<div id='renew-locations-button' class="renew-locations-button open-sans-bold">Renew My Location(s)</div>`
          );
        gh.setExportButton("locations-list-renewals", "UpcomingShipmentLocations");
        document
          .getElementById("renew-locations-button")
          .addEventListener("click", function () {
            const { api: gridApi } = _this.renewalDatesTable.getGridOptions();
            const selectedRows = gridApi.getSelectedRows();
            const renewRequests = [];
            for (const { addrID } of selectedRows) {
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
                  window.location =
                    window.location.origin + "/RenewalConfirmation";
                })
                .catch((err) => {
                  console.log(err);
                });
            }
          });

        // use/access the results
      })
      .catch((errors) => {
        console.log(errors);
      });

    const _this = this;
  };

  /**
   * Initalizes and renders the tables
   * @param {array} rowDataRenewalDates - the data for the renewal
   * dates table
   */
  createTables = (rowDataRenewalDates) => {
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
                "/inactivate",
              {}
            )
            .then((res) => {
              this.rowData = this.rowData.filter(function ({ addrID }) {
                return addrID !== locId;
              });
              this.fillTable();
            })
            .catch((err) => {
              console.log(err);
            });
        }
      },
    };

    this.renewalDatesTable = new Table(
      rowDataRenewalDates,
      this.columnDefsRenewalDates,
      document.getElementById("approaching-renewal-dates-grid"),
      optionToAddRenewal
    );
    this.renewalDatesTable.createTable();
  };
}
