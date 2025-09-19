/** handles the add new location page */
class AddNewLocation extends LocationInput {
  constructor() {
    super();
    this.optionComponent = this.optionComponent.bind(this);
    this.init = this.init.bind(this);
    this.init();
  }

  init = () => {
    new NavBar(false, false);
    new CompanyHeader();
    const oldLocationValues = this.getOldLocationvalues();
    const { items, customerId, locationId } = oldLocationValues;
    this.setGenralLocationInfo(oldLocationValues);
    const changedValues = [];
    const createPatch = this.createPatch;
    const oldShippingInstructions = document.getElementById(
      "special-shipping-instructions"
    ).value;
    document
      .getElementById("replace-order-submit")
      .addEventListener("click", function (e) {
        const newShippingInstructions = document.getElementById(
          "special-shipping-instructions"
        ).value;
        const patch = createPatch(
          ["specialInstructions"],
          { specialInstructions: oldShippingInstructions },
          { specialInstructions: newShippingInstructions }
        );
        const baseURL =
          app.data.config.apiUrl +
          "customer/" +
          customerId +
          "/locations/" +
          locationId;
        const promises = [
          axios.patch(`${baseURL}/edit`, patch),
          axios.put(`${baseURL}/replacements`, changedValues),
        ];
        axios
          .all(promises)
          .then((res) => {
            window.localStorage.clear();
            window.location = window.location.origin + "/LocationsList";
          })
          .catch((err) => {
            console.log(err);
          });
      });
    const convertedItems = items.map(function ({
      locationItemId,
      item,
      description,
      quantity,
    }) {
      return {
        locationItemId,
        item,
        description,
        quantity,
        replacementCount: 0,
      };
    });
    const columnDefs = [
      { headerName: "Item ID", field: "locationItemId", hide: true },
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
      {
        headerName: "Current Quantity",
        field: "quantity",
        cellClass: ["table-column"],
        width: 130,
      },
      {
        headerName: "# of Replacements",
        field: "replacementCount",
        cellClass: ["table-column"],
        width: 150,
        editable: true,
        onCellValueChanged: function ({ node, newValue, oldValue }) {
          const { locationItemId: itemId, quantity } = node.data;
          const newValueInt = parseInt(newValue, 10);
          if (
            Number.isNaN(newValueInt) ||
            newValue > quantity ||
            newValue < 0
          ) {
            node.data.replacementCount = oldValue;
            node.setData(node.data);
          } else {
            if (newValue != oldValue) {
              let doesntExist = true;
              for (let i = 0; i < changedValues.length; ++i) {
                if (changedValues[i].itemId === itemId) {
                  changedValues[i].replacementCount = newValueInt;
                  doesntExist = false;
                  break;
                }
              }
              if (doesntExist) {
                changedValues.push({
                  itemId,
                  quantity: newValueInt,
                });
              }
            }
          }
        },
      },
    ];
    this.createTables(convertedItems, columnDefs);
  };

  createTables = (itemsData, columnDefs) => {
    const items = new Table(
      itemsData,
      columnDefs,
      document.getElementById("items-grid")
    );
    items.createTable();
  };
}
