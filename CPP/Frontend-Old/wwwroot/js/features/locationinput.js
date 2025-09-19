/**
 * Base class for the pages that deal with location
 * input such as add new location and edit location
 */
class LocationInput {
  constructor() {
    this.optionComponent = this.optionComponent.bind(this);
    //this.getGeneralLocationInfo = this.getGeneralLocationInfo;
  }

  /**
   * retrieves location info
   * @return {{}} The location info values
   */
  getGeneralLocationInfo = () => {
    return {
      name: document.getElementById("company-to-ship").value.trim(),
      attention: document.getElementById("attention-person").value.trim(),
      phone: document.getElementById("phone").value.trim(),
      address1: document.getElementById("address-1").value.trim(),
      address2: document.getElementById("address-2").value.trim(),
      city: document.getElementById("city").value.trim(),
      state: document.getElementById("state").value.trim(),
      zipcode: document.getElementById("zipcode").value.trim(),
      desiredShipDate: document.getElementById("desired-ship-date").value,
      specialInstructions: document.getElementById("special-shipping-instructions").value,
      id: new CookieHandler().getCookies()["customerId"],
    };
  };

  setGenralLocationInfo = ({
    name,
    address1,
    address2,
    attention,
    city,
    invoiceNumber,
    state,
    phone,
    desiredShipDate,
    specialInstructions: specialInstructions,
    zip,
  }) => {
    console.log(state)
    document.getElementById("invoice-number").value = invoiceNumber || "";
    document.getElementById("company-to-ship").value = name || "";
    document.getElementById("attention-person").value = attention || "";
    document.getElementById("phone").value = phone || "";
    document.getElementById("address-1").value = address1 || "";
    document.getElementById("address-2").value = address2 || "";
    document.getElementById("city").value = city || "";
    document.getElementById("state").value = state || "";
    document.getElementById("desired-ship-date").value = desiredShipDate || '-';
    document.getElementById("zipcode").value = zip || "";
    document.getElementById("special-shipping-instructions").value =
      specialInstructions || "";
  };

  getOldLocationvalues = () => {
    console.log(JSON.parse(window.localStorage.getItem("locationData")));
    return JSON.parse(window.localStorage.getItem("locationData"));
  };

  createPatch(valuesToCompare, oldValues, currentValues) {
    const patchArray = [];
    for (const value of valuesToCompare) {
      const oldValue = oldValues[value];
      const newValue = currentValues[value];
      if (oldValue !== newValue) {
        const patchObj = {
          value: newValue,
          path: `/${value}`,
        };
        // check if old Location values is blank or undefined
        if (newValue !== "" && newValue !== undefined && oldValue !== null) {
          patchObj["op"] = "replace";
          patchArray.push(patchObj);
        } else if (
          newValue !== "" &&
          newValue !== undefined &&
          oldValue === null
        ) {
          patchObj["op"] = "add";
          patchArray.push(patchObj);
        }
      }
    }
    return patchArray;
  }

  /**
   * component for html option element
   * @param {number} value - the value of the option and
   * the value to display
   * @return {string} option for the select element
   */
  optionComponent(value) {
    return `
            <option value=${value}>${value}</option>
        `;
  }
}
