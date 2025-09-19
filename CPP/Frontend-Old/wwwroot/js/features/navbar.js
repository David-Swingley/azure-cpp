/** 
 * Components representing nav bar links  
 * to various pages
 * */
class NavBar {
    /**
     * Bnds the functions and fetches the navbar container
     * @constructor
     * 
     * @param {boolean} showLocManageOptions - Whether or not the
     * location management options should be automatically showing
     * without the user hovering over it
     * @param {boolean} showCompResourcesOptions - Whether or not the 
     * compliance resources option should be highlighted by default
     * and have it's various pages shown
     * @param {boolean} optionToUnderline - If the location management
     * options are already showing, this shows which option to underline
     * without the user hovering over it
     */
    constructor(showLocManageOptions, showCompResourcesOptions, optionToUnderline=""){
        this.navBarContainer = document.getElementsByClassName("nav-bar")[0];
        this.showLocManageOptions = showLocManageOptions;
        this.showCompResourcesOptions = showCompResourcesOptions;
        this.optionToUnderline = optionToUnderline;
        this.addEventListeners = this.addEventListeners.bind(this);
        this.init = this.init.bind(this);
        this.navBarLinks = this.navBarLinks.bind(this);

        this.init();
    }

    /**
     * Checks for what should be shown and should not
     * and adds the appropriate event handlers
     */
    init() {
        if (this.showLocManageOptions){
            this.navBarContainer.innerHTML += this.navBarLinks("visible-options", "hidden-till-hover-options");
            const compResources = document.getElementById("comp-resources");
            document.getElementById("location-management").classList.add("selected-main-option");
            document.getElementById(this.optionToUnderline + "-span").classList.add("underlined");
            document.getElementById(this.optionToUnderline + "-div").classList.add("open-sans-bold");

            //when compliance resources is hovered, make location management options
            //invisible and compliance resources options visible
            compResources.addEventListener("mouseover", function(){
                const locationMan = document.getElementsByClassName("visible-options")[0];
                const compResources = document.getElementsByClassName("hidden-till-hover-options")[0];
                locationMan.classList.remove("visible-options");
                locationMan.classList.add("hidden-till-hover-options");
                compResources.classList.add("visible-options");
                compResources.classList.remove("hidden-till-hover-options");
            });
    
            //when compliance resources is unhovered, make location management options
            //visible again and compliance resources options invisible again
            compResources.addEventListener("mouseout", function(){
                const compResources = document.getElementsByClassName("visible-options")[0];
                const locationMan = document.getElementsByClassName("hidden-till-hover-options")[0];
                compResources.classList.remove("visible-options");
                compResources.classList.add("hidden-till-hover-options");
                locationMan.classList.add("visible-options");
                locationMan.classList.remove("hidden-till-hover-options");
            });
        }else if(this.showCompResourcesOptions){
            this.navBarContainer.innerHTML += this.navBarLinks("hidden-till-hover-options", "visible-options");
            const locationManagement = document.getElementById("location-management");
            document.getElementById("comp-resources").classList.add("selected-main-option");
            document.getElementById(this.optionToUnderline + "-span").classList.add("underlined");
            document.getElementById(this.optionToUnderline + "-div").classList.add("open-sans-bold");

            //when location management is hovered, make compliance resources options
            //invisible and location management options visible
            locationManagement.addEventListener("mouseover", function(){
                const compResources = document.getElementsByClassName("visible-options")[0];
                const locationMan = document.getElementsByClassName("hidden-till-hover-options")[0];
                locationMan.classList.add("visible-options");
                locationMan.classList.remove("hidden-till-hover-options");
                compResources.classList.remove("visible-options");
                compResources.classList.add("hidden-till-hover-options");
            });

            //when location management is unhovered, make location management options
            //invisible again and compliance resources options visible again
            locationManagement.addEventListener("mouseout", function(){
                const locationMan = document.getElementsByClassName("visible-options")[0];
                const compResources = document.getElementsByClassName("hidden-till-hover-options")[0];
                locationMan.classList.remove("visible-options");
                locationMan.classList.add("hidden-till-hover-options");
                compResources.classList.add("visible-options");
                compResources.classList.remove("hidden-till-hover-options");
            });

        } else {
            this.navBarContainer.innerHTML += this.navBarLinks("hidden-till-hover-options", "hidden-till-hover-options");
            const locationManagement = document.getElementById("location-management");
            const compResources = document.getElementById("comp-resources");
            locationManagement.addEventListener("mouseover", function(){
                const options = document.getElementsByClassName("hidden-till-hover-options")[0];
                options.classList.add("visible-options");
                options.classList.remove("hidden-till-hover-options");
            });
    
            locationManagement.addEventListener("mouseout", function(){
                const options = document.getElementsByClassName("visible-options")[0];
                options.classList.remove("visible-options");
                options.classList.add("hidden-till-hover-options");
            });

            compResources.addEventListener("mouseover", function(){
                const options = document.getElementsByClassName("hidden-till-hover-options")[1];
                options.classList.add("visible-options");
                options.classList.remove("hidden-till-hover-options");
            });
    
            compResources.addEventListener("mouseout", function(){
                const options = document.getElementsByClassName("visible-options")[0];
                options.classList.remove("visible-options");
                options.classList.add("hidden-till-hover-options");
            });
        }
        this.addEventListeners();
    }

    /**
     * Component for the navbar
     * @param {string} showLocManageOptionsClass - the class that controls
     * whether or not the location management options are visible by default
     * @param {string} showCompResourcesOptionsClass - the class that controls
     * whether or not the compliance resources options are visible by default
     * @return {string} the navbar links
     */
    navBarLinks(showLocManageOptionsClass, showCompResourcesOptionsClass){
        //when screen width less than 1070px, with the admin options hidden
        //the location managment options are bit too small so this is to enlarge them
        let enlargenClass = "";
        let displayClass = "";
        if (localStorage.getItem("isReportUser") == 2){
            enlargenClass = "enlarge-options";
            displayClass = "dont-display"
        }
        //NOTE div has ID to know which one to bold
        // span has ID to know which to underline
        return `
        <div id="home-option" class="home-option">Home</div>
        <div id="location-management">
            Location Management
            <div class="suboptions ${showLocManageOptionsClass}">
                <div id="locations-list-opt-div" class="${enlargenClass}">
                    <span id="locations-list-opt-span">
                        <a href="/LocationsList">View List of Locations</a>
                    </span>
                </div>
                <div id="add-new-location-opt-div" class="${displayClass}">
                    <span id="add-new-location-opt-span">
                        <a href="/AddNewLocation">Add New Locations</a>
                    </span>
                </div>
                <div id="shipment-history-opt-div" class="${displayClass}">
                    <span id="shipment-history-opt-span">
                        <a href="/ShipmentHistory">View Shipment History</a>
                    </span>
                </div>
                <div id="renewal-dates-opt-div" class="${displayClass}">
                    <span id="renewal-dates-opt-span">
                        <a href="/ApproachingRenewalDates">Upcoming Renewals</a>
                    </span>
                </div>
                <div id="verify-address-opt-div" class="${enlargenClass}">
                    <span id="verify-address-opt-span">
                        <a href="/VerifyAddress">Verify Addresses</a>
                    </span>
                </div>
                <div id="purchase-replacement-opt-div" class="${displayClass}">
                    <span id="purchase-replacement-opt-span">
                        <a href="/PurchaseReplacement">Purchase Replacement Poster(s)</a>
                    </span>
                </div>
                <div id="is-poster-current-opt-div" class="${enlargenClass}">
                    <span id="is-poster-current-opt-span">
                        <a href="/IsPosterCurrent">Is My Poster Current?</a>
                    </span>
                </div>
            </div>
        </div>
        <div id="comp-resources">
            Compliance Resources
            <div class="suboptions ${showCompResourcesOptionsClass}">
                <div id="federal-contractors-opt-div">
                    <span id="federal-contractors-opt-span">
                        <a href="/FederalContractors">Federal Contractors</a>
                    </span>
                </div>
                <div id="complete-poster-downloads-opt-div">
                    <span id="complete-poster-downloads-opt-span">
                        <a href="/CompletePosterDownloads">Complete Poster Downloads</a>
                    </span>
                </div>

                <div id="product-fill-in-opt-div">
                    <span id="product-fill-in-opt-span">
                        <a href="/ProductFillIn">Product Fill In Information</a>
                    </span>
                </div>
                <div id="compliance-notice-opt-div">
                    <span id="compliance-notice-opt-span">
                        <a href="/ComplianceNotices">Compliance Notices</a>
                    </span>
                </div>
                <div id="california-wage-opt-div">
                    <span id="california-wage-opt-span">
                        <a href="/CaliforniaWageOrders">California Wage Orders</a>
                    </span>
                </div>
                <div id="recommended-compliance-opt-div">
                    <span id="recommended-compliance-opt-span">
                        <a href="/RecommendedCompliancePostings">Recommended Compliance Postings</a>
                    </span>
                </div>
            </div>
        </div>
        <div id="contact-us-option">Contact Us</div>
        `
    }

    /**
     * Adds the event listeners that are necessary in any case
     * Deals with window width change
     */
    addEventListeners() {
        const optionsToMaybeEnlarge = [
            document.getElementById("locations-list-opt-div"),
            document.getElementById("verify-address-opt-div"),
            document.getElementById("view-downloads-opt-div"),
            document.getElementById("is-poster-current-opt-div"),
        ]
        //if the screen width greater than 1070px, the size of location managment option
        //text looks fine without the enlargement because of media queries
        window.addEventListener('resize', function(){
            if (window.screen.width > 1070){
                if(optionsToMaybeEnlarge[0].classList.contains("enlarge-options")){
                    for (element of optionsToMaybeEnlarge){
                        element.classList.remove("enlarge-options")
                    }
                }
            }
        });

        document.getElementById("home-option").addEventListener("click", function(){
            window.location.href = app.data.config.appUrl + "homepage";
        })

        document.getElementById("contact-us-option").addEventListener("click", function(){
            window.location.href = app.data.config.appUrl + "support";
        })
    }
}