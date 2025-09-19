/** Page to show all the california wage orders */
class CaliforniaWageOrders {
    constructor() {
        this.iwcOrders = [
                "Manufacturing Industry",
                "Personal Services Industry",
                "Canning, Freezing, and Preserving Industry",
                "Professional, Technical, Clerical, Mechanical and Similar Occupations",
                "Public Housekeeping Industry",
                "Laundry, Linen Supply, Dry Cleaning and Dyeing Industry",
                "Mercantile Industry",
                "Industries Handling Products After Harvest",
                "Transportation Industry",
                "Amusement and Recreation Industry",
                "Broadcasting Industry",
                "Motion Picture Industry",
                "Industries Preparing Agricultural Products for Market, on the Farm",
                "Agricultural Occupations",
                "Household Occupation",
                "Certain On-Site Occupations in the Construction, Drilling, Logging, Mining Industries",
                "Miscellaneous Employees",
        ]
        this.init();
    }

    /**
     * Initializes common js components and adds
     * all the wage order components
     */
    init = () => {
        new CompanyHeader();
        new NavBar(false, true, "california-wage-opt");
        let wageOrders = document.getElementById("iwc-wage-orders");
        for (let i=0; i<this.iwcOrders.length; i++) {
            const title = this.iwcOrders[i]
            const pdfNum = 310 + (5 * i)
            wageOrders.innerHTML += `
                <div class="wage-order-instance">
                    <div class="wage-order-name">Wage Order #${i+1}: ${title}</div>
                    <div class="download-wage-link">
                        <a href="../../images/cawageorders/FED${pdfNum}-IWC${i+1}.pdf" download>
                            DOWNLOAD
                        </a>
                    </div>
                </div>
            `
        }
    }

    /**
     * Adds callback function to the state selection box
     */
    stateSelectCallback = (stateAbbreviation) =>{
        window.location.href = '#' + stateAbbreviation + '-instance'
    }
}