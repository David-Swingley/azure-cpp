/** 
 * extended by ispostercurrent and completeposterdownloads
 * hardly any changes except some navbar changes
 */
class PosterDownloads {

    constructor(navbarOpt) {
        this.navbarOpt = navbarOpt;
        this.states = {
            "AL": {
                fullName: "Alabama",
                stateRequirements: [
                    "Child Labor Law",
                    "Unemployment Compensation",
                    "Unemplyoment Compensation Fraud Notice",
                    "Workers' Compensation",
                    "Workers' Compensation Fraud Notice",
                ],
                revisionDate: "08/2016",
            },
            "AK": {
                fullName: "Alaska",
                stateRequirements: [
                    "Minimum Wage",
                    "Child Labor Poster",
                    "Emergency Information",
                    "OSHA - Health and Safety Protection",
                    "Sexual Harassment",
                    "Unemployment Insurance",
                    "Workers' Compensation Insurance",
                ],
                revisionDate: "01/2020",
            },
            "AZ": {
                fullName: "Arizona",
                stateRequirements: [
                    "Arizona Minimum Wage",
                    "Arizona No Smoking Poster",
                    "Constructive Discharge Notice",
                    "Discrimination Notice",
                    "Earned Paid Sick Time",
                    "MRSA - Methicillin-resistant Staphylococcus Aureaus Poster",
                    "OSHA - Health and Safety Protection",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                    "Work Exposure to Bodily Fluids",
                    
                ],
                revisionDate: "12/2019",
                extraDownloads: [
                    {
                        name: "City of Tucson Notice of None-Discrimination",
                        restriction: "City of Tucson Only",
                        imgNum: "2595",
                        hasHandout: true,
                    },
                    {
                        name: "City of Flagstaff Minimum Wage",
                        restriction: "City of Flagstaff Only",
                        imgNum: "3960",
                    },
                ]
            },
            "AR": {
                fullName: "Arkansas",
                stateRequirements: [
                    "Minimum Wage",
                    "Public Employees' Chemical Right-To-Know Act",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                ],
                revisionDate: "09/2019",
            },
            "CA": {
                fullName: "California",
                stateRequirements: [
                    "Access to Medical and Exposure Records",
                    "California Minimum Wage",
                    "California No Smoking Poster",
                    "CALOSHA - Health and Safety Protection",
                    "Discrimination Notice",
                    "EDD Notice to Employees",
                    "Emergency Phone Numbers",
                    "Family Care, Medical, and Pregnancy Disability Leave",
                    "Paid Sick Leave Notice",
                    "Payday Notice",
                    "Time Off To Vote Notice",
                    "Transgender Rights in the Workplace",
                    "Unemployment Insurance",
                    "Your Rights and Obligations as a Pregnant Employee",
                    "Whistleblower Protection Act",
                    "Workers' Compensation",
                ],
                revisionDate: "12/2018",
                extraDownloads: [
                    {
                        name: "San Francisco Complete Poster",
                        restriction: "City of San Francisco Only",
                        imgNum: "690",
                    },
                    {
                        name: "Formula Retail Employee Rights Ordinances",
                        restriction: "City of San Francisco Only",
                        imgNum: "3160",
                        hasHandout: true,
                    },
                    {
                        name: "San Jose Complete Poster",
                        restriction: "City of San Jose Only",
                        imgNum: "3530",
                    },
                    {
                        name: "Sunnyvale Complete Poster",
                        restriction: "City of Sunnyvale Only",
                        imgNum: "2480",
                    },
                    {
                        name: "Oakland Complete Poster",
                        restriction: "City of Oakland Only",
                        imgNum: "2495",
                    },
                    {
                        name: "Emeryville City Mandated Posters",
                        restriction: "City of Emeryville Only",
                        imgNum: "3155",
                        hasHandout: true,
                    },
                    {
                        name: "Emeryville Hospitality Poster",
                        restriction: "City of Emeryville Only",
                        imgNum: "3150",
                        hasHandout: true,
                    },
                    {
                        name: "Berkeley Minimum Wage",
                        restriction: "City of Berkeley Only",
                        imgNum: "3165",
                    },
                    {
                        name: "Cupertino Minimum Wage",
                        restriction: "City of Cupertino Only",
                        imgNum: "3935",
                    },
                    {
                        name: "Mountain View Minimum Wage ",
                        restriction: "City of Mountain View Only",
                        imgNum: "3170",
                    },
                    {
                        name: "Palo Alto Minimum Wage",
                        restriction: "City of Palo Alto Only",
                        imgNum: "3815",
                    },
                    {
                        name: "Richmond Minimum Wage",
                        restriction: "City of Richmond Only",
                        imgNum: "3820",
                    },
                    {
                        name: "El Cerrito Minimum Wage",
                        restriction: "City of El Cerrito Only",
                        imgNum: "3890",
                    },
                    {
                        name: "Santa Monica Complete Poster",
                        restriction: "City of Santa Monica Only",
                        imgNum: "3895",
                    },
                    {
                        name: "Pasadena Minimum Wage",
                        restriction: "City of Pasadena Only",
                        imgNum: "3900",
                    },
                    {
                        name: "Santa Clara Minimum Wage",
                        restriction: "City of Santa Clara Only",
                        imgNum: "3825",
                    },
                    {
                        name: "Los Angeles City Mandated Posters",
                        restriction: "City of Los Angeles Only",
                        imgNum: "3905",
                    },
                    {
                        name: "Los Angeles County Minimum Wage",
                        restriction: "County of Los Angeles Only",
                        imgNum: "3915",
                    },
                    {
                        name: "San Diego Minimum Wage",
                        restriction: "City of San Diego Only",
                        imgNum: "3920",
                    },
                    {
                        name: "San Mateo Minimum Wage",
                        restriction: "County of San Mateo Only",
                        imgNum: "3925",
                    },
                    {
                        name: "Milpitas Complete Poster",
                        restriction: "City of Milpitas Only",
                        imgNum: "3975",
                    },
                    {
                        name: "Malibu Minimum Wage",
                        restriction: "City of Malibu Only",
                        imgNum: "3995",
                    },
                    {
                        name: "San Leandro Minimum Wage",
                        restriction: "City of San Leandro Only",
                        imgNum: "1715",
                    },
                    {
                        name: "Belmont Minimum Wage",
                        restriction: "City of Belmont Only",
                        imgNum: "1725",
                    },
                    {
                        name: "Redwood Minimum Wage",
                        restriction: "City of Redwood Only",
                        imgNum: "1250",
                    },
                    {
                        name: "Los Altos Minimum Wage",
                        restriction: "City of Los Altos Only",
                        imgNum: "3985",
                    },
                    {
                        name: "Daly City Minimum Wage",
                        restriction: "Daly City Only",
                        imgNum: "1255",
                    },
                    {
                        name: "Fremont City Minimum Wage",
                        restriction: "Fremont City Only",
                        imgNum: "1265",
                    },
                    {
                        name: "Alameda City Minimum Wage",
                        restriction: "Alameda City Only",
                        imgNum: "1270",
                    },
                    {
                        name: "Sonoma City Minimum Wage",
                        restriction: "Sonoma City Only",
                        imgNum: "1290",
                    },
                    {
                        name: "South San Francisco City Minimum Wage",
                        restriction: "South San Francisco City Only",
                        imgNum: "1310",
                    },
                ]
            },
            "CO": {
                fullName: "Colorado",
                stateRequirements: [
                    "Colorado Minimum Wage",
                    "Discrimination Notice",
                    "Injury on the Job Warning",
                    "Payday Notice",
                    "Pregnancy Accommodations",
                    "Unemployment Insurance",
                ],
                revisionDate: "01/2020",
                extraDownloads: [
                    {
                        name: "Denver Anti-Discrimination",
                        restriction: "City of Denver Only",
                        imgNum: "3910",
                        hasHandout: true,
                    },
                    {
                        name: "Pregnancy Accommodations (Handout)",
                        restriction: "All Businesses in Colorado",
                        imgNum: "5000",
                    },
                ]
            },
            "CT": {
                fullName: "Connecticut",
                stateRequirements: [
                    "Connecticut Minimum Wage",
                    "Discrimination Notice",
                    "Electronic Monitoring Devices Poster",
                    "Health Insurance Poster",
                    "Paid Sick Leave Notice",
                    "Pregnancy Discrimination",
                    "Sexual Harassment",
                    "State Employee Electronic Monitoring Act",
                    "Unemployment Compensation",
                    "Workers' Compensation Act",
                ],
                revisionDate: "12/2019",
            },
            "DE": {
                fullName: "Delaware",
                stateRequirements: [
                    "Breaks",
                    "Child Labor",
                    "Discrimination Notice",
                    "Minimum Wage",
                    "Payment of Wages",
                    "Unemployment Poster",
                    "Whistleblower Protection Act",
                    "Workers' Compensation",
                ],
                revisionDate: "10/2018",
            },
            "DC": {
                fullName: "District of Columbia",
                stateRequirements: [
                    "Accrued Sick and Safe Leave Act",
                    "Breastfeeding Rights & Guidelines",
                    "DC Family and Medical Leave Act",
                    "DC Minimum Wage",
                    "Equal Employment Opportunity",
                    "Non-Discrimination in Public Accommodations",
                    "Parental Leave Act",
                    "Protecting Pregnant Workers Fairness Act",
                    "Unemployment Compensation Notice",
                    "Wage Theft Prevention Act",
                    "Workers' Compensation Notice",
                ],
                revisionDate: "01/2020",
                extraDownloads: [
                    {
                        name: "DC Notice of Hire",
                        restriction: "",
                        imgNum: "2560",
                    },
                ]
            },
            "FL": {
                fullName: "Florida",
                stateRequirements: [
                    "Anti-Fraud Notice",
                    "Child Labor Laws",
                    "Discrimination",
                    "Florida Equal Opportunity is the Law",
                    "Florida Minimum Wage",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                ],
                revisionDate: "11/2019",
                extraDownloads: [
                    {
                        name: "Miami Beach Discrimination",
                        restriction: "City of Miami Beach Only",
                        imgNum: "1720",
                    },
                    {
                        name: "St. Petersburg Wage Theft Prevention",
                        restriction: "City of St. Petersburg Only",
                        imgNum: "3990",
                    },
                ]
            },
            "GA": {
                fullName: "Georgia",
                stateRequirements: [
                    "Equal Pay for Equal Work Act",
                    "Georgia No Smoking Poster",
                    "Unemployment Insurance",
                    "Vacation Unemployment Insurance Notice",
                    "Worker's Comp. - Bill of Rights for the injured worker",
                    "Workers' Compensation Notice Part 1 - Official Notice",
                    "Workers' Compensation Notice Part 2 - Conformed Panel",
                    "Workers' Compensation Notice Part 3 - Managed Care Organization",
                ],
                revisionDate: "07/2019",
            },
            "HI": {
                fullName: "Hawaii",
                stateRequirements: [
                    "Breastfeeding in the Workplace",
                    "Discrimination Poster",
                    "Dislocated Workers / Plant Closing Notice",
                    "Hawaii Minimum Wage (includes Overtime Poster)",
                    "Military Leave Notice",
                    "Occupational Safety & Health Laws - HIOSH Notice",
                    "Payment of Wages",
                    "Unemployment Compensation",
                    "Wash Your Hands Poster",
                    "Whistleblower Protection Poster",
                    "Workers' Compensation / Disability Notice",
                ],
                revisionDate: "07/2019",
            },
            "ID": {
                fullName: "Idaho",
                stateRequirements: [
                    "Discrimination Notice",
                    "Equal Opportunity is the law",
                    "Minimum Wage",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                ],
                revisionDate: "08/2016",
            },
            "IL": {
                fullName: "Illinois",
                stateRequirements: [
                    "Day and Temporary Labor Service Act",
                    "Emergency Care/Choking Poster",
                    "Illinois Employment Laws / Minimum Wage",
                    "Illinois No Smoking Poster",
                    "ISERRA - Your Rights under the Illinois Servicemember Employment & Reemployment Rights",
                    "Pregnancy Rights in the Workplace",
                    "Right-To-Know about Toxic Substances",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                ],
                revisionDate: "01/2020",
                extraDownloads: [
                    {
                        name: "Chicago Minimum Wage",
                        restriction: "City of Chicago Only",
                        imgNum: "3145",
                        hasHandout: true,
                    },
                    {
                        name: "Cook County Earned Sick Leave",
                        restriction: "Cook County Only",
                        imgNum: "3965",
                    },
                ]
            },
            "IN": {
                fullName: "Indiana",
                stateRequirements: [
                    "Child/Teen Workers Labor Laws",
                    "Equal Opportunity is the Law - Discrimination Notice",
                    "IOSHA - Health and Safety Protection",
                    "Minimum Wage",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                ],
                revisionDate: "08/2019",
            },
            "IA": {
                fullName: "Iowa",
                stateRequirements: [
                    "Discrimination Notice",
                    "Minimum Wage Law",
                    "OSHA - Health and Safety Health Protection",
                    "Unemployment Insurance",
                ],
                revisionDate: "09/2018",
            },
            "KS": {
                fullName: "Kansas",
                stateRequirements: [
                    "Child Labor",
                    "Discrimination Notice",
                    "Fair Housing Notice",
                    "Kansas No Smoking",
                    "Non-discrimination in Public Accommodations",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                ],
                revisionDate: "08/2016",
            },
            "KY": {
                fullName: "Kentucky",
                stateRequirements: [
                    "Child Labor",
                    "Discrimination Notice - Equal Employment Opportunity",
                    "KYOSHA - Health and Safety Protection",
                    "Minimum Wage Notice",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                    "Wage Discrimination Because of Sex",
                    "Wage Regulation Poster",
                ],
                revisionDate: "06/2019",
            },
            "LA": {
                fullName: "Louisiana",
                stateRequirements: [
                    "Age Discrimination",
                    "Child Labor",
                    "Earned Income Credit",
                    "Employers Support/Guard & Reserves (National Guard)",
                    "Equal Employment Opportunity",
                    "Genetic Information/Discrimination",
                    "Independent Contractor or Employee",
                    "Louisiana No Smoking Poster",
                    "Out-Of-State Motor Vehicles",
                    "Sickle Cell Anemia Discrimination",
                    "Timely Payment of Wages",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                    "Workers' Compensation Fraud",
                ],
                revisionDate: "12/2017",
            },
            "ME": {
                fullName: "Maine",
                stateRequirements: [
                    "Child Labor Laws",
                    "Discrimination Notice",
                    "Maine Minimum Wage",
                    "Regulation of Employment",
                    "Safe Work For Computer Operators",
                    "Sexual Harassment Is Illegal",
                    "Unemployment Insurance",
                    "Video Display Terminals",
                    "Whistleblower's Protection Act",
                    "Workers' Compensation",
                ],
                revisionDate: "12/2019",
            },
            "MD": {
                fullName: "Maryland",
                stateRequirements: [
                    "Accommodation for Pregnancy Disabilities",
                    "Discrimination Notice",
                    "Earned Sick and Safe Leave",
                    "Equal Pay For Equal Work",
                    "Health Insurance Coverage",
                    "Maryland Minimum Wage and Overtime Law (Minimum Wage)",
                    "Maryland Occupational Safety and Health Act - Private Sector",
                    "Maryland Occupational Safety and Health Act - Public Sector",
                    "Notice to Tipped Employees",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                ],
                revisionDate: "11/2019",
                extraDownloads: [
                    {
                        name: "Maryland Food Allergy Awareness Poster",
                        restriction: "",
                        imgNum: "2405",
                    },
                    {
                        name: "Prince George County Minimum Wage Poster",
                        restriction: "Prince George County Only",
                        imgNum: "2470",
                    },
                    {
                        name: "Montgomery County Complete Poster",
                        restriction: "Montgomery County Only",
                        imgNum: "2475",
                    },
                    {
                        name: "Baltimore Discrimination Poster",
                        restriction: "City of Baltimore Only",
                        imgNum: "3945",
                    },
                ]
            },
            "MA": {
                fullName: "Massachusetts",
                stateRequirements: [
                    "Discrimination Notice",
                    "Earned Sick Time",
                    "Massachusetts No Smoking Poster",
                    "Massachusetts Paid Family and Medical Leave",
                    "Minimum Wage/Payment of Wages/Child Labor Law",
                    "Parental Leave Act",
                    "Sexual Harassment",
                    "Unemployment Insurance",
                    "Workers' Compensation/Industrial Accidents",
                ],
                revisionDate: "07/2019",
            },
            "MI": {
                fullName: "Michigan",
                stateRequirements: [
                    "Child Labor Laws",
                    "Discrimination Notice",
                    "Michigan Minimum Wage",
                    "MIOSHA - Safety and Health Protection on the Job",
                    "Paid Medical Leave Act",
                    "Right-to-Know Law",
                    "Unemployment Insurance",
                    "Whistleblowers Protection Act",
                    "Workers' Compensation",
                ],
                revisionDate: "02/2019",
                extraDownloads: [
                    {
                        name: "Minneapolis Sick and Safe Time",
                        restriction: "City of Minneapolis Only",
                        imgNum: "3950",
                    },
                    {
                        name: "Saint Paul Earned Sick and Safe Time",
                        restriction: "City of Saint Paul Only",
                        imgNum: "3955",
                    },
                    {
                        name: "Duluth Earned Sick Leave",
                        restriction: "Duluth City Only",
                        imgNum: "1295",
                    },
                ]
            },
            "MN": {
                fullName: "Minnesota",
                stateRequirements: [
                    "Discrimination Notice",
                    "Leave of Absence/Parental Leave Rights",
                    "Minnesota Minimum Wage",
                    "Minnesota No Smoking Poster",
                    "MNOSHA - Health and Safety Protection on the Job",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                ],
                revisionDate: "11/2019",
            },
            "MS": {
                fullName: "Mississippi",
                stateRequirements: [
                    "Discrimination Notice",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                    "Workers' Compensation Senate Bill 2576",
                ],
                revisionDate: "08/2016",
            },
            "MO": {
                fullName: "Missouri",
                stateRequirements: [
                    "Child Labor Law/Youth Employment List",
                    "Discrimination in Employment",
                    "Discrimination in Public Accommodations",
                    "Missouri Minimum Wage",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                ],
                revisionDate: "12/2019",
            },
            "MT": {
                fullName: "Montana",
                stateRequirements: [
                    "Disability Paid at Special Minimum Wage",
                    "Discrimination Notice",
                    "Montana No Smoking Poster",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                ],
                revisionDate: "11/2019",
            },
            "NE": {
                fullName: "Nebraska",
                stateRequirements: [
                    "Discrimination Notice",
                    "Nebraska Minimum Wage",
                    "Unemployment Insurance",                    
                ],
                revisionDate: "08/2016",
            },
            "NV": {
                fullName: "Nevada",
                stateRequirements: [
                    "Daily Overtime Bulletin",
                    "Minimum Wage Bulletin",
                    "Discrimination",
                    "Domestic Violence Victims Bulletin",
                    "Emergency Numbers",
                    "Equal Rights",
                    "Lie Detector Tests Act",
                    "Nevada Minimum Wage",
                    "Nursing Mother's Accommodation Act",
                    "Occupational Safety and Health Protection",
                    "Paid Leave",
                    "Pay Day Notice",
                    "Pregnant Worker's Fairness Act",
                    "Rules to be Observed by Employers",
                    "Sick Leave",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                    
                ],
                revisionDate: "11/2019",
            },
            "NH": {
                fullName: "New Hampshire",
                stateRequirements: [
                    "Criteria for Employee or Independent Contractor",
                    "Discrimination Notice",
                    "Employment Discrimination",
                    "Equal Pay Law",
                    "New Hampshire Minimum Wage",
                    "Payment of Wages - Protective Legislation Law",
                    "Right To Know",
                    "Unemployment Insurance",
                    "Vacation Shutdown",
                    "Whistleblower Protection",
                    "Workers' Compensation",
                ],
                revisionDate: "09/2019",
            },
            "NJ": {
                fullName: "New Jersey",
                stateRequirements: [
                    "Child Labor Laws",
                    "Conscientious Employee / Whistleblower Protection",
                    "Discrimination Notice In Public Accommodations",
                    "Discrimination Notice In Employment",
                    "New Jersey Gender Equity",
                    "New Jersey Family Medical Leave",
                    "New Jersey Minimum Wage",
                    "New Jersey No Smoking Poster",
                    "New Jersey SAFE Act",
                    "Payment of Wages",
                    "Reporting & Recordkeeping Requirements Notice",
                    "Unemployment Compensation",
                    "Workers' Compensation",
                ],
                revisionDate: "07/2019",
                extraDownloads: [
                    {
                        name: "New Jersey Gender Equity Notice",
                        restriction: "",
                        imgNum: "2390",
                    },
                ]
            },
            "NM": {
                fullName: "New Mexico",
                stateRequirements: [
                    "Discrimination Notice",
                    "Human Trafficking Notice",
                    "New Mexico Minimum Wage",
                    "New Mexico OSHA: Job Health and Safety Poster",
                    "Ombudsman Workers' Compensation",
                    "Unemployment Insurance",
                    "Workers' Compensation Act",
                ],
                revisionDate: "01/2020",
                extraDownloads: [
                    {
                        name: "Albuquerque Minimum Wage Poster",
                        restriction: "City of Albuquerque Only",
                        imgNum: "1995",
                    },
                    {
                        name: "Bernalillo County Minimum Wage Poster",
                        restriction: "County of Bernalillo Only",
                        imgNum: "3970",
                    },
                    {
                        name: "Las Cruces Minimum Wage",
                        restriction: "City of Las Cruces Only",
                        imgNum: "2485",
                    },
                    {
                        name: "Santa Fe Minimum Wage",
                        restriction: "City Of Santa Fe Only",
                        imgNum: "1990",
                    },
                ]
            },
            "NY": {
                fullName: "New York",
                stateRequirements: [
                    "Blood Donation Leave",
                    "Child Labor Law Summary of Work Hours",
                    "Discrimination Notice (Division of Human Rights)",
                    "Fringe Benefits Notice",
                    "Minimum Wage",
                    "New York No Smoking Poster & Clean Indoor Air Act",
                    "New York Correction Law",
                    "Right of Nursing Mother's to Express Breast Milk",
                    "Right To Know",
                    "Time Off to Vote Notice",
                    "Unemployment Insurance",
                    "Workers' Compensation & Disability Benefits Law",
                ],
                revisionDate: "01/2020",
                extraDownloads: [
                    {
                        name: "New York City Earned Sick Leave Form",
                        restriction: "City of New York Only",
                        imgNum: "3135",
                    },
                    {
                        name: "New York City Labor Law Poster",
                        restriction: "City of New York Only",
                        imgNum: "2365",
                    },
                    {
                        name: "Westchester County Labor Law Poster",
                        restriction: "City of New York Only",
                        imgNum: "1260",
                    },
                ]
            },
            "NC": {
                fullName: "North Carolina",
                stateRequirements: [
                    "Fair Classification Act",
                    "North Carolina OSHA - Safety and Health Protection",
                    "North Carolina Minimum Wage (Wage & Hour Notice) - Includes Fair Classification Act",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                ],
                revisionDate: "11/2017",
            },
            "ND": {
                fullName: "North Dakota",
                stateRequirements: [
                    "North Dakota Minimum Wage",
                    "Unemployment Insurance",
                    "Workers' Compensation (Workforce Safety and Insurance)",
                ],
                revisionDate: "08/2016",
            },
            "OH": {
                fullName: "Ohio",
                stateRequirements: [
                    "Discrimination Notice",
                    "Minor Labor Laws",
                    "Ohio Minimum Wage",
                    "Ohio No Smoking Poster",
                    "Public Employee Risk Reduction - Ohio OSHA",
                    "Self-Insured Workers' Compensation",
                    "Unemployment Insurance",
                    "Workers' Compensation / Rebuttable Insurance Notice",
                ],
                revisionDate: "11/2019",
            },
            "OK": {
                fullName: "Oklahoma",
                stateRequirements: [
                    "Child Labor Law",
                    "Discrimination Notice",
                    "Oklahoma Minimum Wage",
                    "Public Job Safety and Health Protection - OK OSHA",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                ],
                revisionDate: "01/2020",
            },
            "OR": {
                fullName: "Oregon",
                stateRequirements: [
                    "Domestic Violence Protection Law",
                    "OSHA - Health and Safety Protection",
                    "Oregon Minimum Wage Law for Agricultural Employees",
                    "Oregon Minimum Wage",
                    "Oregon Sick Time Law",
                    "Oregon No Smoking or Vaping Notice",
                    "OFLA - Oregon Family Leave Act",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                    "Workplace Meetings",
                ],
                revisionDate: "11/2019",
            },
            "PA": {
                fullName: "Pennsylvania",
                stateRequirements: [
                    "Child Labor Law & Schedule Of Minors",
                    "Discrimination Notice In Employment",
                    "Discrimination Notice In Public Accommodations",
                    "Equal Pay Law",
                    "Pennsylvania Minimum Wage",
                    "Pennsylvania No Smoking Poster",
                    "Right to Know Act",
                    "Unemployment Compensation",
                    "Workers' Compensation",
                ],
                revisionDate: "08/2016",
                extraDownloads: [
                    {
                        name: "Philadelphia Complete Poster",
                        restriction: "City of Philadelphia Only",
                        imgNum: "1260",
                    },
                ]
            },
            "PR": {
                fullName: "Puerto Rico",
                stateRequirements: [
                    "Discrimination Notice",
                    "OSHA - Health and Safety Protection",
                ],
                revisionDate: "08/2016",
            },
            "RI": {
                fullName: "Rhode Island",
                stateRequirements: [
                    "Ban The Box",
                    "Discrimination Notice",
                    "Family/Medical Leave Act",
                    "Healthy and Safe Families and Workplaces Act",
                    "Minimum Wage",
                    "No Smoking Notice",
                    "Notice of Right Regarding Pregnancy Discrimination",
                    "Prevailing Wage Rate",
                    "Right-To-Know",
                    "Sexual Harassment",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                ],
                revisionDate: "01/2019",
            },
            "SC": {
                fullName: "South Carolina",
                stateRequirements: [
                    "Discrimination Notice",
                    "Equal Opportunity is the Law",
                    "Labor Law Abstract - Payment of Wages",
                    "Right to Work",
                    "South Carolina OSHA - Health and Safety Protection on the Job",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                ],
                revisionDate: "07/2018",
            },
            "SD": {
                fullName: "South Dakota",
                stateRequirements: [
                    "Child Labor Laws",
                    "Safety Poster",
                    "Unemployment Insurance",
                    "Workplace Safety",
                ],
                revisionDate: "10/2016",
            },
            "TN": {
                fullName: "Tennessee",
                stateRequirements: [
                    "Child Labor Laws",
                    "Discrimination Notice",
                    "Pay Day/Wage Regulation Act",
                    "Right to Work",
                    "Tennessee No Smoking Poster",
                    "Tennessee OSHA - Health and Safety Protection",
                    "Unemployment Insurance",
                    "Wage Regulation Poster",
                    "Workers' Compensation Notice",
                ],
                revisionDate: "06/2018",
            },
            "TX": {
                fullName: "Texas",
                stateRequirements: [
                    "Bilingual Discrimination Notice",
                    "Child Labor Law",
                    "Notice to New Employees",
                    "Notification of the Ombudsman Program",
                    "Texas Payment Notice",
                    "Unemployment Insurance",
                    "Workers' Compensation Notice 5",
                    "Worker's Compensation Notice 6",
                    "Workers' Compensation Notice 7",
                    "Workers' Compensation Notice 9",
                    "Workers' Compensation Notice 10",
                ],
                revisionDate: "08/2018",
            },
            "UT": {
                fullName: "Utah",
                stateRequirements: [
                    "Reasonable Accommodation to Pregnant Employees",
                    "Unemployment Insurance",
                    "Utah OSHA - Health and Safety Protection",
                    "Workers' Compensation",
                ],
                revisionDate: "08/2016",
            },
            "VT": {
                fullName: "Vermont",
                stateRequirements: [
                    "Child Labor Law",
                    "Earned Sick Time Poster",
                    "Employers' Reinstatement Liability",
                    "Healthcare Whistleblower's Protection Act",
                    "No Smoking Notice",
                    "Parental and Family Leave Act",
                    "Pregnancy Accommodations",
                    "Safety Records",
                    "Sexual Harassment",
                    "Unemployment Insurance",
                    "Vermont Minimum Wage",
                    "VOSHA - Health and Safety Protection",
                    "Workers' Compensation",
                ],
                revisionDate: "11/2019",
            },
            "VI": {
                fullName: "Virgin Islands",
                stateRequirements: [
                    "Virgin Islands Minimum Wage",
                    "Workers' Compensation",                    
                ],
                revisionDate: "06/2018",
            },
            "VA": {
                fullName: "Virginia",
                stateRequirements: [
                    "Discrimination Notice",
                    "Employer Earned Income Tax Credit",
                    "Unemployment Insurance",
                    "VOSH - Job Safety and Health Protection",
                    "Virginia Earned Income Tax Credit",
                    "Workers' Compensation",
                ],
                revisionDate: "09/2019",
            },
            "WA": {
                fullName: "Washington",
                stateRequirements: [
                    "Discrimination Notice",
                    "Domestic Violence Resources",
                    "Self-Insured Workers' Compensation",
                    "Unemployment Insurance",
                    "Washington OSHA - Safety and Health Protection",
                    "Washington Summary of Workplace Rights (Your Rights as a Worker)",
                    "Workers' Compensation Notic",
                ],
                revisionDate: "01/2020",
                extraDownloads: [
                    {
                        name: "Seattle Complete Poster",
                        restriction: "City of Seattle Only",
                        imgNum: "1710",
                    },
                    {
                        name: "Spokane Paid Sick Leave",
                        restriction: "City of Spokane Only",
                        imgNum: "3930",
                    },
                    {
                        name: "Tacoma Paid Leave Ordinance",
                        restriction: "City of Tacoma Only",
                        imgNum: "3195",
                    },
                    {
                        name: "Seatac City Minimum Wage",
                        restriction: "City of Seatac Only",
                        imgNum: "1300",
                    },
                ]
            },
            "WV": {
                fullName: "West Virginia",
                stateRequirements: [
                    "Child Labor Law",
                    "Discrimination Notice - Human Rights Act",
                    "Meal Breaks",
                    "Parental Leave Act Notice",
                    "Unemployment Insurance",
                    "Wage Payment and Collection Act",
                    "West Virginia Minimum Wage",
                    "Whistleblower Protection Act",
                    "Workers' Compensation Notice",
                ],
                revisionDate: "08/2016",
            },
            "WI": {
                fullName: "Wisconsin",
                stateRequirements: [
                    "Cease of Health Care Benefits Plan",
                    "Business Closing/Mass Layoff Law",
                    "Discrimination Notice - Fair Employment Law",
                    "Employee Protections Against Use of Honesty Testing",
                    "Hours and Times of Day Minors",
                    "Hazardous Chemicals Right-To-Know",
                    "Public Employee Safety and Health",
                    "Retaliation Protection for Health Care Workers",
                    "Unemployment Insurance",
                    "Wisconsin Bone Marrow and Organ Donation Leave Act",
                    "Wisconsin Family/Medical Leave Act",
                    "Wisconsin Minimum Wage",
                ],
                revisionDate: "11/2019",
            },
            "WY": {
                fullName: "Wyoming",
                stateRequirements: [
                    "Attention Employees and Applicants",
                    "Discrimination Notice",
                    "Unemployment Insurance",
                    "Workers' Compensation",
                    "Workers' Rights",
                    "Wyoming Minimum Wage",
                    "Wyoming OSHA - Health and Safety Protection",
                ],
                revisionDate: "10/2018",
            },
        }

        this.isCurrentComponent = this.isCurrentComponent.bind(this);
    }

    /**
     * Adds main js components and adds the 
     * is poster current components
     */
    init = () => {
        new CompanyHeader();
        new NavBar(false, true, `${this.navbarOpt}-opt`);
        //new StateSelector("State Specific Fill Ins", this.stateSelectCallback);
        const { sessionStorage } = window;
        // const downloadsComponents = sessionStorage.getItem('posterDownloads');
        const isPosterCurrent = document.getElementById('is-poster-current');
        for (const stateAbbreviation in this.states) {
            const { fullName, stateRequirements, revisionDate, extraDownloads } = this.states[stateAbbreviation];
            isPosterCurrent.innerHTML += this.isCurrentComponent(stateAbbreviation, fullName, revisionDate);
            const stateRequirementsContainer = document.getElementById(stateAbbreviation + "-state-requirements");
            for (const requirement of stateRequirements) {
                stateRequirementsContainer.innerHTML += `
                    <li>• ${requirement}</li>
                `
            }
            if (extraDownloads){
                document.getElementById(`${stateAbbreviation}-extra-downloads-container`).innerHTML = `
                    <div class="extra-downloads-header open-sans-bold">${fullName} Specific Posters</div>
                    <div id="${stateAbbreviation}-extra-downloads" class="extra-downloads-container"></div>
                `
                const extraDownloadsCont = document.getElementById(stateAbbreviation + "-extra-downloads");
                let extraDownloadsSubset = this.createSubset('extra-downloads-subset');
                // extraDownloadsCont.style.marginBottom = "25px";
                for (let i = 0; i < extraDownloads.length; ++i) {
                    if (i % 11 == 0 && i > 0){
                        extraDownloadsCont.appendChild(extraDownloadsSubset);
                        extraDownloadsSubset = this.createSubset('extra-downloads-subset');
                    }
                    const { name, restriction, imgNum } = extraDownloads[i];
                    extraDownloadsSubset.innerHTML += `
                        <div class="extra-downloads-instance">
                            <div>
                                <a href="../../images/ispostercurrent/FED${imgNum}.pdf" download>
                                    ${name}
                                </a>
                            </div>
                            <div>${restriction !== "" ? `(${restriction})` : ""}</div>
                        </div>
                    `
                }
                extraDownloadsCont.appendChild(extraDownloadsSubset);
            }
        }
    }

    createSubset = (className) => {
        const subset = document.createElement("div");
        subset.className = className;
        return subset;
    }

    /**
     * Returns HTML containing the state options for the select tag
     * 
     * @param {string} stateAbbreviation - the abbreviated name for the state
     * @param {string} stateFullName - the full name for the state
     * @param {string} revisionDate - date for revision
     * @return {string} The html representing the state option for downloading
     */
    isCurrentComponent = (stateAbbreviation, stateFullName, revisionDate) => {
        return  `
        <div class="state-info-and-downloads">
            <div class="state-info-instance">
                <div id="${stateAbbreviation}-poster" class="poster-container">
                    <span class="state-name">${stateFullName}</span>
                    <img src="../../images/posters/${stateAbbreviation}50.jpg" alt="${stateFullName} Poster">
                    <div class="download-poster">
                        <span class="download-poster-header open-sans-bold">Download Poster</span>
                        <div class="poster-types">
                            <div>
                                <a href="../../images/ispostercurrent/${stateAbbreviation}50_NONNLRA.pdf" target="_blank">
                                    <div class="download-poster-link">
                                        <img src="../../images/downloadicon.svg">
                                        English - Complete Labor Law Poster
                                    </div>
                                </a>
                                <a href="../../images/ispostercurrent/${stateAbbreviation}50SP_NONNLRA.pdf" target="_blank">
                                    <div class="download-poster-link">
                                        <img src="../../images/downloadicon.svg">
                                        Spanish - Complete Labor Law Poster
                                    </div>
                                </a>
                            </div>

                            <div>
                                <a href="../../images/ispostercurrent/${stateAbbreviation}60_STATE.pdf" target="_blank">
                                    <div class="download-poster-link">
                                        <img src="../../images/downloadicon.svg">
                                        English - State Labor Law Poster
                                    </div>
                                </a>
                                <a href="../../images/ispostercurrent/${stateAbbreviation}60SP_STATE.pdf" target="_blank">
                                    <div class="download-poster-link">
                                        <img src="../../images/downloadicon.svg">
                                        Spanish - State Labor Law Poster
                                    </div>
                                </a>
                            </div>

                        </div>
                        
                    </div>
                </div>
                
                <div class="posting-requirements-containers">
                    <div class='posting-requirements-text'>
                        <span class="posting-requirements open-sans-bold">Posting Requirements</span>

                        <div class="what-poster-includes">
                            The Complete ${stateFullName} Labor Law Poster includes the following: 

                            <div class="state-requirements">
                                <span class="open-sans-bold">${stateFullName} (AL) State Posting Requirements:</span>
                                <ul id="${stateAbbreviation}-state-requirements">

                                </ul>
                            </div>

                            <div class="federal-requirements-requirements">
                                <span class="open-sans-bold">Federal Posting Requirements:</span>
                                <ul>
                                    <li>• Equal Employment Opportunity is the Law </li>
                                    <li>• Federal Minimum Wage </li>
                                    <li>• USERRA - Uniformed Services Employment and Reemployment Rights Act </li>
                                    <li>• OSHA - Job Safety & Health Protection </li>
                                    <li>• Employee Polygraph Protection Act </li>
                                    <li>• Family and Medical Leave Act</li>
                                </ul>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="revision-date-container">

                    <span class="open-sans-bold">Revision Date</span>
                    <div class="revision-date">${revisionDate}</div>
                    <div class="compliant-codes">
                        <div class="english-code">
                            <div>English:</div>
                            <img src="../../images/ispostercurrent/${stateAbbreviation}50.jpg">
                        </div>
                        ${stateAbbreviation !== "VI" ? 
                            `<div class="spanish-code">
                                <div>Spanish:</div>
                                <img src="../../images/ispostercurrent/${stateAbbreviation}50SP.jpg">
                            </div>`
                            : ``
                        }
                    </div>
                    <div class="compliant-code-text">Compliance code can be found on the bottom right corner of your poster.</div>
                </div>

            </div>

            
            
            <div id="${stateAbbreviation}-extra-downloads-container" class="extra-downloads">

            </div>
            

            <a id="return-top-is-current" class="return-to-top-link" href="#top">(back to top)</a>
        </div>
        `
    }








    // isCurrentComponent = (stateAbbreviation, stateFullName, revisionDate) => {
    //     return  `
    //     <div class="state-info-and-downloads">
    //         <div class="state-info-instance">
    //             <div id="${stateAbbreviation}-poster" class="poster-container">
    //                 <span class="state-name">${stateFullName}</span>
    //                 <img src="../../images/posters/${stateAbbreviation}50.jpg" alt="${stateFullName} Poster">
    //             </div>
                
    //             <div class="posting-requirements-containers">
    //                 <span class="posting-requirements open-sans-bold">Posting Requirements</span>

    //                 <div class="what-poster-includes">
    //                     The Complete ${stateFullName} Labor Law Poster includes the following: 

    //                     <div class="state-requirements">
    //                         <span class="open-sans-bold">${stateFullName} (AL) State Posting Requirements:</span>
    //                         <ul id="${stateAbbreviation}-state-requirements">

    //                         </ul>
    //                     </div>

    //                     <div class="federal-requirements-requirements">
    //                         <span class="open-sans-bold">Fraud Notice Federal Posting Requirements:</span>
    //                         <ul>
    //                             <li>• Equal Employment Opportunity is the Law </li>
    //                             <li>• Federal Minimum Wage </li>
    //                             <li>• USERRA - Uniformed Services Employment and Reemployment Rights Act </li>
    //                             <li>• OSHA - Job Safety & Health Protection </li>
    //                             <li>• Employee Polygraph Protection Act </li>
    //                             <li>• Family and Medical Leave Act</li>
    //                         </ul>
    //                     </div>
    //                 </div>
    //             </div>

    //             <div class="revision-date-container">

    //                 <span class="open-sans-bold">Revision Date</span>
    //                 <div class="revision-date">${revisionDate}</div>
    //                 <div class="compliant-codes">
    //                     <div class="english-code">
    //                         <div>English:</div>
    //                         <img src="../../images/ispostercurrent/${stateAbbreviation}50.jpg">
    //                     </div>
    //                     ${stateAbbreviation !== "VI" ? 
    //                     `<div class="spanish-code">
    //                         <div>Spanish:</div>
    //                         <img src="../../images/ispostercurrent/${stateAbbreviation}50SP.jpg">
    //                     </div>`
    //                     : ``
    //                     }
    //                 </div>
                    
    //             </div>

    //         </div>

    //         <div class="download-poster">

    //             <span class="download-poster-header open-sans-bold">Download Poster</span>

    //             <div class="poster-types">
    //                 <div>
    //                     <div class="download-poster-link">
    //                         <img src="../../images/downloadicon.svg">
    //                         English - Complete Labor Law Poster
    //                     </div>
    //                     <div class="download-poster-link">
    //                         <img src="../../images/downloadicon.svg">
    //                         Spanish - Complete Labor Law Poster
    //                     </div>
    //                 </div>

    //                 <div>
    //                     <div class="download-poster-link">
    //                         <img src="../../images/downloadicon.svg">
    //                         English - State Labor Law Poster
    //                     </div>
    //                     <div class="download-poster-link">
    //                         <img src="../../images/downloadicon.svg">
    //                         Spanish - State Labor Law Poster
    //                     </div>
    //                 </div>

    //             </div>
                
    //         </div>
            
    //         <div id="${stateAbbreviation}-extra-downloads-container" class="extra-downloads">

    //         </div>
            

    //         <a id="return-top-is-current" class="return-to-top-link" href="#top">(back to top)</a>
    //     </div>
    //     `
    // }
    // <a class="return-to-top-link" href="#top">(back to top)</a>
}