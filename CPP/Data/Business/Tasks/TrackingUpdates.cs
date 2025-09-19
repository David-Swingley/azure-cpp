using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data.Business.Locations;
using CPP.Data.Business.Logs;
using CPP.Data.Business.ShippedOrders;
using CPP.Data.Business.Tracking;
using CPP.Data.DB.Entities;

using CsvHelper;
using CsvHelper.Configuration;

using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.Tasks
{
    public class TrackingUpdates
    {
        private readonly DbContextOptions<DB.CPPContext> _options;
        private readonly IEmailService _emailService;

        public TrackingUpdates(
            DbContextOptions<DB.CPPContext> options,
            IEmailService emailService)
        {
            _options = options;
            _emailService = emailService;
        }

        public async Task<bool> ProcessTrackingUpdates(string shipmentType) {

            var currentDate = DateTime.Now;

            var startDate = currentDate;
            var endDate = currentDate;

            if (shipmentType == "shipments") {
                startDate = currentDate.AddDays(-7);
                endDate = currentDate.AddDays(-7);
            }

            //startDate = DateTime.Parse("06/01/2020");

            if (currentDate.DayOfWeek == DayOfWeek.Monday) {
                startDate = startDate.AddDays(-2);
            }
            else if (currentDate.DayOfWeek == DayOfWeek.Saturday || currentDate.DayOfWeek == DayOfWeek.Sunday) {
                return true; //dont run on these days
            }

            var result = await Process(startDate, endDate, shipmentType);

            return result;
        }

        public async Task<bool> ProcessTrackingUpdatesMulti()
        {
            var currentDate = DateTime.Now;

            if (currentDate.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            {
                return true; //dont run on these days
            }

            var endDate = currentDate.AddDays(-1);

            var result = await ProcessMulti(endDate);

            return result;
        }

        public async Task<bool> SendTrackingReport(params TrackingStatus[] statuses)
        {
            await using DB.CPPContext db = new(_options);

            IQueryable<DB.Entities.ShippedOrder> query = db.ShippedOrders
                .Where(x => !ShippedOrderTypeExtensions.HiddenTypes.Contains(x.OrderType))
                .Include(o => o.Customer)
                .AsQueryable();

            if (statuses.Length > 0)
            {
                var statusesInts = statuses.Select(s => s.ToInt());

                query = query.Where(o => o.TrackingStatus != null &&
                                         statusesInts.Any(s => s == o.TrackingStatus.Value));
            }

            List<DB.Entities.ShippedOrder> orders = await query.ToListAsync();

            using MemoryStream memoryStream = new();
            await using (StreamWriter streamWriter = new(memoryStream, leaveOpen: true))
            {
                CsvConfiguration configuration = new(CultureInfo.InvariantCulture);
                CsvWriter csvWriter = new(streamWriter, configuration, true);

                csvWriter.WriteRecords(orders.Select(o => new
                {
                    o.ShippedOrderId,
                    CustomerName = o.Customer.Name,
                    o.LocationId,
                    o.Name,
                    o.Attention,
                    o.Address1,
                    o.Address2,
                    o.City,
                    o.State,
                    o.Zip,
                    o.TrackingNumber,
                    TrackingStatus = o.TrackingStatus.ToTrackingStatusEnum().ToStringCustom(),
                    o.TrackingCarrier,
                    o.TrackingUpdatedAt
                }));
            }

            memoryStream.Position = 0;

            EmailMessage email = new()
            {
                Type = EmailType.AdminTrackingReport,
                Subject = "Tracking Report"
            };
            email.Attachments.Add(new EmailAttachment(memoryStream.ToArray(), "TrackingReport.csv", "text/csv"));

            await _emailService.SendEmailAsync(email);

            return true;
        }

        private async Task<bool> ProcessMulti(DateTime endDate)
        {
            await using var db = new DB.CPPContext(_options);

            var locations = await db.MultiOrderLocations
                .Include(x => x.MultiOrderOrder)
                .Where(x => !x.EmailSent)
                .Where(x => x.DateShipped <= endDate.Date && x.DateShipped != null)
                .Where(x => x.TrackingNumber != string.Empty && x.TrackingNumber != null)
                .AsNoTracking()
                .ToListAsync();

            var grp = locations
                .GroupBy(x => x.OrderId)
                .Select(g => new
                {
                    Order = g.First().MultiOrderOrder,
                    ShippedOrders = g.ToList()
                })
                .ToList();

            foreach (var g in grp)
            {
                var data = g.ShippedOrders
                    .Select(x => new MultiOrder.ShippedOrder
                    {
                        TrackingNumber = x.TrackingNumber,
                        DateShipped = x.DateShipped,
                        EmailSent = x.EmailSent,
                        OrderId = x.OrderId,
                        InvoiceNumber = x.MultiOrderOrder.InvoiceNumber,
                        InvoiceNumberWithSub = x.MultiOrderOrder.InvoiceNumber + "-" + x.SubId,
                        Name = x.Name,
                        Attention = x.Attention,
                        Address1 = x.Address1,
                        Address2 = x.Address2,
                        City = x.City,
                        State = x.State,
                        Zip = x.Zip
                    })
                    .ToList();

                using var stream = new MemoryStream();

                await using (var writeFile = new StreamWriter(stream, leaveOpen: true))
                {
                    var csv = new CsvWriter(writeFile, CultureInfo.InvariantCulture, true);
                    csv.Context.RegisterClassMap<Exports.MultiOrderShippedOrderCustomerCSVMap>();
                    csv.WriteRecords(data);
                }

                stream.Position = 0; //reset stream

                EmailMessage em = new()
                {
                    Type = EmailType.MultiOrderTrackingInfo,
                };
                em.Attachments.Add(new EmailAttachment(stream.ToArray(), "RecentShipments.csv", "text/csv"));

                em.Subject = "Your Labor Law Poster Order Tracking Information";

                if (!string.IsNullOrWhiteSpace(g.Order.Email))
                {
                    em.To = g.Order.Email;
                    //em.To = "anton.burkovsky@guidance.com";

                    em.Message = "<div>Dear Valued Customer,<br /><br />Attached is your tracking information for your recent labor law poster order. <br /> <br />";
                    em.Message += "<strong><span style='color: red'>When to Expect Delivery:</span></strong><br />Posters should be delivered within 5-7 business days.  Should your package not arrive by 7 business days, please contact us. Please allow 24 hours for the tracking number to show the updated shipment status.<br /> <br />";
                    em.Message += "As always, your Compliance Team would be happy to answer any questions you may have about your account or this order. Feel free to contact us any time by calling 800-745-9970 or emailing <a href='mailto:corporate@laborlawcenter.com'>corporate@laborlawcenter.com</a>.</span><br/><br/>Thank you,<br /> <br/>Your Compliance Partner<br/><br/><br/> <img align='left' alt='OutSolve LaborLawCenter' height='49' src='https://www.complianceprotectionplan.com/images/LLC_logo.jpg' width='256' /></br></br></br><span style='color:#000000;font-family:Arial;font-size:12px;'>PO Box 103258<br />Pasadena, CA 91189-3258<br/>Phone: 800.745.9970 - Fax: 714.276.6445</span><br/><a href='https://www.laborlawcenter.com'>www.laborlawcenter.com</a><br/></div>";

                    if (await _emailService.SendEmailAsync(em))
                    {
                        foreach (MultiOrderLocation location in g.ShippedOrders)
                        {
                            location.EmailSent = true;

                            db.Entry(location).State = EntityState.Modified;
                        }

                        await db.SaveChangesAsync();
                    }
                }
            }

            return true;
        }

        private async Task<bool> Process(DateTime startDate, DateTime endDate, string shipmentType) {
            await using var db = new DB.CPPContext(_options);

            var query = db.ShippedOrders
                .Include(o => o.Customer)
                    .ThenInclude(c => c.CustomerLogins)
                .Include(o => o.Location)
                .Where(o => o.Customer.Active && o.Customer.EmailTracking)
                .Where(o => o.Location.Status == LocationStatus.Active.ToByte())
                .Where(o => !ShippedOrderTypeExtensions.HiddenTypes.Contains(o.OrderType))
                .Where(o => o.DateShipped >= startDate.Date && o.DateShipped <= endDate.Date)
                .Where(o => o.Status == ShippedOrderStatus.Shipped.ToByte())
                .Where(o => o.TrackingNumber != string.Empty);

            if(shipmentType == "shipments") {  // only shipments
                query = query.Where(x => x.ShipmentName != "Initial Shipment" && x.ShipmentName != "Replacement Order");
            }
            else {  //only new, imported orders
                query = query.Where(x => x.ShipmentName == "Initial Shipment" && x.IsImported == true);
            }

            var locations = await query.AsNoTracking().ToListAsync();

            var grp = locations
                        .GroupBy(x => x.Customer.CustomerId)
                        .Select(g => new {
                                Customer = g.First().Customer,
                                ShippedOrders = g.ToList()
                            })
                        .ToList();

            foreach(var g in grp) {
                var users = g.Customer.CustomerLogins.Where(x => x.SendNotifications == true).ToList();

                var data = g.ShippedOrders  
                                .Select(x => new ShippedOrders.ShippedOrder {
                                    TrackingNumber = x.TrackingNumber,
                                    DateProcessed = x.DateShipped,
                                    ShipmentDescription = x.ShipmentName,
                                    InvoiceNumber = x.InvoiceNumber,
                                    Name = x.Name,
                                    Attention = x.Attention,
                                    Address1 = x.Address1,
                                    Address2 = x.Address2,
                                    City = x.City,
                                    State = x.State,
                                    Zip = x.Zip,
                                    Phone = x.Phone,
                                    ComplianceCode = x.ComplianceCode,
                                    TrackingStatus = x.TrackingStatus.ToTrackingStatusEnum(),
                                    DateDelivered = x.TrackingDeliveryDate,
                                    Carrier = x.TrackingCarrier
                                })
                                .ToList();

                using (var stream = new MemoryStream()) {
                    using (var writeFile = new StreamWriter(stream, leaveOpen: true)) {
                        var csv = new CsvWriter(writeFile, CultureInfo.InvariantCulture, true);
                        csv.Context.RegisterClassMap<Exports.ShippedOrderCSVMap>();
                        csv.WriteRecords(data);
                    }
                    stream.Position = 0; //reset stream

                    EmailMessage em = new() {
                        Type = EmailType.OrderTrackingInfo,
                    };
                    em.Attachments.Add(new EmailAttachment(stream.ToArray(), "RecentShipments.csv", "text/csv"));

                    em.Subject = "Your Compliance Account Tracking Information";

                    foreach (var user in users) {
                        if (!string.IsNullOrWhiteSpace(user.Email)) {
                            em.To = user.Email;

                            if(shipmentType == "shipments") {
                                em.Message = "<div>Dear Valued Compliance Protection Plan<sup>&#8482;</sup> Participant,<br /><br />This is just an update to our previous email to let you know that your UPDATED labor law posters have been shipped as part of our replacement program. Attached is your tracking information for the shipment. ";
                                em.Message += "You can also view recent shipments for all your locations by clicking <a href='https://www.complianceprotectionplan.com/locations/shipment-history'>here</a><br /> <br />";
                                em.Message += "<strong><span style='color: red'>When to Expect Delivery:</span></strong><br />Posters should be delivered within 5-7 business days, but may have already arrived. Please contact us immediately if you don't receive your poster within 7 business days.<br /> <br />";
                                em.Message += "As always, your Compliance Team would be happy to answer any questions you may have about your account or this update. Feel free to contact us any time by calling 800-745-9970 or emailing <a href='mailto:complianceservice@laborlawcenter.com'>complianceservice@laborlawcenter.com</a>.</span><br/><br/>Thank you,<br /> <br/>Compliance Team<br/><br/><br/> <img align='left' alt='OutSolve LaborLawCenter' height='49' src='https://www.complianceprotectionplan.com/images/LLC_logo.jpg' width='256' /></br></br></br><span style='color:#000000;font-family:Arial;font-size:12px;'>PO Box 103258<br />Pasadena, CA 91189-3258<br/>Phone: 800.745.9970 - Fax: 714.276.6445</span><br/><a href='https://www.laborlawcenter.com'>www.laborlawcenter.com</a><br/></div>";
                            }
                            else {
                                em.Message = "<div>Dear Valued Compliance Protection Plan<sup>&#8482;</sup> Participant,<br /><br />Attached is your tracking information for your recent labor law poster order. ";
                                em.Message += "You can also view recent shipments for all your locations by clicking <a href='https://www.complianceprotectionplan.com/locations/shipment-history'>here</a><br /> <br />";
                                em.Message += "<strong><span style='color: red'>When to Expect Delivery:</span></strong><br />Posters should be delivered within 5-7 business days.  Should your package not arrive by 7 business days, please contact us. Please allow 24 hours for the tracking number to show the updated shipment status.<br /> <br />";
                                em.Message += "As always, your Compliance Team would be happy to answer any questions you may have about your account or this order. Feel free to contact us any time by calling 800-745-9970 or emailing <a href='mailto:complianceservice@laborlawcenter.com'>complianceservice@laborlawcenter.com</a>.</span><br/><br/>Thank you,<br /> <br/>Compliance Team<br/><br/><br/> <img align='left' alt='OutSolve LaborLawCenter' height='49' src='https://www.complianceprotectionplan.com/images/LLC_logo.jpg' width='256' /></br></br></br><span style='color:#000000;font-family:Arial;font-size:12px;'>PO Box 103258<br />Pasadena, CA 91189-3258<br/>Phone: 800.745.9970 - Fax: 714.276.6445</span><br/><a href='https://www.laborlawcenter.com'>www.laborlawcenter.com</a><br/></div>";
                            }

                            await _emailService.SendEmailAsync(em);
                        }
                    }
                }


                await using var dbUpdate = new DB.CPPContext(_options);
                List<NotificationHistory> adds = new List<NotificationHistory>();

                foreach (var location in g.ShippedOrders) {

                    var existing = adds.FirstOrDefault(x => x.LocationId == location.LocationId);

                    if (existing == null) {
                        NotificationHistory nh = new();
                        nh.LocationId = location.LocationId;
                        nh.CustomerId = location.CustomerId;
                        nh.Name = "Tracking Info";

                        if(shipmentType == "shipments") {
                            nh.Description = "Shipment";
                        }
                        else {
                            nh.Description = "Initial Multiple Order";
                        }

                        nh.DateSent = DateTime.Now;
                        adds.Add(nh);
                    }
                }

                dbUpdate.AddRange(adds);
                await dbUpdate.SaveChangesAsync();
            }

            return true;
        }
    }
}
