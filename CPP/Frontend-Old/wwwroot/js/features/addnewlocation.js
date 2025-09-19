/** handles the add new location page */
class AddNewLocation extends LocationInput {
    constructor() {
        super();
        this.init = this.init.bind(this);
        this.init();
    }

    init = () => {
        new NavBar(true, false, "add-new-location-opt");
        new CompanyHeader();
        const currentYear = new Date().getFullYear();
        for (let i = 0; i < 11; i++) {
            const quantityOption = this.optionComponent(i);
            const dateOption = this.optionComponent(currentYear + i);
            document.getElementById("english-quantity").innerHTML += quantityOption;
            document.getElementById("spanish-quantity").innerHTML += quantityOption;
        }
        const englishQuantity = document.getElementById("english-quantity").value;

        const shipDateInput = document.getElementById("desired-ship-date");

        var d = new Date();
        shipDateInput.valueAsDate = new Date(d.getFullYear(), d.getMonth(), d.getDate(), 12);


        document
            .getElementById("location-input-form")
            .addEventListener("submit", (e) => {
                e.preventDefault();
                const { name, attention, phone, address1, address2, city, state, zipcode, desiredShipDate, specialInstructions, id: customerId, } = this.getGeneralLocationInfo();
                const englishQuantity = document.getElementById("english-quantity").value;
                const englishProduct = document.getElementById("english-product").value;
                const spanishQuantity = document.getElementById("spanish-quantity").value;
                const spanishProduct = document.getElementById("spanish-product").value;
                const checkIfEmpty = function () {
                    for (const argument in arguments) {
                        if (argument.trim() === "" || argument === "-")
                            return false;
                    }
                    return true;
                };
                const productAndQuantChosen = function (product, quantity) {
                    return product !== "-" && quantity !== 0;
                };
                const valuesFilled = checkIfEmpty(name, attention, phone, address1, city, state, zipcode, desiredShipDate);
                const englishOrSpanishedFilled = productAndQuantChosen(englishProduct, englishQuantity) ||
                    productAndQuantChosen(spanishProduct, spanishQuantity);

                // check if desired ship date, enlgihs proudct,
                // spanish product and special shipping instructions
                // shoudl still be in the request data
                // check if all input fields are filled

                if (valuesFilled && englishOrSpanishedFilled) {
                    axios
                        .post(app.data.config.apiUrl +
                            "customer/" +
                            customerId +
                            "/locations/add", {
                            customerId: customerId,
                            name: name,
                            attention: attention,
                            address1: address1,
                            address2: address2,
                            city: city,
                            state: state,
                            zip: zipcode,
                                phone: phone,
                                planYear: 1,
                                desiredShipDate: desiredShipDate,
                            englishQuantity: englishQuantity,
                            englishProduct: englishProduct,
                            spanishQuantity: spanishQuantity,
                            spanishProduct: spanishProduct,
                            specialInstructions: specialInstructions,
                        })
                        .then((res) => {
                            window.location = window.location.origin + "/homepage";
                        })
                        .catch((err) => {
                            console.log(err);
                        });
                }
                else {
                    document.getElementById("warning").style.display = "inline";
                }
            });
        const stateOptions = [
            `<option value="AL">AL</option>`,
            `<option value="AK">AK</option>`,
            `<option value="AZ">AZ</option>`,
            `<option value="AR">AR</option>`,
            `<option value="CA">CA</option>`,
            `<option value="CO">CO</option>`,
            `<option value="CT">CT</option>`,
            `<option value="DE">DE</option>`,
            `<option value="DC">DC</option>`,
            `<option value="FL">FL</option>`,
            `<option value="GA">GA</option>`,
            `<option value="HI">HI</option>`,
            `<option value="ID">ID</option>`,
            `<option value="IL">IL</option>`,
            `<option value="IN">IN</option>`,
            `<option value="IA">IA</option>`,
            `<option value="KS">KS</option>`,
            `<option value="KY">KY</option>`,
            `<option value="LA">LA</option>`,
            `<option value="ME">ME</option>`,
            `<option value="MD">MD</option>`,
            `<option value="MA">MA</option>`,
            `<option value="MI">MI</option>`,
            `<option value="MN">MN</option>`,
            `<option value="MS">MS</option>`,
            `<option value="MO">MO</option>`,
            `<option value="MT">MT</option>`,
            `<option value="NE">NE</option>`,
            `<option value="NV">NV</option>`,
            `<option value="NH">NH</option>`,
            `<option value="NJ">NJ</option>`,
            `<option value="NM">NM</option>`,
            `<option value="NY">NY</option>`,
            `<option value="NC">NC</option>`,
            `<option value="ND">ND</option>`,
            `<option value="OH">OH</option>`,
            `<option value="OK">OK</option>`,
            `<option value="OR">OR</option>`,
            `<option value="PA">PA</option>`,
            `<option value="RI">RI</option>`,
            `<option value="SC">SC</option>`,
            `<option value="SD">SD</option>`,
            `<option value="TN">TN</option>`,
            `<option value="TX">TX</option>`,
            `<option value="UT">UT</option>`,
            `<option value="VT">VT</option>`,
            `<option value="VA">VA</option>`,
            `<option value="WA">WA</option>`,
            `<option value="WV">WV</option>`,
            `<option value="WI">WI</option>`,
            `<option value="WY">WY</option>`,
        ];

        for (const stateOption of stateOptions) {
            document.getElementById("state").innerHTML += stateOption;
            document.getElementById("english-product").innerHTML += stateOption;
            document.getElementById("spanish-product").innerHTML += stateOption;
        }
    };
}
