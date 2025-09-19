/**
 * Federal contractors page
 */
class FederalContractors {
    constructor(){

        this.federalContractorsPosters = [
            {
                imageFile: "FED3400",
                posterName: "Federal Contractor Edition Poster",
                whoMustPost: `
                    Federal contractors and their subcontractors 
                    are required to post the notice titled 
                    Employee Rights Under The National Relations 
                    Act (NLRA). Federal contractors need to post 
                    the required employee notice and also insert 
                    provisions in their subcontracts that require 
                    their subcontractors to post the employee 
                    notice as well.
                `,
                citations: `
                    This poster includes multiple mandatory 
                    posting requirements on a single poster. 
                    For some postings, appropriate contract 
                    sanctions may be imposed for uncorrected 
                    violations.
                `,
                ourPrice: "19.95",
                urlExtension: "federal-contractors-edition-poster/",
            },
            {
                imageFile: "FED3420",
                posterName: "Complete Federal Contractors Package",
                whoMustPost: `
                    Federal contractors and subcontractors 
                    will want to evaluate their compliance 
                    requirements to ensure that all information 
                    is up-to-date. In addition to standard federal 
                    reporting requirements, additional postings 
                    are required for federal contractors and 
                    subcontractors and must be posted at each 
                    worksite. The Complete Federal Contractors 
                    Package is an all-inclusive package that 
                    includes all mandatory posting compliance 
                    for any federal contractor and subcontractor 
                    and can be used for multiple industry requirements. 
                    Purchase the Complete Federal Contractors 
                    Package and post only the posters that apply 
                    directly to your specific requirement. Compliance 
                    requirements will be included with package to 
                    explain the mandatory need 
                `,
                citations: `
                    The government's response to failure to 
                    post varies. In some cases no penalties are 
                    assessed while in other cases penalties or 
                    court cases could result. For anyone doing 
                    business with the government, we encourage 
                    contractors and subcontractors to always 
                    err on the side of over compliance so that 
                    future government contracts are in no way 
                    jeopardized to due failure to comply.
                `,
                ourPrice: "39.95",
                urlExtension: "complete-federal-contractors-package/",
            },
            {
                imageFile: "FED030",
                posterName: "Davis-Bacon Poster (Government Construction)",
                whoMustPost: `
                    Any federal contractor or subcontractor 
                    engaged in contracts that are greater than 
                    $2,000 for construction, alteration, or 
                    repair of a public building or works 
                    financed (in whole or in part) from federal 
                    funds, federal guarantee, or federal pledge 
                    are subject to the labor standards provisions 
                    listed in 29 CFR 5.1.
                `,
                citations: `
                    No citations or penalties for failure to post.
                `,
                ourPrice: "9.95",
                urlExtension: "davis-bacon-poster-government-construction/",
            },
            {
                imageFile: "fed135",
                posterName: "Walsh-Healey Public Contracts Act",
                whoMustPost: `
                    The Act requires contractors and 
                    subcontractors performing services on prime 
                    contracts of more than $2,500 to pay service 
                    employees in various classes no less than 
                    the wage rates and fringe benefits found 
                    prevailing in the locality, or the rates 
                    (including prospective increases) contained 
                    in a predecessor contractor's collective 
                    bargaining agreement.
                `,
                citations: `
                Any covered employer failing to post the 
                poster may be subject to citation and penalty.
                `,
                ourPrice: "9.95",
                urlExtension: "walsh-healey-public-contracts-act/",
            },
            {
                imageFile: "FED100",
                posterName: "Migrant and Seasonal Agricultural Worker Protection Act - Bilingual",
                whoMustPost: `
                    Each farm labor contractor, agricultural 
                    employer and agricultural association 
                    that is subject to MSPA, and that employs 
                    migrant or seasonal agricultural worker is 
                    required to post a poster explaining the 
                    rights protected under MSPA.
                `,
                citations: `
                    A civil money penalty may be assessed.	
                `,
                ourPrice: "10.95",
                urlExtension: "migrant-and-seasonal-agricultural-worker-protection-act-bilingual/",
            },
            {
                imageFile: "FED105",
                posterName: "Notice To Workers with Disabilities/Special Minimum Wage Poster",
                whoMustPost: `
                    Every employer having workers employed under 
                    special minimum wage certificates authorized 
                    by section 14(c) of the Fair Labor Standards 
                    Act.	
                `,
                citations: `
                    No citations or penalties for failure to post.	
                `,
                ourPrice: "9.95",
                urlExtension: "notice-to-workers-with-disabilities-special-minimum-wage-poster/",
            },
            {
                imageFile: "FED045",
                posterName: "Fair Housing Poster",
                whoMustPost: `
                    Any business, real estate broker, agent, 
                    salesman, or person in the business of 
                    residential real estate or related real 
                    estate transactions are required to post 
                    the Fair Housing Poster.	
                `,
                citations: `
                    Failure to post the Fair Housing Poster as 
                    required by law, might be considered as a 
                    discriminatory housing practice.	
                `,
                ourPrice: "9.95",
                urlExtension: "fair-housing-poster/",
            },
            {
                imageFile: "FED055",
                posterName: "Federal Aid Highway Project Poster",
                whoMustPost: `
                    Failure to post the Fair Housing Poster as 
                    required by law, might be considered as a 
                    discriminatory housing practice.	
                `,
                citations: `
                    Any covered employer failing to post the 
                    poster may be subject to citation and 
                    penalty. 
                `,
                ourPrice: "9.95",
                urlExtension: "federal-aid-highway-project-poster/",
            },
        ]

        this.init = this.init.bind(this);
        this.init();
    }

    /**
     * adds main js components and all the federal
     * contractors component
     */
    init = () =>{
        new CompanyHeader();
        new NavBar(false, true, "federal-contractors-opt");
        const posterContainer = document.getElementById("federal-contractors-posters");
        for (const poster of this.federalContractorsPosters){
            posterContainer.innerHTML += this.federalContractorsComponent(poster);
        }
    }

    /**
     * Federal contractors component
     * @param {string} imageFile - path to main image
     * @param {string} posterName - posters name
     * @param {string} whoMustPost - who must post description
     * @param {string} citations - citations description
     * @param {string} ourPrice - the cost
     * @param {string} urlExtension - url extension for llc order page
     * @return federal contractor component
     */
    federalContractorsComponent = ({imageFile, posterName, whoMustPost, citations, ourPrice, urlExtension}) => {
        //used for the id of the poster, changes it to proper casing
        // example, turns "Complete Poster" into "complete-poster"
        const posterNameConverted = posterName.toLowerCase().split(" ").join("-");
        return  `
            <div class="federal-contractor-instance">
                <div id="${posterNameConverted}-poster" class="poster-container">
                    <span class="poster-name">${posterName}</span>
                    <img src="../../images/federalcontractors/${imageFile}.jpg" alt="${posterName} Poster">
                    
                </div>
                
                <div class="who-must-post-container">
                    <span>Who Must Post?</span>
                    <div>
                        ${whoMustPost}
                    </div>
                </div>

                <div class="citations-container">
                    <span>Citations</span>
                    <div>
                        ${citations}
                    </div>
                </div>

                <div class="our-price-container">
                    <div class="our-price">Our Price: ${ourPrice}</div>
                    <a href="https://www.laborlawcenter.com/${urlExtension}">
                        <img src="../../images/federalcontractors/Order_Now_Btn.gif">
                    </a>
                </div>

            </div>
        `
    }
}