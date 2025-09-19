/**
 * Table for address data
 * @extends Table
 */
class MasterDetailTable extends Table {
  /**
   * initializes the member variables and displays
   * loading message on the table
   * @param {[]} columnDefs - list of column objects
   * @param {{}} gridDiv - Element for the div that will have the table
   * @param {[]} optionToAdd - List of options to add for the tables grid options
   */
  constructor(columnDefs, gridDiv, customerId, optionToAdd = {}) {
    super([], columnDefs, gridDiv);
    const defaultCols = [
      {
        headerName: "Location ID",
        field: "addrID",
        cellClass: ["table-column"],
        width: 120,
        cellRenderer: "agGroupCellRenderer",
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
      detailRowHeight: 150,
      suppressContextMenu: true,
      getRowHeight: function (params) {
          if (params.node && params.node.detail) {
              var offset = 20;
              var allDetailRowHeight = 3 * 28;
              return allDetailRowHeight + 32 + offset;
          }
          else {
              return 40;
          }
      },
      detailCellRendererParams: {
        detailGridOptions: {
          columnDefs: [
            {
              headerName: "Tracking No.",
              field: "trackingNumber",
              cellClass: ["replace-column"],
            },
                {
                    headerName: "Date Shipped",
                    field: "dateProcessed",
                    valueFormatter: (data) => {
                        return data.value ? (new Date(data.value)).toLocaleDateString('en-US', { year: 'numeric', month: '2-digit', day: '2-digit' }) : '';
                    },
                },
            {
              headerName: "Shipment Description",
              field: "shipmentDescription",
              width: 300,
            },
            { headerName: "Shipment Items", field: "items" },
          ],
          defaultColDef: {
            flex: 1,
            defaultColDef: { resizable: true },
          },
          onCellClicked: (info) => {
            if (info.column.colId === "trackingNumber") {
              const { trackingNumber } = info.data;
              if (trackingNumber[1] === "Z") {
                window.open(
                  `https://www.ups.com/track?loc=en_US&tracknum=${trackingNumber}&requester=UPSHome/trackdetails`,
                  "_blank"
                );
              } else {
                window.open(
                  `https://tools.usps.com/go/TrackConfirmAction.action?tRef=fullpage&tLc=1&tLabels=${trackingNumber}`,
                  "_blank"
                );
              }
            }
          },
        },
        getDetailRowData: function (params) {
          //here is where you would call the api to get the detail data
          //and then use the params.successCallback method to load the data into the detail grid
          const { addrID: locationID } = params.data;
          axios
            .get(
              app.data.config.apiUrl +
                "customer/" +
                customerId +
                "/shipment-history-details/" +
                locationID
            )
            .then((res) => {
              //console.log(res.data);
              params.successCallback(
                res.data.map(
                  ({ trackingNumber, dateProcessed, shipmentDescription }) => {
                        return { trackingNumber, dateProcessed, shipmentDescription };
                  }
                )
              );
            })
            .catch((err) => {
              console.log(err);
              params.successCallback(params.data.callRecords);
            });
          params.successCallback(params.data.callRecords);
        },
      },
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
    this.gridOptions.api.hideOverlay();
    this.gridOptions.api.setRowData(rowData);
  };
}
