/** Shipment history grid */
class ShipmentHistory {
  /**
   * Initialies the information much of which is related to
   * the table
   */
  constructor() {
    this.typeCols = [
      {
        headerName: "Tracking No.",
        field: "trackingNumber",
        cellClass: ["table-column"],
        width: 250
      },
      {
        headerName: "Invoice Number",
        field: "invoiceNumber",
        cellClass: ["table-column"],
        width: 150
      },
      {
        headerName: "Company Name",
        field: "companyName",
        hide: true,
        width: 0
      },
      { headerName: "Address 1", field: "address1", hide: true, width: 0 },
      { headerName: "Address 2", field: "address2", hide: true, width: 0 },
      {
        headerName: "Attention Person",
        field: "attentionPerson",
        hide: true,
        width: 0
      },
      { headerName: "City", field: "city", hide: true, width: 0 },
      { headerName: "State", field: "state", hide: true, width: 0 },
      { headerName: "Zipcode", field: "zip", hide: true, width: 0 },
      {
        headerName: "Shipped Date",
        field: "dateProcessed",
        cellClass: ["table-column"],
        width: 130
      },
      {
        headerName: "Shipment Reason",
        field: "shipmentDescription",
        cellClass: ["table-column"],
        width: 400
      }
    ];
    this.init();
  }

  init = () => {
    new NavBar(true, false, "shipment-history-opt");
    new CompanyHeader();
    const { customerId } = new CookieHandler().getCookies();
    this.initializeTable(customerId);
    const baseURL =
      app.data.config.apiUrl + "customer/" + customerId + "/shipment-history";

      let gridHeadings = {};
      let rowDataShipmentsList = [];
      let historyByTypeList = [];
    //const shipmentDataRequests = [
    //    axios.get(`${baseURL}/by-address`),
    //    axios.get(`${baseURL}/by-type`)
    //];

      let gh = gridHeadings = new GridHeadings(
          this.tableByAddress.getGridOptions(),
          "Shipment History",
          rowDataShipmentsList,
          `<div id='view-by-type' class=" open-sans-bold">View By Shipment</div>`
      );

      gh.setExportButton("shipment-history", "ShipmentHistory");

      axios.get(`${baseURL}/by-address`)
        .then(res => {
            const historyByAddress = res.data;
            for (const location of historyByAddress) {
                let {
                    locationId,
                    name,
                    address1,
                    address2,
                    attention,
                    city,
                    state,
                    zip,
                    invoiceNumber,
                } = location;
                if (address2) {
                    //address 2 isn't blank/undefined
                    address2 = address2 + ",";
                } else {
                    address2 = "";
                }
                rowDataShipmentsList.push({
                    addrID: locationId,
                    invoiceNumber: invoiceNumber,
                    companyName: name,
                    address1: address1,
                    address2: address2,
                    attentionPerson: attention,
                    city: city,
                    state: state,
                    zip: zip,
                    shipToAddress: `${name}, ${attention}, ${address1}, ${address2} ${city}, ${state}, ${zip}`,
                });
            }
            this.fillAddressTable(rowDataShipmentsList);


        })
        .catch(err => {
            console.log(err);
        });


      axios.get(`${baseURL}/by-type`)
          .then(res => {
              const historyByType = res.data;
              //console.log(responses[1].data);
             
              for (const location of historyByType) {
                  let {
                      trackingNumber,
                      invoiceNumber,
                      name,
                      attention,
                      address1,
                      address2,
                      city,
                      state,
                      zip,
                      dateProcessed,
                      shipmentDescription
                  } = location;
                  const date = new Date(dateProcessed);
                  if (address2) {
                      //address 2 isn't blank/undefined
                      address2 = address2 + ",";
                  } else {
                      address2 = "";
                  }
                  historyByTypeList.push({
                      trackingNumber,
                      invoiceNumber,
                      companyName: name,
                      address1: address1,
                      address2: address2,
                      attentionPerson: attention,
                      city: city,
                      state: state,
                      zip: zip,
                      dateProcessed: `${
                          date.getMonth() + 1
                          }/${date.getDate()}/${date.getFullYear()}`,
                      shipmentDescription
                  });
              }
              //console.log(historyByTypeList);
              this.fillTypeTable(historyByTypeList);
          })
          .catch(err => {
              console.log(err);
          });

      const element = document.getElementById("view-by-type");
      const _this = this;
      element.addEventListener("click", function (e) {
          const addressTable = document.getElementById(
              "shipment-history-grid-by-address"
          );
          const typeTable = document.getElementById(
              "shipment-history-grid-by-type"
          );
          if (element.innerText === "View By Address") {
              gridHeadings.setRowDataAndFilter(
                  rowDataShipmentsList,
                  _this.tableByAddress.getGridOptions()
              );
              addressTable.style.display = "block";
              typeTable.style.display = "none";
              element.innerText = "View By Shipment";
          } else {
              gridHeadings.setRowDataAndFilter(
                  historyByTypeList,
                  _this.tableByType.getGridOptions()
              );
              addressTable.style.display = "none";
              typeTable.style.display = "block";
              element.innerText = "View By Address";
          }
      });

  };

  /**
   * Initializes the table
   * @param {array} rowDataShipmentsList - the data for the shipments
   * list table
   * @param {integer} customerId - ID of the customer
   */
  initializeTable = (customerId) => {
    this.tableByAddress = new MasterDetailTable(
      [],
      document.getElementById("shipment-history-grid-by-address"),
      customerId
      // {func: function(){}}
      );

      this.tableByAddress

    this.tableByType = new Table(
      [],
      this.typeCols,
      document.getElementById("shipment-history-grid-by-type")
      // {func: function(){}}
    );
    this.tableByType.createTable();
  };

  fillAddressTable = (rowData) => {
    this.tableByAddress.createTable(rowData);
  };

  fillTypeTable = (rowData) => {
    this.tableByType.fillTable(rowData);
  };
}
