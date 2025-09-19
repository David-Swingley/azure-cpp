/** base table class */
class Table {
  /**
   * initalizes variables
   * @param {[]} rowData - list of all the rows
   * @param {[]} columnDefs - list of the column headers
   * @param {{}} gridDiv - element that will have table
   * @param {*} optionsToAdd - list of extra options to add
   */
  constructor(rowData, columnDefs, gridDiv, optionsToAdd = {}) {
    this.rowData = rowData;
    this.columnDefs = columnDefs;
    this.gridDiv = gridDiv;
    this.gridOptions = {
      rowClass: "table-cell",
      rowHeight: 40,
      defaultColDef: { resizable: true },
      enableCellTextSelection: true,
      suppressContextMenu: true,
      rowSelection: "single",
      ...optionsToAdd,
    };
    this.table = null;

    this.createTable = this.createTable.bind(this);
  }

  /**
   * creates the table
   */
  createTable = () => {
    this.gridOptions["rowData"] = this.rowData;
    this.gridOptions["columnDefs"] = this.columnDefs;
    this.table = new agGrid.Grid(this.gridDiv, this.gridOptions);
  };

  /**
   * Accessor for the grid options
   * @return {{}} - the tables gridApi
   */
  getGridOptions = () => {
    return this.gridOptions;
  };

  /**
   * Takes the loading sign off the table and
   * populates the table with row data
   */
  fillTable = (rowData) => {
    this.gridOptions.domLayout = "autoHeight";
    this.gridOptions.api.setRowData(rowData);
  };
}
