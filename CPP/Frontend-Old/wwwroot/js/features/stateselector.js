/**
 * Filter for the static page with state-rekated components
 */
class StateSelector {
    /**
     * 
     * @param {string} header - header name
     * @param {*} onchangeFunction - the callback
     * to use when a state is selected
     */
    constructor(header, onchangeFunction) {
        this.header = header;
        this.onchangeFunction = onchangeFunction;
        this.init = this.init.bind(this);

        this.init();
    }

    /**
     * Adds state options to the selector
     */
    init = () =>{
        const states = {
            "AL": "Alabama",
            "AK": "Alaska",
            "AZ": "Arizona",
            "AR": "Arkansas",
            "CA": "California",
            "CO": "Colorado",
            "CT": "Connecticut",
            "DE": "Delaware",
            "DC": "D.C.",
            "FL": "Florida",
            "GA": "Georgia",
            "HI": "Hawaii",
            "ID": "Idaho",
            "IL": "Illinois",
            "IN": "Indiana",
            "IA": "Iowa",
            "KS": "Kansas",
            "KY": "Kentucky",
            "LA": "Louisiana",
            "ME": "Maine",
            "MD": "Maryland",
            "MA": "Massachusetts",
            "MI": "Michigan",
            "MN": "Minnesota",
            "MS": "Mississippi",
            "MO": "Missouri",
            "MT": "Montana",
            "NE": "Nebraska",
            "NV": "Nevada",
            "NH": "New Hampshire",
            "NJ": "New Jersey",
            "NM": "New Mexico",
            "NY": "New York",
            "NC": "North Carolina",
            "ND": "North Dakota",
            "OH": "Ohio",
            "OK": "Oklahoma",
            "OR": "Oregon",
            "PA": "Pennsylvania",
            "PR": "Puerto Rico",
            "RI": "Rhode Island",
            "SC": "South Carolina",
            "SD": "South Dakota",
            "TN": "Tennessee",
            "TX": "Texas",
            "UT": "Utah",
            "VT": "Vermont",
            "VA": "Virginia",
            "WA": "Washington",
            "WV": "West Virginia",
            "WI": "Wisconsin",
            "WY": "Wyoming"
        }
        // const stateKeys = Object.keys(states);
        document.getElementById("top").innerHTML = this.stateSelectorComponent() + document.getElementById("top").innerHTML;
        const stateSelect = document.getElementById("state-select");
        for (const stateKey in states){
            stateSelect.innerHTML += this.stateOptionComponent(stateKey, states[stateKey]);
        }
        const onchangeFunction = this.onchangeFunction;
        stateSelect.addEventListener("change", function(e){
            onchangeFunction(e.target.value);
        })
    }

    /**
     * Returns HTML containing the state options for the select tag
     * 
     * @param {string} stateAbbreviation - the abbreviated name for the state
     * @param {string} stateFullName - the full name for the state
     * @return {string} The html representing the state option for selecting
     */
    stateOptionComponent = (stateAbbreviation, stateFullName) => {
        return `
            <option value=${stateAbbreviation}>${stateFullName}</option>
        `
    }

    /**
     * The selector component for the state
     * @return {string} The state selector component
     */
    stateSelectorComponent = () =>{
        const headerClass = this.header.toLowerCase().split(" ").join("-") + "-header";
        return `
            <div class="${headerClass} state-selector-header">${this.header}</div>
            <div class="state-select-downloads state-selector">
                <select id="state-select">
                    <option value="">Select State</option>
                </select>
            </div>
            `
    }
}