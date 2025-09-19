/** verify address page */
class VerifyAddress {
  /**
   * Initialies the information much of which is related to
   * the table
   */
  constructor() {
    this.customerId = new CookieHandler().getCookies().customerId;
    this.init();
  }

  /**
   * Adds main js components and fetches the
   * locations for address verifications
   */
  init = () => {
    new CompanyHeader();
    new NavBar(true, false, "verify-address-opt");
    this.initializeTable();
    axios
      .get(
        app.data.config.apiUrl +
          "customer/" +
          this.customerId +
          "/shipment-queue"
      )
      .then((res) => {
        const rowDataShipmentsQueue = [];
        for (const location of res.data) {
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
          rowDataShipmentsQueue.push({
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
            verify: "Verify",
          });
        }
        this.fillTable(rowDataShipmentsQueue);
        let gh = new GridHeadings(
          this.shipmentQueueTable.getGridOptions(),
          "Upcoming Shipments"
          );
        gh.setExportButton("locations-list-verify", "UpcomingShipmentLocations");
      })
      .catch((err) => {
        console.log(err);
      });
    //new GridHeadings("Shipment Queue");
  };

  /**
   * Initalizes the table first without rows
   */
  initializeTable = () => {
    const optionToAdd = {
      onCellClicked: (info) => {
        if (info.column.colId === "verify") {
          const { addrID } = info.data;
          const { colDef } = info;
          axios
            .post(
              `${app.data.config.apiUrl}customer/${this.customerId}/shipment-queue/${addrID}/verify`,
              {}
            )
            .then((res) => {
              info.node.setDataValue("verify", "VERIFIED");
            })
            .catch((err) => {
              info.node.setDataValue("verify", "ERROR");
            });
        }
      },
    };
    this.shipmentQueueTable = new AddressTable(
      [
        {
          headerName: "Verify",
          field: "verify",
          cellClass: ["pointer"],
          width: 90,
          suppressContextMenu: true,
        },
      ],
      document.getElementById("shipment-queue-grid"),
      optionToAdd
    );
  };

  /**
   * Populate row data
   */
  fillTable = (rowData) => {
    this.shipmentQueueTable.createTable(rowData);
  };
}
