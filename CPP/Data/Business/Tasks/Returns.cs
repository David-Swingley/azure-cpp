using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data.Business.Logs;
using CPP.Data.DB.Entities;

using Haukcode.DotNetTracking;

using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.Tasks
{
    public class Returns
    {
        private readonly DbContextOptions<DB.CPPContext> _options;
        private readonly IEmailService _emailService;

        public Returns(DbContextOptions<DB.CPPContext> options, IEmailService email)
        {
            _options = options;
            _emailService = email;
        }

        public async Task<bool> ProcessDeliveryExceptions() {
            var currentDate = DateTime.Now;
            if (currentDate.DayOfWeek == DayOfWeek.Saturday || currentDate.DayOfWeek == DayOfWeek.Sunday) {
                return true; //dont run on these days
            }

            return  await ProcessExceptions();
        }

        private async Task<bool> ProcessExceptions()
        {
            await using var db = new DB.CPPContext(_options);
            // should come from returns@laborlawcenter.com

            var query = db.Returns
                            .Where(x => x.IsProcessed == false)
                            .AsQueryable();

            var returns = await query.AsNoTracking().ToListAsync();

            var grp = returns
                        .GroupBy(x => new { x.Email, x.System})
                        .Select(g => new {
                            Customer = g.First().Email,
                            Locations = g.ToList()
                        })
                        .ToList();

            foreach (var g in grp) {
                EmailMessage em = new() {
                    Type = EmailType.OrderReturn,
                };


                em.To = g.Customer;
                em.Subject = "Your recent OutSolve LaborLawCenter order has been returned";


                var system = g.Locations.FirstOrDefault().System;

                if(system == "CPP") {

                    em.Message += "<br/>";
                    em.Message += "<div>Dear Customer,<br /><br /> The labor law poster order(s) below were returned back to our location.  Typically this occurs due to a problem with the shipping address, but the exact reason for return is listed beneath the tracking number below.  Please reach out to us at your earliest convenience so that we can get this resolved. <b>NOTE: Reshipping fees may apply.</b><br /> <br />";

                    foreach (var l in g.Locations) {
                        em.Message += "<b>Shipment:</b><br/>";
                        em.Message += l.Company + "<br/>" + l.Attention + "<br/>" + l.Address1 + " " + l.Address2 + "<br/>" + l.City + ", " + l.State + " " + l.Zip + "<br/>";
                        em.Message += "Order Number: " + l.OrderNumber + "<br/>";
                        em.Message += "Tracking Number: " + l.TrackingNumber + "<br/>";

                        TrackingNumber trackingNumber = new(l.TrackingNumber);
                        TrackingType trackingType = trackingNumber.TrackingTypes.FirstOrDefault();
                        if (trackingType != null)
                        {
                            em.Message += $"Reason: Click <a href='{trackingType.TrackingURL}'>here</a> for a detailed return reason from {trackingType.Carrier}<br/><br/>";
                        }
                    }

                    em.Message += "If you have already contacted a representative at OutSolve LaborLawCenter about your reshipment, please disregard this email.  <br/><br/>Please feel free to email or call if you have any questions. <br/><br/>";
                    em.Message += "Committed To Your Compliance,<br /><br /><b>Dalton Tucker, Ashley Love, Taylor Johnson, Linh Hilliard</b><br/>Compliance Team<br/><br/><br/> <img align='left' alt='OutSolve LaborLawCenter' height='49' src='https://www.complianceprotectionplan.com/images/LLC_logo.jpg' width='256' /></br></br></br><span style='color:#000000;font-family:Arial;font-size:12px;'>PO Box 103258<br />Pasadena, CA 91189-3258<br/>Phone: 800.745.9970 - Fax: 714.276.6445</span><br/><a href='https://www.laborlawcenter.com'>www.laborlawcenter.com</a><br/></div>";
                }
                else {
                    em.Message += "<br/>";
                    em.Message += "<div>Dear Customer,<br /><br /> The labor law poster order(s) below were returned back to our location.  Typically this occurs due to a problem with the shipping address, but the exact reason for return is listed beneath the tracking number below.  Please reach out to us at your earliest convenience so that we can get this resolved. <b>NOTE: Reshipping fees may apply.</b><br /> <br />";
                    
                    foreach(var l in g.Locations) {
                        em.Message += "<b>Shipment:</b><br/>";
                        em.Message += l.Company + "<br/>" + l.Attention + "<br/>" + l.Address1 + " " + l.Address2 + "<br/>" + l.City + ", " + l.State + " " + l.Zip + "<br/><br/>";
                        em.Message += "Order Number: " + l.OrderNumber + "<br/>";
                        em.Message += "Tracking Number: " + l.TrackingNumber + "<br/>";

                        TrackingNumber trackingNumber = new(l.TrackingNumber);
                        TrackingType trackingType = trackingNumber.TrackingTypes.FirstOrDefault();
                        if (trackingType != null)
                        {
                            em.Message += $"Reason: Click <a href='{trackingType.TrackingURL}'>here</a> for a detailed return reason from {trackingType.Carrier}<br/><br/>";
                        }
                    }
                    
                    em.Message += "Thank you,<br /><br />Returns Department<br/><br/><br/> <img align='left' alt='OutSolve LaborLawCenter' height='49' src='https://www.complianceprotectionplan.com/images/LLC_logo.jpg' width='256' /></br></br></br><span style='color:#000000;font-family:Arial;font-size:12px;'>PO Box 103258<br />Pasadena, CA 91189-3258<br/>Phone: 800.745.9970 - Fax: 714.276.6445</span><br/><a href='https://www.laborlawcenter.com'>www.laborlawcenter.com</a><br/></div>";
                }


                await _emailService.SendEmailAsync(em);


                using var _dbUpdate = new DB.CPPContext(_options);
                List<Return> updates = new List<Return>();
                List<Location> locations = new List<Location>();

                foreach (var l in g.Locations) {
                    l.IsProcessed = true;
                    updates.Add(l);

                    if (system == "CPP") {
                        var existingShipment = await db.ShippedOrders.Include(x => x.Location).Where(x => x.ShippedOrderId == Convert.ToInt64(l.OrderNumber) && x.Location.Status == 2).FirstOrDefaultAsync();

                        if(existingShipment != null) {
                            var loc = existingShipment.Location;

                            var exists = locations.Where(x => x.LocationId == loc.LocationId).FirstOrDefault();

                            if (exists == null) {
                                loc.IsBadAddress = true;
                                locations.Add(loc);
                            }
                        }
                    }
                }

                _dbUpdate.UpdateRange(locations);
                _dbUpdate.UpdateRange(updates);
                await _dbUpdate.SaveChangesAsync();
            }

            return true;
        }
    }
}
