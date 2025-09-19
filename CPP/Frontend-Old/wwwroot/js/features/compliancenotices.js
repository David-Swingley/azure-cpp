/**
 * Page for the compliance notices
 */
class ComplianceNotices {
    constructor() {
        this.states = {
            "CA": {
                fullName: "California",
                info: [
                    {
                        notice: "Wage Theft Protection Act Form",
                        description: `
                            Effective January 1st, 2012, the 
                            California Wage Theft Protection Act 
                            requires all California employers to 
                            provide written information 
                            regarding rate of pay, designated 
                            paydays, and allowances to new 
                            employees at time of hire.
                        `,
                        download: "FED2330",
                    },
                    {
                        notice: "City of Emeryville Minimum Wageand Sick Leave Notice",
                        description: `
                            The City of Emeryville Minimum Wage and 
                            Sick Leave Notice must be given to every 
                            new hire.
                        `,
                        download: "FED3155",
                    },
                    {
                        notice: "California Time of Hire Workers' Compensation Pamphlet",
                        description: `
                            California law requires all 
                            employers to provde each new 
                            employee, either at the time 
                            of hire or by the end of their 
                            first pay period, the "Written 
                            Notice to New Employees" concerning 
                            their rights, benefits and 
                            obligations under the California 
                            workers' compensation law.
                        `,
                        download: "FED2285",
                    },
                    {
                        notice: "Earned Income Tax Notice",
                        description: `
                            Earned Income tax notice must be 
                            given to all employees with the 
                            annual wage statement and a reminder 
                            notice to all employees on wage 
                            information, workers compensation 
                            and paid sick leave acknowledgement.
                        `,
                        download: "ca_earnedincometax",
                    },
                    
                ],
            },
            "DC": {
                fullName: "District of Columbia",
                info: [
                    {
                        notice: "Pregnancy Accommodation",
                        description: `
                            Notice must be given to each woman 
                            within 10 days of her notifying 
                            employer that she is pregnant.
                        `,
                        download: "dc_pregnancy",
                    },
                    {
                        notice: "Living Wage Act",
                        description: `
                            Each recipient and subcontractor of 
                            a recipient shall provide this 
                            notice to each affiliate employee 
                            covered by this notice, and shall 
                            also post this notice in a 
                            conspicuous site in its place of 
                            business.
                        `,
                        download: "dc_livingwage",
                    },
                    {
                        notice: "Wage Theft Protection Notice",
                        description: `
                            Given to all new hires.
                        `,
                        download: "dc_wagetheft",
                    },
                ],
            },
            "IL": {
                fullName: "Illinois",
                info: [
                    {
                        notice: "Chicago Minimum Wage Notice",
                        description: `
                            Any employer located in the city of 
                            Chicago must give this notice to 
                            all employees at time of hire as 
                            part of the employment process.
                        `,
                        download: "FED3145",
                    },
                ],
            },
            "MA": {
                fullName: "Massachusetts",
                info: [
                    {
                        notice: "Earned Sick Time Notice",
                        description: `
                            Must be given to all new employees 
                            at time of hire.
                        `,
                        download: "ma_earnedsicktime",
                    },
                ],
            },
            "NV": {
                fullName: "Nevada",
                info: [
                    {
                        notice: "Nevada Pay Day Notice",
                        description: `
                            According to Nevada law Title 53, 
                            Chapter 608, all employers in the 
                            state of Nevada are required to 
                            post the Nevada Payday Notice 
                            form in at least two conspicuous 
                            areas within the workplace where 
                            all employees can have access to 
                            the notice at their convenience.
                        `,
                        download: "FED2230",
                    },
                ],
            },
            "NJ": {
                fullName: "New Jersey",
                info: [
                    {
                        notice: "Whistleblower Protection Act Notice",
                        description: `
                            It is mandatory for employers to 
                            post this poster in both English 
                            and in Spanish. An employer shall 
                            conspicuously display, and annually 
                            distribute to all employers written 
                            notices of their protections, 
                            obligations, rights, and procedures. 
                            This does not apply to any employer 
                            who has less than 10 employees.
                        `,
                        download: "FED530",
                    },
                    {
                        notice: "New Jersey Gender Equity Notice",
                        description: `
                            Employers must provide to every new 
                            hire and provide to every employee 
                            annually prior to December 31st, in 
                            both English and Spanish. Notice 
                            must be accompanied by 
                            acknowledgement to sign.
                        `,
                        download: "FED2390",
                    },
                ],
            },
            "NY": {
                fullName: "New York",
                info: [
                    {
                        notice: "Notice of Hourly Rate Employees Notice",
                        description: `
                            Notice of Hourly Rate Employees must 
                            be given to every new hire and 
                            before a change in pay rate.
                        `,
                        download: "FED2220",
                    },
                    {
                        notice: "New York City Preganacy Accommodation Poster notice",
                        description: `
                            This notice must be given to all new hires.
                        `,
                        download: "FED2365",
                    },
                    {
                        notice: "New York Paid Sick Leave Notice",
                        description: `
                            This notice must be given to all 
                            new hires. In October 2015, it will 
                            expand to employers with 15 or 
                            more employees. Businesses with 
                            less than 20 employees must provide 
                            five unpaid sick days annually.
                        `,
                        download: "FED3135",
                    },
                ],
            },
            "TX": {
                fullName: "Texas",
                info: [
                    {
                        notice: "Workers’ Compensation Notice",
                        description: `
                            The Texas Workers' Compensation 
                            notice must be given to every 
                            employee at time of hire.
                        `,
                        download: "FED2185",
                    },
                ],
            },
        }

        this.init();
    }

    /**
     * adds common js components and adds compliance
     * notices components
     */
    init = () => {
        new CompanyHeader();
        new NavBar(false, true, "compliance-notice-opt");
        new StateSelector("State Specific Compliance Notices", this.stateSelectCallback)
        const complianceNoticesContainer = document.getElementById("compliance-notices");
        for (const state in this.states){
            const { fullName, info } = this.states[state];
            const fullNameConverted = fullName.toLowerCase().split(" ").join("-");
            complianceNoticesContainer.innerHTML += this.complianceNoticesComponent(state, fullName, fullNameConverted);
            let productContainer = `<div class="compliance-notice-container">`;
            let counter = 0;
            let secondNoticeClass = ""
            for (const { notice, description, download } of info){ 
                if (counter > 0) {
                    secondNoticeClass = "compliance-notice-hide"
                }
                productContainer += `
                <div class="notice-instance">
                    <div class="notice-container">
                        <span class="${secondNoticeClass}">Notice Name</span>
                        <div>${notice}</div>
                    </div>
                    
                    <div class="description-container">
                        <span class="${secondNoticeClass}">Description</span>
                        <div>${description}</div>
                    </div>

                    <div class="product-download-container">
                        <span class="${secondNoticeClass}">Download</span>
                        <div>
                            <a href="../../images/compliancenotices/${download}.pdf" download>
                                <img src="../../images/compliancenotices/pdficon_large.gif">  
                            </a>
                        </div>
                    </div>
                </div>
                `
                counter += 1
            }
            productContainer += '</div> <a class="return-to-top-link" href="#top">(back to top)</a>';
            document.getElementById(fullNameConverted + "-instance").innerHTML += productContainer;
        }
    }

    /**
     * function for the state filter component
     */
    stateSelectCallback = (stateAbbreviation) =>{
        window.location.href = '#' + stateAbbreviation + '-instance'
    }

    /**
     * the component for each compliance notice
     * @return {string} - the compliance notice component
     */
    complianceNoticesComponent = (abbreviated, fullName, fullNameConverted) => {
        //used for the id of the poster, changes it to proper casing
        // example, turns "Complete Poster" into "complete-poster"
        return  `
            <div id="${fullNameConverted}-instance" class="compliance-notice-instance">
                <div id="${abbreviated}-poster" class="poster-container compliance-notice-state">
                    <span class="poster-name state-name">${fullName} Notices</span>
                </div> 
            </div>
        `
    }


}

