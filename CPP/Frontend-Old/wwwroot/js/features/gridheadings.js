/**
 * Contains headers for address grids such as the name, filter select,
 * and various buttons
 */
class GridHeadings {
  /**
   * Sets the member variables
   * @param {{}} gridFilter - grid filter api for it's associated table
   * @param {string} headerName - The title of the table
   */
  constructor(gridFilter, headerName, rowData, extraButton = "") {
    this.gridFilter = gridFilter;
    this.headerName = headerName;
    this.rowData = rowData;
    this.extraButton = extraButton;
    this.filterCategories = [
      { headerName: "Address ID", field: "addrID" },
      { headerName: "Invoice Number", field: "invoiceNumber" },
      { headerName: "Company Name", field: "companyName" },
      { headerName: "Address 1", field: "address1" },
      { headerName: "Address 2", field: "address2" },
      { headerName: "Attention Person", field: "attentionPerson" },
      { headerName: "City", field: "city" },
      { headerName: "State", field: "state" },
      { headerName: "Zipcode", field: "zip" },
      { headerName: "Ship To Address", field: "shipToAddress" },
    ];

    this.init = this.init.bind(this);
    this.headingsComponent = this.headingsComponent.bind(this);
    this.filterSelectComponent = this.filterSelectComponent.bind(this);
    this.addEventHandlers = this.addEventHandlers.bind(this);
    this.init(true);
  }

  /**
   * Creates the grid header
   */
  init = (firstTimeInit) => {
    if (firstTimeInit) {
      document.getElementById(
        "grid-headings"
      ).innerHTML = this.headingsComponent();
    } else {
      document.getElementById("quick-filter").value = "";
      document.getElementById("search-value").value = "";
      document.getElementById("categoryFilter").value = "default";
      this.gridFilter.api.setRowData(this.rowData);
      this.gridFilter.api.setQuickFilter("");
    }
    const filterElement = document.getElementById("categoryFilter");
    for (const category of this.filterCategories) {
      filterElement.innerHTML += this.filterSelectComponent(
        category.headerName,
        category.field
      );
    }
    this.addEventHandlers();
  };

  setRowDataAndFilter = (rowData, filter) => {
    this.rowData = rowData;
    this.gridFilter = filter;
    this.init(false);
  };

  runSearch = () => {
    const exactOptions = ["addrID", "invoiceNumber", "zip"];
    const containsOptions = [
      "companyName",
      "address1",
      "address2",
      "attentionPerson",
      "city",
      "shipToAddress",
    ];
    const { value: filterChoice } = document.getElementById("categoryFilter");
    const { value: searchValue } = document.getElementById("search-value");
    let filteredRows = [];
    if (exactOptions.includes(filterChoice)) {
      const searchValueInt = parseInt(searchValue, 10);
      filteredRows = this.rowData.filter((row) => {
        return parseInt(row[filterChoice], 10) === searchValueInt;
      });
    } else if (containsOptions.includes(filterChoice)) {
      const value = searchValue.toLowerCase().trim();
      filteredRows = this.rowData.filter((row) => {
        const choice = row[filterChoice].toLowerCase();
        return choice.includes(value);
      });
    } else if (filterChoice === "state") {
      const states = {
        AL: "Alabama",
        AK: "Alaska",
        AS: "American Samoa",
        AZ: "Arizona",
        AR: "Arkansas",
        CA: "California",
        CO: "Colorado",
        CT: "Connecticut",
        DE: "Delaware",
        DC: "District Of Columbia",
        FM: "Federated States Of Micronesia",
        FL: "Florida",
        GA: "Georgia",
        GU: "Guam",
        HI: "Hawaii",
        ID: "Idaho",
        IL: "Illinois",
        IN: "Indiana",
        IA: "Iowa",
        KS: "Kansas",
        KY: "Kentucky",
        LA: "Louisiana",
        ME: "Maine",
        MH: "Marshall Islands",
        MD: "Maryland",
        MA: "Massachusetts",
        MI: "Michigan",
        MN: "Minnesota",
        MS: "Mississippi",
        MO: "Missouri",
        MT: "Montana",
        NE: "Nebraska",
        NV: "Nevada",
        NH: "New Hampshire",
        NJ: "New Jersey",
        NM: "New Mexico",
        NY: "New York",
        NC: "North Carolina",
        ND: "North Dakota",
        MP: "Northern Mariana Islands",
        OH: "Ohio",
        OK: "Oklahoma",
        OR: "Oregon",
        PW: "Palau",
        PA: "Pennsylvania",
        PR: "Puerto Rico",
        RI: "Rhode Island",
        SC: "South Carolina",
        SD: "South Dakota",
        TN: "Tennessee",
        TX: "Texas",
        UT: "Utah",
        VT: "Vermont",
        VI: "Virgin Islands",
        VA: "Virginia",
        WA: "Washington",
        WV: "West Virginia",
        WI: "Wisconsin",
        WY: "Wyoming",
      };
      const value = searchValue.toUpperCase().trim();
      filteredRows = this.rowData.filter((row) => {
        const choice = row[filterChoice].toUpperCase();
        return (
          choice.includes(value) || states[choice].toUpperCase().includes(value)
        );
      });
    }

    this.gridFilter.api.setRowData(filteredRows);
  };

  addEventHandlers = () => {
    // const gridFilter = this.gridFilter;
    const _this = this;
    document
      .getElementById("categoryFilter")
      .addEventListener("change", (event) => {
        document.getElementById("quick-filter").value = "";
        document.getElementById("search-value").value = "";
      });
    document
      .getElementById("search-value")
      .addEventListener("keydown", (event) => {
        if (event.keyCode === 13) {
          _this.runSearch();
        }
      });
    document
      .getElementById("quick-filter")
      .addEventListener("input", (event) => {
        _this.gridFilter.api.setQuickFilter(event.target.value);
      });

    document
      .getElementById("search-button")
      .addEventListener("click", function () {
        _this.runSearch();
      });
    document
      .getElementById("reset-button")
      .addEventListener("click", function () {
        document.getElementById("quick-filter").value = "";
        document.getElementById("search-value").value = "";
        document.getElementById("categoryFilter").value = "default";
        _this.gridFilter.api.setRowData(_this.rowData);
      });


  };


    setExportButton = (urlPath, defaultName) => {
        document
            .getElementById("export-list-button")
            .addEventListener("click", function () {
                const { customerId, companyName } = new CookieHandler().getCookies();
                const api = app.data.config.apiUrl.slice(0, -3);
                Utilities.SaveDownload(`${api}exports/` + urlPath + `/${customerId}`, defaultName + ".csv");

            });
    };

  /**
   * The component for the entire headings
   * @return {string} the heading component
   */
  headingsComponent = () => {
    return `
        <div class="grid-header">${this.headerName}</div>
        <div class="grid-options">
            <input id="quick-filter" type="text" placeholder="Quick Filter" style="margin-right: 12px;">
            <select id="categoryFilter">
                <option value="default">Filter By</option>
            </select>
            <input id="search-value" type="text" placeholder="Search">
            <div class="grid-button-container open-sans-bold">
                <div id="search-button" class="grid-button search-button">Search</div>
                <div id="reset-button" class="grid-button reset-button">Reset</div>
                <div id="export-list-button" class="grid-button export-list-button">Export List</div>
                ${this.extraButton}
            </div>
        </div>
        `;
  };

  /**
   * The component for the filtering input
   * @param {string} name - The name of the state
   * @param {string} value - the value of the state
   */
  filterSelectComponent = (name, value) => {
    return `<option value=${value}>${name}</option>`;
  };
}
