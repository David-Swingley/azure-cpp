using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data.Business.Customers;
using CPP.Data.Business.Locations;
using CPP.Data.Business.Logs;
using CPP.Data.Business.NetSuite;
using CPP.Data.DB.Entities;

using CsvHelper;

using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.Tasks {
    public class RenewalReminders {
        private DbContextOptions<DB.CPPContext> _options;
        private IEmailService _emailService;
        private IPDFService _pdfService;
        private CustomerRepo _customer;
        private NetSuiteMapper _netSuiteMapper;

        public RenewalReminders(
            DbContextOptions<DB.CPPContext> options, 
            IEmailService email, 
            IPDFService pdfService, 
            CustomerRepo customer,
            NetSuiteMapper netSuiteMapper
        )
        {
            _options = options;
            _emailService = email;
            _pdfService = pdfService;
            _customer = customer;
            _netSuiteMapper = netSuiteMapper;
        }

        public async Task<bool> ProcessRenewals() {

            var currentDate = DateTime.Now;

            var startDate = DateTime.Now;
            var endDate = DateTime.Now;

            //startDate = DateTime.Parse("06/01/2020");

            if (currentDate.DayOfWeek == DayOfWeek.Monday) {
                startDate = startDate.AddDays(-1);
            }
            else if (currentDate.DayOfWeek == DayOfWeek.Thursday) {
                endDate = endDate.AddDays(2);
            }
            else if (currentDate.DayOfWeek == DayOfWeek.Friday || currentDate.DayOfWeek == DayOfWeek.Saturday || currentDate.DayOfWeek == DayOfWeek.Sunday) {
                return true; //dont run on these days
            }

            var result = await Process(startDate, endDate, "upcoming");
            result = await Process(startDate, endDate, "current");
            result = await Process(startDate, endDate, "expired30");
            result = await Process(startDate, endDate, "expired45");

            result = await ProcessDNR(endDate);

            return result;
        }


        private async Task<bool> ProcessDNR(DateTime endDate) {
            using var _db = new DB.CPPContext(_options);

            var locations = await _db.Locations
                .Where(x => x.LocationType == LocationType.Physical.ToInt())
                .Where(x => x.Status == 2)
                .Where(x => x.EndDate <= endDate.AddDays(-90).Date)
                .ToListAsync();

            List<DB.Entities.Customer> customers = new List<DB.Entities.Customer>();


            if (locations.Count > 0) {
                var locationString = "";

                foreach (var loc in locations) {
                    if (!customers.Contains(loc.Customer)) {
                        customers.Add(loc.Customer);
                    }

                    locationString += loc.LocationId.ToString() + " - " + loc.Name + " <br>";

                    //loc.Status = 0;
                    loc.IsBadAddress = false;
                    loc.Status = 3; //Did Not renew
                    _db.Update(loc);
                }


                await _db.SaveChangesAsync();

                EmailMessage em = new() {
                    Type = EmailType.AdminLocationsAutoDNR,
                };

                em.Subject = "Auto DNR List";

                em.Message = "The following locations were automatically inactivated and set to Did Not Renew because their end date was more than 90 days ago<br><br>";
                em.Message += locationString;

                await _emailService.SendEmailAsync(em);
            }
            return true;
        }



        private async Task<bool> Process(DateTime startDate, DateTime endDate, string reportType) {
            using var _db = new DB.CPPContext(_options);

            var query = _db.Locations
                .Include(l => l.Customer)
                    .ThenInclude(c => c.CustomerLogins)
                .Include(l => l.LocationItems)
                .Include(l => l.AddressGroup)
                .Where(l => l.LocationType == LocationType.Physical.ToInt())
                .Where(l => l.Status == 2)
                .Where(l => l.Customer.Active && l.Customer.EmailRenewals)
                .AsQueryable();

            if(reportType == "upcoming") {
                query = query.Where(x => x.EndDate >= startDate.AddDays(30).Date && x.EndDate <= endDate.AddDays(30).Date);
            }
            else if(reportType == "current") {
                query = query.Where(x => x.EndDate >= startDate.Date && x.EndDate <= endDate.Date);
            }
            else if(reportType == "expired30") {
                query = query.Where(x => x.EndDate >= startDate.AddDays(-30).Date && x.EndDate <= endDate.AddDays(-30).Date);
            }
            else if (reportType == "expired45") {
                query = query.Where(x => x.EndDate >= startDate.AddDays(-45).Date && x.EndDate <= endDate.AddDays(-45).Date);
            }

            var locations = await query.AsNoTracking().ToListAsync();
            
            var grp = locations
                        .GroupBy(x => x.Customer.CustomerId)
                        .Select(g => new {
                                Customer = g.First().Customer,
                                Locations = g.ToList()
                            })
                        .ToList();

            foreach(var g in grp) {
                var users = g.Customer.CustomerLogins.Where(x => x.SendNotifications == true).ToList();

                var mapped = (await _netSuiteMapper.Map<NetSuiteOrderExportImport>(g.Locations)).ToList();

                using (var stream = new MemoryStream()) {
                    using (var writeFile = new StreamWriter(stream, leaveOpen: true)) {
                        var csv = new CsvWriter(writeFile, CultureInfo.InvariantCulture, true);
                        csv.Context.RegisterClassMap<NetSuiteOrderExportImportMap>();
                        csv.WriteRecords(mapped);
                    }
                    stream.Position = 0; //reset stream

                    EmailMessage em = new() {
                        Type = EmailType.AdminLocationsExpiration,
                    };
                    em.Attachments.Add(new EmailAttachment(stream.ToArray(), "ExpiringLocations.csv", "text/csv"));

                    if (reportType == "expired30" || reportType == "expired45") {
                        var expireDate = DateTime.Now.AddDays(-30);
                        var startDateTemp = startDate.AddDays(-30);
                        var endDateTemp = endDate.AddDays(-30);

                        em.Subject = "Expired Locations : " + g.Customer.Name + "-" + g.Customer.CustomerId.ToString();

                        if (reportType == "expired45") {
                            expireDate = DateTime.Now.AddDays(-45); 
                            startDateTemp = startDate.AddDays(-45);
                            endDateTemp = endDate.AddDays(-45);
                            em.Subject = "Reminder - Expired Locations : " + g.Customer.Name + "-" + g.Customer.CustomerId.ToString();
                        }

                        //try {
                        //    var quoteData = await _customer.GetInvoiceData(g.Customer.CustomerId, true, startDateTemp, endDateTemp);
                        //    var pdf = await _pdfService.GenerateInvoice("/cpp/invoice/invoice", quoteData);

                        //    em.Attachments.Add(new Attachment(new MemoryStream(pdf), "Invoice.pdf", "application/pdf"));

                        //}
                        //catch (Exception exPricing) {
                        //    _ = await SendErrorEmail(g.Customer.CustomerId, g.Customer.Name, exPricing.Message);
                        //}

                        foreach (var user in users) {
                            if (!string.IsNullOrWhiteSpace(user.Email)) {
                                em.Message += user.Email + "<br />";
                            }
                        }
                        em.Message += "<br/>";
                        em.Message = "<div>Hello " + g.Customer.Name + "<br /><br /> I am reaching out as your Compliance Protection Plan has expired as of " + expireDate.ToShortDateString() + " <br /> <br />";
                        em.Message += "If there are any changes that need to be made under your account, please update and highlight any changes on the attached spreadsheet with your current list of locations and forward back over to me.<br /> <br />";
                        em.Message += "Please feel free to give us a call at 800-745-9970 with any questions or concerns.<br /><br />Thank you,<br />  <br /> Miranda Schneider | Admin<br/><br/><br/> <img align='left' alt='OutSolve LaborLawCenter' height='49' src='https://www.complianceprotectionplan.com/images/LLC_logo.jpg' width='256' /></br></br></br><span style='color:#000000;font-family:Arial;font-size:12px;'>PO Box 103258<br />Pasadena, CA 91189-3258<br/>Phone: 800.745.9970 - Fax: 714.276.6445</span><br/><a href='https://www.laborlawcenter.com'>www.laborlawcenter.com</a><br/></div>";

                        //em.Message += "I have attached a renewal invoice to this email.  To continue your service, please return the attached invoice with payment by mailing a check, or you can fill out the credit card section on the invoice and fax it back to us at 714-276-6445, and I will have your account renewed immediately.<br /> <br />";
                        //em.Message += "If there are any changes that need to be made under your account, please update and highlight any changes on the attached spreadsheet with your current list of active locations and forward back over to me.<br /><br />Please feel free to give us a call at 800-745-9970 with any questions or concerns.<br /><br />Thank you,<br />  <br /> Miranda Schneider | Admin<br/><br/><br/> <img align='left' alt='OutSolve LaborLawCenter' height='49' src='https://www.complianceprotectionplan.com/images/LLC_logo.jpg' width='256' /></br></br></br><span style='color:#000000;font-family:Arial;font-size:12px;'>PO Box 103258<br />Pasadena, CA 91189-3258<br/>Phone: 800.745.9970 - Fax: 714.276.6445</span><br/><a href='https://www.laborlawcenter.com'>www.laborlawcenter.com</a><br/></div>";

                        await _emailService.SendEmailAsync(em);
                    }
                    else {
                        if (reportType == "current") {
                            //try {
                            //    var quoteData = await _customer.GetInvoiceData(g.Customer.CustomerId, false, startDate, endDate);
                            //    var pdf = await _pdfService.GenerateInvoice("/cpp/invoice/invoice", quoteData);

                            //    em.Attachments.Add(new Attachment(new MemoryStream(pdf), "Quote.pdf", "application/pdf"));

                            //    em.BCC = "complianceservice@laborlawcenter.com";
                            //}
                            //catch (Exception exPricing) {
                            //    _ = await SendErrorEmail(g.Customer.CustomerId, g.Customer.Name, exPricing.Message);
                            //}
                        }

                        em.Subject = "Your Compliance Account Is Up For Renewal";

                        foreach (var user in users) {
                            if (!string.IsNullOrWhiteSpace(user.Email)) {
                                em.To = user.Email;


                                em.Message = "<div>Hello " + user.Name + "<br /><br /> I am reaching out as your Compliance Protection Plan membership for the locations listed in the attached excel spreadsheet will be expiring soon. <br /> <br />";
                                em.Message += "If there are any changes that need to be made under your account, please update and highlight any changes on the attached spreadsheet with your current list of active locations and forward back over to me. Once this is complete, I would be happy to send you a quote for your renewal of service. <br /> <br />";
                                em.Message += "Please note that our Compliance Protection Plan prices have recently increased. While we make every effort to keep our customer’s costs low, significant increases in shipping and materials do mean that we have had to make pricing adjustments. We promise to continue delivering the highest quality products and services, and we thank you for your continued business.  <br /> <br />";
                                em.Message += "Please feel free to give us a call at 800-745-9970 with any questions or concerns.<br /><br />Thank you,<br />  <br /> Miranda Schneider | Admin<br/><br/><br/> <img align='left' alt='OutSolve LaborLawCenter' height='49' src='https://www.complianceprotectionplan.com/images/LLC_logo.jpg' width='256' /></br></br></br><span style='color:#000000;font-family:Arial;font-size:12px;'>PO Box 103258<br />Pasadena, CA 91189-3258<br/>Phone: 800.745.9970 - Fax: 714.276.6445</span><br/><a href='https://www.laborlawcenter.com'>www.laborlawcenter.com</a><br/></div>";


                                //em.Message = "<div>Hello " + user.Name + "<br /><br /> We wanted to take the time to thank you for your business and your participation with our Compliance Protection Plan.<br /><br /><b>Your Compliance Protection Plan membership for the locations listed in the attached excel spreadsheet will be expiring soon. Please review the list and let us know if there are any corrections. <br /> <br />";
                                //em.Message += "If you wish to renew, cancel or have any questions please reply to this email, or simply login to your account <a href='https://www.complianceprotectionplan.com/locations/renewals'>here</a> to approve the renewal.</b><br /> <br /> If your company has made any of the below changes in the past year, please contact us to ensure you meet compliance requirements.</b><br /> <br />&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;  · &nbsp; New locations added<br />&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;  · &nbsp; Are or became a Federal Contractor <br /> <br />"; 
                                //em.Message += "Again, we appreciate your business and hope that you will continue to allow us  to service your compliance needs.<br />  <br />  Thank you,<br />  <br /> Compliance Team<br/><br/><br/> <img align='left' alt='LaborLawCenter' height='49' src='https://www.complianceprotectionplan.com/images/LLC_logo.jpg' width='256' /></br></br></br><span style='color:#000000;font-family:Arial;font-size:12px;'>PO Box 103258<br />Pasadena, CA 91189-3258<br/>Phone: 800.745.9970 - Fax: 714.276.6445</span><br/><a href='https://www.laborlawcenter.com'>www.laborlawcenter.com</a><br/></div>";

                                await _emailService.SendEmailAsync(em);
                            }
                        }
                    }
                }


                using var _dbUpdate = new DB.CPPContext(_options);
                List<NotificationHistory> adds = new List<NotificationHistory>();

                foreach (var location in g.Locations) {

                    var existing = adds.Where(x => x.LocationId == location.LocationId).FirstOrDefault();

                    if (existing == null) {
                        DB.Entities.NotificationHistory nh = new DB.Entities.NotificationHistory();
                        nh.LocationId = location.LocationId;
                        nh.CustomerId = location.CustomerId;
                        nh.Name = "Renewal Reminder";
                        nh.DateSent = DateTime.Now;

                        if (reportType == "upcoming") {
                            nh.Description = "Email 1";
                        }
                        else if (reportType == "current") {
                            nh.Description = "Email 2";
                        }
                        else if (reportType == "expired30") {
                            nh.Description = "Email 3";
                        }
                        else if (reportType == "expired45") {
                            nh.Description = "Email 4";
                        }
                        adds.Add(nh);
                    }
                }

                _dbUpdate.AddRange(adds);
                await _dbUpdate.SaveChangesAsync();
            }

            return true;
        }
    }
}
