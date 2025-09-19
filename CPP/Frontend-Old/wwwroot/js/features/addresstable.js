/**
 * Table for address data
 * @extends Table
 */
class AddressTable extends Table {
  /**
   * initializes the member variables and displays
   * loading message on the table
   * @param {[]} columnDefs - list of column objects
   * @param {{}} gridDiv - Element for the div that will have the table
   * @param {[]} optionToAdd - List of options to add for the tables grid options
   */
  constructor(columnDefs, gridDiv, optionToAdd = {}) {
    super([], columnDefs, gridDiv);
    const defaultCols = [
      {
        headerName: "Location ID",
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
        width: 650,
      },
    ];
    this.columnDefs = defaultCols.concat(columnDefs);
    this.gridOptions = {
      masterDetail: true,
      defaultColDef: { sortable: true, filter: true, resizable: true },
      columnDefs: this.columnDefs,
      rowData: [],
      enableCellTextSelection: true,
      rowClass: "table-cell",
      rowHeight: 40,
      suppressContextMenu: true,
      ...optionToAdd,
    };

    this.table = new agGrid.Grid(this.gridDiv, this.gridOptions);
    this.gridOptions.api.showLoadingOverlay();
  }

  /**
   * Takes the loading sign off the table and
   * populates the table with row data
   */
  createTable = (rowData) => {
    this.gridOptions.domLayout = "autoHeight";
    this.gridOptions.api.hideOverlay();
    this.gridOptions.api.setRowData(rowData);
  };
}
