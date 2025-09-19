/** handles the edit location page */
class AddNewLocation extends LocationInput {
  constructor() {
    super();
    this.init = this.init.bind(this);
    this.init();
  }

  /**
   * Adds main js components and adds
   * event listeners
   */
  init = () => {
    new NavBar(false, false);
    new CompanyHeader();
    const oldLocationValues = this.getOldLocationvalues();
    oldLocationValues["desiredShipDate"] =
      oldLocationValues["desiredShipDate"] || "-";
    const { items, customerId, locationId } = oldLocationValues;
    this.setGenralLocationInfo(oldLocationValues);
    const getLocationInfo = this.getGeneralLocationInfo;
    const createPatch = this.createPatch;
    document
      .getElementById("location-input-form")
      .addEventListener("submit", (e) => {
        e.preventDefault();
        const valuesToCompare = [
          "name",
          "attention",
          "phone",
          "address1",
          "address2",
          "city",
          "state",
          "zip",
          "desiredShipDate",
          "specialInstructions",
        ];
        const newLocationValues = getLocationInfo();
        newLocationValues["invoiceNumber"] = document
          .getElementById("invoice-number")
          .value.trim();
        let patches = createPatch(
          valuesToCompare,
          oldLocationValues,
          newLocationValues
        );
        // shoudl still be in the request data
        // check if all input fields are filled
        // if (name && attentionPerson && phone && address1 &&
        //     address2 && city && state && zipcode){
        const qtyToAdd = document.getElementById("increase-quantity").value;
        if (qtyToAdd !== "-") {
          axios
            .post(`${baseURL}/add-items/${qtyToAdd}`, {})
            .then((res) => {
              console.log(res);
            })
            .catch((err) => {
              console.log(err);
            });
        }

        const baseURL = `${app.data.config.apiUrl}customer/${customerId}/locations/${locationId}`;
        console.log(`${baseURL}/edit`);
        axios
          .patch(`${baseURL}/edit`, patches)
          .then((res) => {
            window.localStorage.clear();
            //window.location = window.location.origin + "/LocationsList";
          })
          .catch((err) => {
            console.log(err);
          });
      });
    const convertedItems = items.map(function ({
      item,
      description,
      quantity,
    }) {
      return { item, description, quantity };
    });
    this.createTables(convertedItems);

    // document
    //   .getElementById("increase-poster-quantity")
    //   .addEventListener("click", function () {
    //     window.localStorage.setItem("companyName", oldLocationValues.name);
    //     window.location = `https://${window.location.host}/IncreaseQuantity`;
    //   });

    for (let i = 0; i < 50; ++i) {
      const option = `<option value=${i}>${i}</option>`;
      document.getElementById("increase-quantity").innerHTML += option;
    }
  };

  createTables = (itemsData) => {
    const columnDefs = [
      {
        headerName: "Quantity",
        field: "quantity",
        cellClass: ["table-column"],
        width: 100,
      },
      {
        headerName: "Item",
        field: "item",
        cellClass: ["table-column"],
        width: 100,
      },
      {
        headerName: "Description",
        field: "description",
        cellClass: ["table-column"],
        width: 500,
      },
    ];
    const items = new Table(
      itemsData,
      columnDefs,
      document.getElementById("items-grid")
    );
    items.createTable();
  };
}
