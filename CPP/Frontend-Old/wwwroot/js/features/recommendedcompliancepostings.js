/** Recommended compliance postings page */
class RecommendedCompliancePostings {

    constructor() {

        const noSmokingBilingual = `
            Be sure that employees get the message with 
            a poster that says “no smoking” in three 
            different ways: English, Spanish, and the 
            international “No Smoking” sign. Many states 
            are beginning to require that employers 
            provide a smoke-free environment and also 
            post “no smoking” signs in the workplace…and 
            the number is growing every day. Whether it's 
            to reinforce a smoke free office environment 
            or to designate a no-smoking area, this No 
            Smoking PDF poster is ideal.
            `
        const noESmoking = `
            "Although many states and localities ban smoking 
            in the workplace, most do not specifically 
            address electronic cigarettes. However, even 
            in the absence of legislation prohibiting their 
            use in the workplace, employers are always free 
            to establish their own policies about if and 
            when e-cigarettes may be used.The American Lung
            Association has spoken out against e-cigarettes 
            in light of an FDA study that found toxic 
            substances in several e-cigarette brands, and 
            many employers are opting to either ban or 
            restrict their use in the workplace.

            Display our E-Cigarette PDF poster to clearly 
            state that e-cigarettes are not to be used in 
            your workplace."
            `

        const chokingPoster = `
            The Choking Safety Poster protects your employees 
            and guests against any potential accidents. 
            This PDF has a step-by-step guide on how to
            correctly perform the Heimlich Maneuver 
            on those that are choking. As well as what 
            to do in the event a victim becomes unconscious. 
            Place this PDF poster in an area frequented by 
            employees and guests to be the resource guide 
            in the event of a choking emergency.	
            `
        
        const washYourHandsPoster = `
            Proper hand-washing technique is one of the most 
            cost effective, simplest, and most effective ways 
            to prevent the spread of disease, especially in 
            restaurants, schools and healthcare settings. 
            It eliminates viruses, germs and other microbes 
            that cause illness. Display this PDF poster to 
            remind employees how to effectively wash their 
            hands to reduce the rapid spread of colds or 
            the flu which can also minimize employee sick 
            time. Post this PDF poster in employee restrooms, 
            kitchens and break rooms to illustrate the proper 
            hand-washing technique and remind workers to wash 
            their hands and wash properly. Let this PDF serve 
            as a friendly reminder that it’s important for 
            everyone to have clean hands.	
            `

        const drugFreePoster = `
            Let your applicants and employees know your 
            Drug-Free Workplace policy by posting our 
            Drug Free Poster easily visible to your 
            applicants and employees. It's the law that 
            you maintain a drug-free workplace to make sure 
            that your workplace is safe and healthy.	
            `

        const violenceFreeWorkplace = `
            Violence in the workplace is a serious safety 
            and health issue. Its most extreme form, 
            homicide, is the third-leading cause of fatal 
            occupational injury in the United States. 
            Environmental conditions associated with 
            workplace assaults have been identified and 
            control strategies implemented in a number of 
            work settings. Post the Violence Free Workplace 
            Poster to inform your employees of your 
            Zero-Tolerance towards workplace violence. Use 
            this PDF poster as a guide for your employees 
            to recognize workplace violence, control 
            workplace violence, and how it should be prevented.	
            `
        
        const eVerify = `
            E-Verify is an Internet-based system operated 
            by U.S. Citizenship and Immigration Services 
            (USCIS) in partnership with the Social Security 
            Administration (SSA). It provides an automated 
            link to federal databases to help employers 
            determine employment eligibility of new hires 
            and the validity of their Social Security numbers. Please print and post if you use E-Verify	
            `

        const info = [
            {
                title: "No E-Smoking",
                whoMustPost: noESmoking,
                productDownload: "FED3635",
            },
            {
                title: "Choking Poster",
                whoMustPost: chokingPoster,
                productDownload: "FED015",
            },
            {
                title: "Wash Your Hands Poster",
                whoMustPost: washYourHandsPoster,
                productDownload: "FED140",
            },
            {
                title: "Drug Free Poster",
                whoMustPost: drugFreePoster,
                productDownload: "FED035",
            },
            {
                title: "Violence Free Workplace",
                whoMustPost: violenceFreeWorkplace,
                productDownload: "FED130",
            },
            {
                title: "E-Verify",
                whoMustPost: eVerify,
                productDownload: "FED3565",
            },
        ]

        const noSmokingBilingualInfo = [{
            title: "No Smoking (Bilingual)",
            whoMustPost: noSmokingBilingual,
            productDownload: "FED165",
        }].concat(info)

        this.states = {
            "AL": {
                fullName: "Alabama",
                info: noSmokingBilingualInfo,
            },
            "AK": {
                fullName: "Alaska",
                info: noSmokingBilingualInfo,
            },
            "AZ": {
                fullName: "Arizona",
                info: [{
                    title: "Arizona No Smoking",
                    whoMustPost: `
                        Since May 1, 2007, Arizona has had 
                        a Smoke-Free Arizona initiative in 
                        place that helps to ensure that workers 
                        do not smoke while at work. Smokers are 
                        prohibited from smoking indoors while 
                        at work, but they may be able to smoke 
                        in designated smoking areas outside of 
                        the workplace. Employers should help 
                        their employees comply with the initiative 
                        by posting no smoking signs throughout 
                        the workplace in areas where employees 
                        can view the posters, such as an employee 
                        break room or in the restrooms. These 
                        no smoking signs are written in both 
                        Spanish and English and provide clear 
                        directions about not smoking indoors 
                        that employees can understand.
                    `,
                    productDownload: "FED900",
                }].concat(info),
            },
            "AR": {
                fullName: "Arkansas",
                info: noSmokingBilingualInfo,
            },
            "CA": {
                fullName: "California",
                info: [{
                    title: "California No Smoking Poster",
                    whoMustPost: `
                        Since 2004, the California Clean Indoor 
                        Air Act has prohibited employees from 
                        smoking within the workplace in order 
                        to ensure that employees are not exposed 
                        to secondhand smoke while at work. 
                        Employers should post no smoking signs 
                        throughout the workplace in order to 
                        inform employees of the laws that impact 
                        them in the workplace. These posters are 
                        available in Spanish and English and 
                        should be place in areas of the workplace 
                        that are visible to all employees, such 
                        as the employee break rooms or the restrooms.	
                    `,
                    productDownload: "FED905",
                }].concat(info),
            },
            "CO": {
                fullName: "Colorado",
                info: noSmokingBilingualInfo,
            },
            "CT": {
                fullName: "Connecticut",
                info: noSmokingBilingualInfo,
            },
            "DE": {
                fullName: "Delaware",
                info: noSmokingBilingualInfo,
            },
            "DC": {
                fullName: "District of Columbia",
                info: noSmokingBilingualInfo,
            },
            "FL": {
                fullName: "Florida",
                info: noSmokingBilingualInfo,
            },
            "GA": {
                fullName: "Georgia",
                info: [{
                    title: "Georgia No Smoking (Bilingual)",
                    whoMustPost: `
                        Employers can help to ensure that 
                        employees comply with the Georgia 
                        Smokefree Air Act of 2005 by posting 
                        no smoking signs throughout the 
                        workplace in an area that is visible 
                        to all employees, such as an employee 
                        break room. These posters are available 
                        in both Spanish and English. The Georgia 
                        Smokefree Air Act of 2005 is in place in 
                        order to create a smokefree environment 
                        for workers across the state of Georgia.
                        The Act prohibits employees from 
                        smoking within the workplace. However, 
                        they may be able to smoke in areas 
                        outside of the workplace as long as 
                        those areas are designated for smoking 
                        and are away from windows and doors.	
                    `,
                    productDownload: "FED910",
                }].concat(info),
            },
            "HI": {
                fullName: "Hawaii",
                info: noSmokingBilingualInfo,
            },
            "ID": {
                fullName: "Idaho",
                info: noSmokingBilingualInfo,
            },
            "IL": {
                fullName: "Illinois",
                info: [{
                    title: "Illinois No Smoking",
                    whoMustPost: `
                        The Illinois Clean Indoor Air Act replaced 
                        the Smoke-Free Illinois Act on January 1, 
                        2008 and is in place in order to prohibit 
                        employees from smoking within the workplace. 
                        According to the Act, employees that smoke 
                        may be able to do so in designated smoking 
                        areas outside of the place of employment 
                        as long as those areas are away from doors 
                        and windows. Employers should post no 
                        smoking signs in order to ensure that 
                        employees stay compliant with the Illinois 
                        Clean Indoor Air Act. These PDF posters 
                        are available in both Spanish and English 
                        and should be placed in areas of the 
                        workplace that are visible by all employees, 
                        such as an employee break room.	
                    `,
                    productDownload: "FED915",
                }].concat(info),
            },
            "IN": {
                fullName: "Indiana",
                info: noSmokingBilingualInfo,
            },
            "IA": {
                fullName: "Iowa",
                info: noSmokingBilingualInfo,
            },
            "KS": {
                fullName: "Kansas",
                info: [{
                    title: "Kansas No Smoking (Bilingual)",
                    whoMustPost: `
                        Keeping your workplace free from tobacco 
                        smoke is more than just good policy – it’s 
                        also the law. Effective July 1st, 2010 the 
                        Kansas Infoor Clean Air Act was put in 
                        place to prohibit smoking in most infoor 
                        locations. Failure to keep your workplace 
                        safe and smoke-free can expose you to 
                        regulatory penalties and even civil or 
                        criminal proceedings. It can also lead 
                        to staff illness, turnover, and other 
                        costs that will affect your bottom-line.	
                    `,
                    productDownload: "FED1605",
                }].concat(info),
            },
            "KY": {
                fullName: "Kentucky",
                info: noSmokingBilingualInfo,
            },
            "LA": {
                fullName: "Louisiana",
                info: [{
                    title: "Louisiana No Smoking (Bilingual)",
                    whoMustPost: `
                        The Louisiana Smoke-Free Air Act (Act No. 815)
                        as put into place on January 1, 2007 in order 
                        to prohibit smoking not only in many public 
                        places, but also in the workplace. As an 
                        employer, if you have an AR license or an 
                        AG6 license, your workplace must be smoke-free. 
                        To ensure that your employees do not smoke in 
                        the workplace, it is important to educate them 
                        about the Louisiana Smoke-Free Air Act and how 
                        it impacts them. By posting the Louisiana 
                        Smoke-Free Air Act poster in a clearly visible 
                        area of the workplace, you will be able to 
                        inform your employees of the laws that impact 
                        them on a daily basis.	
                    `,
                    productDownload: "FED920",
                }].concat(info),
            },
            "ME": {
                fullName: "Maine",
                info: noSmokingBilingualInfo,
            },
            "MD": {
                fullName: "Maryland",
                info: noSmokingBilingualInfo,
            },
            "MA": {
                fullName: "Massachusetts",
                info: [{
                    title: "Massachusetts No Smoking (Bilingual)",
                    whoMustPost: `
                        The Massachusetts Smokefree Air Law prohibits 
                        king in both public and private workplaces, 
                        including restaurants. According to the law, 
                        employees should not smoke within the 
                        workplace in order to prevent secondhand 
                        smoke to other employees and to ensure 
                        cleaner air inside. Employees may be able 
                        to smoke in designated areas outside of 
                        the workplace, as long as those areas are 
                        away from doors and windows so that smoke 
                        does not come back into the workplace. These 
                        no smoking signs, which are written in both 
                        Spanish and English, help to ensure that 
                        employees understand that they are 
                        prohibited from smoking indoors while at 
                        work and help to ensure that businesses 
                        stay compliant with the Massachusetts 
                        Smokefree Air Law.	
                    `,
                    productDownload: "FED925",
                }].concat(info),
            },
            "MI": {
                fullName: "Michigan",
                info: [{
                    title: "Michigan No Smoking (Bilingual)",
                    whoMustPost: `
                        Effective May 1, 2010, Michigan has adopted 
                        a Smoke-Free Michigan which means smoking 
                        is not allowed in a placement of employment 
                        which is defined as an enclosed indoor area 
                        that contains one or more work areas for 
                        one or more persons employed by a public 
                        or private employer. Smokers are prohibited 
                        from smoking indoors while at work, but they 
                        may be able to smoke in designated smoking 
                        areas outside of the workplace. Michigan 
                        Employers should clearly and conspicuously 
                        post “no smoking” signs at each entrance 
                        and in other areas where smoking is 
                        prohibited under the act. Obtain and 
                        post the Michigan No Smoking Poster and 
                        comply with Michigan’s Smoke-Free Air Law.	
                    `,
                    productDownload: "FED1615",
                }].concat(info),
            },
            "MN": {
                fullName: "Minnesota",
                info: [{
                    title: "Minnesota No Smoking (Bilingual)",
                    whoMustPost: `
                        Minnesota's Clean Indoor Air Act was enacted 
                        on October 1, 2007 in order to ensure that 
                        employees do not smoke in the workplace. 
                        Employers should post no smoking signs 
                        throughout the workplace in order to ensure 
                        that employees understand the regulations 
                        of the Clean Indoor Air Act. This no smoking 
                        poster is written in both Spanish and English 
                        and helps to direct employees to areas where 
                        they may be able to smoke, such as an outdoor 
                        ignated smoking area that is away from 
                        windows and doors. Employers should use the 
                        no smoking signs to stay compliant with the 
                        Clean Indoor Air Act and to ensure that 
                        employees are not exposed to secondhand smoke 
                        while at work.	
                    `,
                    productDownload: "FED930",
                }].concat(info),
            },
            "MS": {
                fullName: "Mississippi",
                info: noSmokingBilingualInfo,
            },
            "MO": {
                fullName: "Missouri",
                info: noSmokingBilingualInfo,
            },
            "MT": {
                fullName: "Montana",
                info: [{
                    title: "Montana No Smoking (Bilingual)",
                    whoMustPost: `
                        The Montana Clean Indoor Air Act has been 
                        in effect for most indoor establishments 
                        since October 1, 2005. According to the Act, 
                        employees may not smoke within the workplace. 
                        However, many businesses have designated 
                        outdoor smoking areas that are away from 
                        doors and windows where employees may smoke. 
                        In order to ensure that your business is 
                        compliant with the Montana Clean Indoor 
                        Air Act, it is important that you notify 
                        employees that they are prohibited from 
                        smoking within the workplace. These bilingual 
                        posters will alert employees that they are 
                        prohibited from smoking within the workplace 
                        and will help your business stay compliant 
                        with the latest laws that impact you.
                    `,
                    productDownload: "FED935",
                }].concat(info),
            },
            "NE": {
                fullName: "Nebraska",
                info: [{
                    title: "Nebraska No Smoking (Bilingual)",
                    whoMustPost: `
                        Many employees in the state of Nebraska 
                        are prohibited by their employers from 
                        smoking within the workplace while at work. 
                        The Nebraska Clean Indoor Air Act, which 
                        became effective on June 1, 2009, will 
                        prohibits smoking in all places of work 
                        throughout the state of Nebraska. However, 
                        employees may still be able to smoke 
                        outdoors while at work, as long as they 
                        smoke in a designated smoking area that 
                        is away from doors and windows. In order 
                        to ensure that your employees understand 
                        that they are prohibited from smoking inside 
                        the workplace, it is important to post no 
                        smoking signs in clearly visible places at 
                        work, such as an employee break room and 
                        hallway.
                    `,
                    productDownload: "FED940",
                }].concat(info),
            },
            "NV": {
                fullName: "Nevada",
                info: noSmokingBilingualInfo,
            },
            "NH": {
                fullName: "New Hampshire",
                info: noSmokingBilingualInfo,
            },
            "NJ": {
                fullName: "New Jersey",
                info: [{
                    title: "New Jersey No Smoking (Bilingual)",
                    whoMustPost: `
                        The New Jersey Smoke Free Air Act has 
                        been effective since April 15, 2006. 
                        The Act prohibits employees from smoking 
                        within the workplace. However, smokers
                        may go outdoors to smoke in designated 
                        areas as long as those areas are away 
                        from doors and windows on the workplace. 
                        Employers should post no smoking information 
                        within the workplace in an area that is 
                        visible by all employees so that employees 
                        understand their rights under the New 
                        Jersey Smoke Free Air Act. This no smoking 
                        poster is written in both Spanish and 
                        English to help ensure that all employees 
                        understand that they may not smoke indoors 
                        while at work.
                    `,
                    productDownload: "FED945",
                }].concat(info),
            },
            "NM": {
                fullName: "New Mexico",
                info: noSmokingBilingualInfo,
            },
            "NY": {
                fullName: "New York",
                info: noSmokingBilingualInfo,
            },
            "NC": {
                fullName: "North Carolina",
                info: noSmokingBilingualInfo,
            },
            "ND": {
                fullName: "North Dakota",
                info: noSmokingBilingualInfo,
            },
            "OH": {
                fullName: "Ohio",
                info: noSmokingBilingualInfo,
            },
            "OK": {
                fullName: "Oklahoma",
                info: noSmokingBilingualInfo,
            },
            "OR": {
                fullName: "Oregon",
                info: [{
                    title: "Oregon No Smoking (Bilingual)",
                    whoMustPost: `
                        The Oregon Smokefree Workplace Law applies 
                        to employers across the state that operate 
                        their businesses from a workplace. The law 
                        is intended to protect employees from the 
                        damaging effects of secondhand smoke. 
                        According to the Law, employees should not 
                        smoke within an "enclosed area under the 
                        control of a public or private employer 
                        that employees frequent during the course 
                        of employment." Employers should post a no 
                        smoking sign within the workplace in order 
                        to ensure that employees are aware of their 
                        rights. This signs should be displayed in 
                        an area that is visible to all employees, 
                        such as an employee break room. However, 
                        employees may smoke outside of the workplace 
                        in designated smoking areas that are away 
                        from windows and doors.
                    `,
                    productDownload: "FED960",
                }].concat(info),
            },
            "PA": {
                fullName: "Pennsylvania",
                info: [{
                    title: "Pennsylvania No Smoking (Bilingual)",
                    whoMustPost: `
                        According to Pennsylvania state law, smokers 
                        are no longer allowed to smoke in the 
                        workplace. As of September 11, 2008, 
                        Pennsylvania employees must leave the 
                        workplace in order to smoke, making sure 
                        that if they smoke outside of the office, 
                        they are at least 15 feet away from windows 
                        and doors. Businesses or employees that 
                        break the law may have to pay a fine of up 
                        to $250 for a first offense and up to $1,000 
                        for a repeated offense. Employers must post 
                        No Smoking signs in visible areas within 
                        the workplace in order to ensure that all 
                        employees are aware that they are no longer 
                        allowed to smoke in the workplace. 
                        In addition to the No Smoking posts, 
                        employers should notify their employees of 
                        the change in law so that the employees will 
                        know that they may be fined or reprimanded 
                        if they do smoke in the workplace.	
                    `,
                    productDownload: "FED1600",
                }].concat(info),
            },
            "RI": {
                fullName: "Rhode Island",
                info: noSmokingBilingualInfo,
            },
            "SC": {
                fullName: "South Carolina",
                info: noSmokingBilingualInfo,
            },
            "SD": {
                fullName: "South Dakota",
                info: noSmokingBilingualInfo,
            },
            "TN": {
                fullName: "Tennessee",
                info: [{
                    title: "Tennessee No Smoking (Bilingual)",
                    whoMustPost: `
                        Since October 1, 2007, most workplaces in 
                        Tennessee have been smoke free, thanks to 
                        the Tennessee Smokefree Air Act. This Act 
                        helps to ensure that the air within the 
                        workplace is free from secondhand smoke, 
                        with can be equally as damaging to one's 
                        health as first-hand smoke, according to 
                        federal studies. According to the Tennessee 
                        Smokefree Air Act, employees are prohibited 
                        from smoking within the workplace itself 
                        and from areas need doors and windows of 
                        the workplace. Instead, smokers should 
                        smoke outside of the workplace in designated 
                        smoking areas. Employers should post 
                        information about this Act in order to 
                        ensure that employees are aware of the 
                        laws that impact them on a daily basis.	
                    `,
                    productDownload: "FED965",
                }].concat(info),
            },
            "TX": {
                fullName: "Texas",
                info: noSmokingBilingualInfo,
            },
            "UT": {
                fullName: "Utah",
                info: noSmokingBilingualInfo,
            },
            "VT": {
                fullName: "Vermont",
                info: [{
                    title: "Vermont No Smoking (Bilingual)",
                    whoMustPost: `
                        Vermont has had the Clean Indoor Air Act in 
                        place since 1993. This Act helps to limit 
                        exposure to secondhand smoke by prohibiting 
                        smoking in the workplace. According to the 
                        Act, employees are not allowed to smoke 
                        within the workplace. However, they may 
                        smoke in designated smoking areas outside of 
                        the workplace as long as those areas are 
                        away from doors and windows. Ensure that 
                        your employees are aware of the Vermont 
                        Clean Indoor Air Act and how it impacts 
                        them by posting the Vermont No Smoking 
                        poster in a clearly visible area of the 
                        workplace, such as an employee break room. 
                        Employers are required to inform their 
                        employees of the laws that impact them in 
                        order to stay compliant with the laws.	
                    `,
                    productDownload: "FED970",
                }].concat(info),
            },
            "VA": {
                fullName: "Virginia",
                info: noSmokingBilingualInfo,
            },
            "WA": {
                fullName: "Washington",
                info: noSmokingBilingualInfo,
            },
            "WV": {
                fullName: "West Virginia",
                info: noSmokingBilingualInfo,
            },
            "WI": {
                fullName: "Wisconsin",
                info: noSmokingBilingualInfo,
            },
            "WY": {
                fullName: "Wyoming",
                info: noSmokingBilingualInfo,
            },
        }

        this.init();
    }

    /**
     * Adds the common js components and the all the 
     * recommended postings component
     */
    init = () => {
        new CompanyHeader();
        new NavBar(false, true, "recommended-compliance-opt");
        new StateSelector("State Specific Products", this.stateSelectCallback)
        const recommendedPostingsContainer = document.getElementById("recommended-postings");
        for (const state in this.states){
            const { fullName, info } = this.states[state];
            //used for the id of the poster, changes it to proper casing
            // example, turns "Complete Poster" into "complete-poster"
            const fullNameConverted = fullName.toLowerCase().split(" ").join("-");
            recommendedPostingsContainer.innerHTML += this.recommendedPostingsComponent(state, fullName, fullNameConverted);
            let productContainer = `<div class="product-container">`;
            for (const { title, whoMustPost, productDownload } of info){
                productContainer += `
                <div class="product-instance">
                    <div class="product-name-container">
                        <span class="product-name">Product Name</span>
                        <div>${title}</div>
                    </div>
                    
                    <div class="who-must-post-container">
                        <span>Who Must Post?</span>
                        <div>${whoMustPost}</div>
                    </div>

                    <div class="product-download-container">
                        <span>Product Download</span>
                        <div>
                            <a href="../../images/recommendedcompliancepostings/${productDownload} download">
                            (Download PDF)
                            </a>
                        </div>
                        
                        <div>
                            <a href="../../images/recommendedcompliancepostings/${productDownload}.pdf download">
                                <img src="../../images/recommendedcompliancepostings/${productDownload}.jpg">  
                            </a>
                        </div>
                    </div>
                </div>
                `
            }
            productContainer += '</div> <a class="return-to-top-link" href="#top">(back to top)</a>';
            document.getElementById(fullNameConverted + "-instance").innerHTML += productContainer;
        }
    }

    /**
     * Function for the state filter
     * @param {string} stateAbbreviation - the state's abbreviation
     */
    stateSelectCallback = (stateAbbreviation) =>{
        window.location.href = '#' + stateAbbreviation + '-poster'
    }

    /**
     * The recommended postings component
     * @param {string} abbreviated - the abbreviated state name
     * @param {string} fullName - the full name of the state
     * @param {string} fullNameConverted - The full name of state
     * converted for the ID
     * 
     */
    recommendedPostingsComponent = (abbreviated, fullName, fullNameConverted) => {
       
        return  `
            <div id="${fullNameConverted}-instance" class="recommended-postings-instance">
                <div id="${abbreviated}-poster" class="poster-container recommended-posting-state">
                    <span class="poster-name state-name">${fullName}</span>
                </div>

                
            </div>
        `
    }


}

