/** Grid for list of locations */
class PurchaseReplacement {
  /**
   * Initializes the information much of which is related to
   * the table
   * @constructor
   * @param {*} data - Raw html of json serialized data
   */
  constructor(data) {
    this.columnDefsLocationsList = [
      {
        headerName: "Replace",
        field: "replace",
        cellClass: [
          "replace-column",
          "open-sans-bold",
          "center-column",
          "pointer",
        ],
        width: 100,
      },
    ];
    this.customerId = new CookieHandler().getCookies().customerId;

    this.init();
  }

  /**
   * Adds main js comonents and fetches the list of locations
   */
  init = () => {
    new CompanyHeader();
    new NavBar(true, false, "purchase-replacement-opt");
    this.initializeTable();
    axios
      .get(
        app.data.config.apiUrl + "customer/" + this.customerId + "/locations"
      )
      .then((res) => {
        this.rowData = [];
        for (const location of res.data) {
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
          } = location;
          const date = new Date(endDate);
          if (address2) {
            //address 2 isn't blank/undefined
            address2 = address2 + ",";
          } else {
            address2 = "";
          }
          this.rowData.push({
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
            replace: "REPLACE",
          });
        }
        this.fillTable();
        let gh = new GridHeadings(
          this.locationsListTable.getGridOptions(),
          "Purchase Replacement Posters",
          this.rowData
          );
        gh.setExportButton("locations-list-active", "Locations");
      })
      .catch((err) => {
        console.log(err);
      });
  };

  /**
   * Initalizes the table
   */
  initializeTable = () => {
    const optionToAdd = {
      onCellClicked: (info) => {
        const { colId } = info.column;
        const { addrID: locId } = info.data;
        if (colId === "replace") {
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
              window.location = `https://${window.location.host}/ReplaceOrder`;
            })
            .catch((err) => {
              console.log(err);
            });
        }
      },
    };
    this.locationsListTable = new AddressTable(
      this.columnDefsLocationsList,
      document.getElementById("purchase-replacement-grid"),
      optionToAdd
    );
  };

  /**
   * populates table data
   */
  fillTable = () => {
    this.locationsListTable.createTable(this.rowData);
  };
}
