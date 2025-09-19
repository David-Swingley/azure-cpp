using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data.Business.Locations;
using CPP.Data.Business.Logs;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.Shipments
{
    public class ShipmentRepo
    {
        private readonly DbContextOptions<DB.CPPContext> _options;
        
        public ShipmentRepo(DbContextOptions<DB.CPPContext> options)
        {
            _options = options;
        }

        public async Task<List<Shipment>> ListAsync()
        {
            await using var db = new DB.CPPContext(_options);

            var list = await db.Shipments
                .Select(c => new Shipment
                {
                    ShipmentId = c.ShipmentId,
                    Name = c.Name,
                    Description = c.Description,
                    ItemGroupIDs = c.ItemGroupIDs,
                    ItemIDs = c.ItemIDs,
                    CreatedDate = c.CreatedDate,
                    LastRunDate = c.LastRunDate,
                    ShowOnHomepage = c.ShowOnHomepage,
                    QtrState = c.QtrState,
                    QtrMonth = c.QtrMonth,
                    QtrYear = c.QtrYear,
                    QtrDescription = c.QtrDescription,
                    QtrReason = c.QtrReason,
                    EmailSent = c.EmailSent
                })
                .OrderByDescending(x => x.CreatedDate)
                .AsNoTracking()
                .ToListAsync();

            return list;
        }

        public async Task<List<Shipment>> SearchAsync(Generic.SearchRequest request) {

            List<Shipment> results = new List<Shipment>();

            if (!string.IsNullOrWhiteSpace(request.Query)) {
                using var _db = new DB.CPPContext(_options);

                results = await _db.Shipments.Select(c => new Shipment {
                    ShipmentId = c.ShipmentId,
                    Name = c.Name,
                    Description = c.Description,
                    ItemGroupIDs = c.ItemGroupIDs,
                    ItemIDs = c.ItemIDs,
                    CreatedDate = c.CreatedDate,
                    LastRunDate = c.LastRunDate,
                    ShowOnHomepage = c.ShowOnHomepage,
                    QtrState = c.QtrState,
                    QtrMonth = c.QtrMonth,
                    QtrYear = c.QtrYear,
                    QtrDescription = c.QtrDescription,
                    QtrReason = c.QtrReason,
                    EmailSent = c.EmailSent
                })
                .Where(x => EF.Functions.Like(x.Name, "%" + request.Query.Replace(" ", "%") + "%"))
                .OrderByDescending(x => x.CreatedDate)
                .AsNoTracking()
                .ToListAsync();
            }


            return results;
        }

        public async Task<Shipment> GetByIdAsync(long id)
        {
            await using var db = new DB.CPPContext(_options);

            return await db.Shipments
                .AsQueryable()
                .Where(s => s.ShipmentId == id)
                .Select(s => Map(s))
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<Shipment> GetWithEmailByIdAsync(long id)
        {
            await using var db = new DB.CPPContext(_options);

            var cQuery = db.Shipments.AsQueryable();
            cQuery = cQuery.Where(x => x.ShipmentId == id);

            var c = await cQuery
                .Select(c => new Shipment
                {
                    ShipmentId = c.ShipmentId,
                    Name = c.Name,
                    Description = c.Description,
                    ItemGroupIDs = c.ItemGroupIDs,
                    ItemIDs = c.ItemIDs,
                    CreatedDate = c.CreatedDate,
                    LastRunDate = c.LastRunDate,
                    ShowOnHomepage = c.ShowOnHomepage,
                    QtrState = c.QtrState,
                    QtrMonth = c.QtrMonth,
                    QtrYear = c.QtrYear,
                    QtrDescription = c.QtrDescription,
                    QtrReason = c.QtrReason,
                    EmailSent = c.EmailSent,
                    EmailTemplate = c.EmailTemplate,
                    EmailDate = c.EmailDate,
                    EmailSentTo = c.EmailSentTo,
                    EmailSentToFailed = c.EmailSentToFailed,
                    EmailRequested = c.EmailRequested
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return c;
        }

        public async Task<List<PrintCountItem>> GetPrintCountsAsync(PrintCountRequest request)
        {
            List<PrintCountItem> results = new();

            await using var db = new DB.CPPContext(_options);

            // types
            // 0 = By CustomerId
            // 1 = By ShipmentId
            // 2 = By ItemGroupId
            // 3 = By ItemId

            List<DB.Entities.LocationItem> locationItems;
            bool unprefix = true;

            if (request.Type == 0)
            {
                locationItems = await db.LocationItems
                    .Include(li => li.Location)
                        .ThenInclude(l => l.Customer)
                    .Where(li => li.Location.CustomerId == request.Id &&
                                 li.Location.LocationType == LocationType.Physical.ToInt() &&
                                 li.Location.Status == LocationStatus.Active.ToByte())
                    .ToListAsync();

                unprefix = false;
            }
            else
            {
                List<long> itemIds = new();

                switch (request.Type)
                {
                    case 1:
                    {
                        DB.Entities.Shipment shipment =
                            await db.Shipments.FirstOrDefaultAsync(s => s.ShipmentId == request.Id);
                        if (shipment != null)
                        {
                            if (!string.IsNullOrWhiteSpace(shipment.ItemIDs))
                            {
                                itemIds = shipment.ItemIDs.Split("|").Select(long.Parse).ToList();
                            }

                            List<int> groupIds = new();
                            if (!string.IsNullOrWhiteSpace(shipment.ItemGroupIDs))
                            {
                                groupIds = shipment.ItemGroupIDs.Split("|").Select(int.Parse).ToList();
                            }

                            if (groupIds.Count > 0)
                            {
                                foreach (int groupId in groupIds)
                                {
                                    List<DB.Entities.ItemGroupMapping> groupItems =
                                        await db.ItemGroupMappings.Where(m => m.ItemGroupId == groupId).ToListAsync();
                                    foreach (DB.Entities.ItemGroupMapping groupItem in groupItems.Where(i => !itemIds.Contains(i.ItemId)))
                                    {
                                        itemIds.Add(groupItem.ItemId);
                                    }
                                }
                            }
                        }

                        break;
                    }
                    case 2:
                    {
                        List<DB.Entities.ItemGroupMapping> groupItems =
                            await db.ItemGroupMappings.Where(m => m.ItemGroupId == request.Id).ToListAsync();
                        foreach (DB.Entities.ItemGroupMapping groupItem in groupItems.Where(i => !itemIds.Contains(i.ItemId)))
                        {
                            itemIds.Add(groupItem.ItemId);
                        }

                        break;
                    }
                    case 3:
                        itemIds.Add(request.Id);

                        break;
                }

                if (itemIds.Count == 0)
                {
                    return results;
                }

                List<string> itemNames = await db.Items
                    .Where(i => i.Active && itemIds.Contains(i.ItemId))
                    .Select(i => i.Name)
                    .ToListAsync();
                if (itemNames.Count == 0)
                {
                    return results;
                }

                locationItems = await db.LocationItems
                    .Include(li => li.Location)
                        .ThenInclude(l => l.Customer)
                    .Where(li => itemNames.Contains(li.Item) &&
                                 li.Location.LocationType == LocationType.Physical.ToInt() &&
                                 li.Location.Status == LocationStatus.Active.ToByte())
                    .ToListAsync();
            }

            if (locationItems.Count == 0)
            {
                return results;
            }

            foreach (DB.Entities.LocationItem locationItem in locationItems)
            {
                PrintCountItem pci = new()
                {
                    Item = locationItem.Item,
                    Description = string.IsNullOrEmpty(locationItem.Location.CustomCode) ? locationItem.Location.Customer.CustomCode : locationItem.Location.CustomCode,
                    Quantity = locationItem.Quantity
                };

                if (unprefix)
                {
                    if (pci.Item.StartsWith("1CPP") || pci.Item.StartsWith("2CPP") || pci.Item.StartsWith("3CPP"))
                    {
                        pci.Item = pci.Item.Remove(0, 4);
                    }
                }
                
                PrintCountItem existing = results.FirstOrDefault(i =>
                    string.Equals(i.Item, pci.Item, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(i.Description, pci.Description, StringComparison.OrdinalIgnoreCase));
                if (existing != null)
                {
                    existing.Quantity += pci.Quantity;
                }
                else
                {
                    results.Add(pci);
                }
            }

            results = results.OrderBy(i => i.Item).ThenBy(i => i.Description).ToList();

            return results;
        }


        public async Task<List<EmailListItem>> GetEmailCountsAsync(PrintCountRequest request) {
            using var _db = new DB.CPPContext(_options);
            List<EmailListItem> results = new List<EmailListItem>();

            //types
            // 0 = By CustomerId
            // 1 = By ShipmentId
            // 2 = By ItemGroupId
            // 3 = By ItemId

            if (request.Type == 0) {
                var cQuery = _db.Customers.Include(x => x.CustomerLogins).Where(x => x.Active == true).AsNoTracking().AsQueryable();

                if (request.Id != 0) {
                    cQuery = cQuery.Where(x => x.CustomerId == request.Id);
                }

                var customers = await cQuery.ToListAsync();

                if (customers != null) {
                    foreach (var c in customers) {
                        foreach (var e in c.CustomerLogins) {
                            EmailListItem eli = new EmailListItem {
                                Name = e.Name,
                                Email = e.Email
                            };

                            results.Add(eli);
                        }

                    }
                }
            }
            else if (request.Type == 1) {
                var cQuery = _db.Shipments.AsQueryable();

                cQuery = cQuery.Where(x => x.ShipmentId == request.Id);

                var shipment = await cQuery.FirstOrDefaultAsync();

                if (shipment == null)
                    return results;

                List<int> groups = new List<int>();
                List<long> items = new List<long>();

                if (!string.IsNullOrWhiteSpace(shipment.ItemGroupIDs))
                    groups = shipment.ItemGroupIDs.Split("|").Select(Int32.Parse).ToList();

                if (!string.IsNullOrWhiteSpace(shipment.ItemIDs))
                    items = shipment.ItemIDs.Split("|").Select(Int64.Parse).ToList();

                if (groups.Count > 0) {
                    foreach (var g in groups) {
                        var groupItems = await _db.ItemGroupMappings.Where(x => x.ItemGroupId == g).ToListAsync();

                        foreach (var gi in groupItems) {
                            if (!items.Contains(gi.ItemId)) {
                                items.Add(gi.ItemId);
                            }
                        }
                    }
                }


                if (items.Count > 0) {
                    List<Generic.EmailGroup> locations = new List<Generic.EmailGroup>();

                    foreach (var i in items) {

                        var code = await _db.Items.Where(x => x.ItemId == i && x.Active == true).AsNoTracking().FirstOrDefaultAsync();

                        if (code != null) {
                            var locs = await _db.LocationItems
                                                    .Include(x => x.Location)
                                                        .ThenInclude(x => x.Customer)
                                                            .ThenInclude(x => x.CustomerLogins)
                                                    .Where(x => x.Item == code.Name && x.Location.Status == 2)
                                                    .Select(x => new Generic.EmailGroup {
                                                        LocationId = x.LocationId,
                                                        CustomerId = x.Location.CustomerId,
                                                        Emails = x.Location.Customer.CustomerLogins.Select(x => new Generic.EmailGroupItem {
                                                            Name = x.Name,
                                                            Email = x.Email,
                                                            SendNotification = x.SendNotifications
                                                        }).ToList()
                                                    }).AsNoTracking().ToListAsync();


                            foreach (var loc in locs) {
                                var existing = locations.Where(x => x.LocationId == loc.LocationId).FirstOrDefault();
                                if (existing == null) {
                                    locations.Add(loc);
                                }
                            }
                        }
                    }

                    var customers = locations
                                .GroupBy(x => x.CustomerId)
                                .Select(g => new {
                                    CustomerId = g.First().CustomerId,
                                    Logins = g.First().Emails
                                })
                                .ToList();


                    foreach (var c in customers) {
                        var emailList = c.Logins.Where(x => x.SendNotification == true).ToList();

                        foreach (var l in emailList) {
                            EmailListItem eli = new EmailListItem {    
                                Name = l.Name,
                                Email = l.Email
                            };

                            results.Add(eli);
                        }
                    }
                }
            }
            else if (request.Type == 2) {
                List<int> groups = new List<int>();
                List<long> items = new List<long>();

                var groupItems = await _db.ItemGroupMappings.Where(x => x.ItemGroupId == request.Id).AsNoTracking().ToListAsync();

                if (groupItems.Count == 0)
                    return results;

                foreach (var gi in groupItems) {
                    if (!items.Contains(gi.ItemId)) {
                        items.Add(gi.ItemId);
                    }
                }


                if (items.Count > 0) {
                    List<Generic.EmailGroup> locations = new List<Generic.EmailGroup>();

                    foreach (var i in items) {

                        var code = await _db.Items.Where(x => x.ItemId == i && x.Active == true).AsNoTracking().FirstOrDefaultAsync();

                        if (code != null) {
                            var locs = await _db.LocationItems
                                                    .Include(x => x.Location)
                                                        .ThenInclude(x => x.Customer)
                                                            .ThenInclude(x => x.CustomerLogins)
                                                    .Where(x => x.Item == code.Name && x.Location.Status == 2)
                                                    .Select(x => new Generic.EmailGroup {
                                                        LocationId = x.LocationId,
                                                        CustomerId = x.Location.CustomerId,
                                                        Emails = x.Location.Customer.CustomerLogins.Select(x => new Generic.EmailGroupItem {
                                                            Name = x.Name,
                                                            Email = x.Email,
                                                            SendNotification = x.SendNotifications
                                                        }).ToList()
                                                    }).AsNoTracking().ToListAsync();


                            foreach (var loc in locs) {
                                var existing = locations.Where(x => x.LocationId == loc.LocationId).FirstOrDefault();
                                if (existing == null) {
                                    locations.Add(loc);
                                }
                            }
                        }
                    }

                    var customers = locations
                                .GroupBy(x => x.CustomerId)
                                .Select(g => new {
                                    CustomerId = g.First().CustomerId,
                                    Logins = g.First().Emails
                                })
                                .ToList();


                    foreach (var c in customers) {
                        var emailList = c.Logins.Where(x => x.SendNotification == true).ToList();

                        foreach (var l in emailList) {
                            EmailListItem eli = new EmailListItem {
                                Name = l.Name,
                                Email = l.Email
                            };

                            results.Add(eli);
                        }
                    }
                }
            }
            else if (request.Type == 3) {
                List<Generic.EmailGroup> locations = new List<Generic.EmailGroup>();

                var code = await _db.Items.Where(x => x.ItemId == request.Id && x.Active == true).AsNoTracking().FirstOrDefaultAsync();

                if (code != null) {
                    var locs = await _db.LocationItems
                                            .Include(x => x.Location)
                                                .ThenInclude(x => x.Customer)
                                                    .ThenInclude(x => x.CustomerLogins)
                                            .Where(x => x.Item == code.Name && x.Location.Status == 2)
                                            .Select(x => new Generic.EmailGroup {
                                                LocationId = x.LocationId,
                                                CustomerId = x.Location.CustomerId,
                                                Emails = x.Location.Customer.CustomerLogins.Select(x => new Generic.EmailGroupItem {
                                                    Name = x.Name,
                                                    Email = x.Email,
                                                    SendNotification = x.SendNotifications
                                                }).ToList()
                                            }).AsNoTracking().ToListAsync();


                    foreach (var loc in locs) {
                        var existing = locations.Where(x => x.LocationId == loc.LocationId).FirstOrDefault();
                        if (existing == null) {
                            locations.Add(loc);
                        }
                    }

                    var customers = locations
                         .GroupBy(x => x.CustomerId)
                         .Select(g => new {
                             CustomerId = g.First().CustomerId,
                             Logins = g.First().Emails
                         })
                         .ToList();


                    foreach (var c in customers) {
                        var emailList = c.Logins.Where(x => x.SendNotification == true).ToList();

                        foreach (var l in emailList) {
                            EmailListItem eli = new EmailListItem {
                                Name = l.Name,
                                Email = l.Email
                            };

                            results.Add(eli);
                        }
                    }
                }
            }
            
            return results;
        }

        public async Task<bool> SendEmail(long shipmentId)
        {
            await using var db = new DB.CPPContext(_options);

            DB.Entities.Shipment shipment = await db.Shipments
                .FirstOrDefaultAsync(s => s.ShipmentId == shipmentId);
            if (shipment == null)
            {
                return false;
            }

            if (!shipment.EmailRequested)
            {
                shipment.EmailRequested = true;

                db.Update(shipment);
                await db.SaveChangesAsync();
            }

            return true;
        }

        public async Task<bool> SendEmail(IEmailService emailService)
        {
            var success = false;

            await using var db = new DB.CPPContext(_options);

            var shipmentIds = await db.Shipments
                .Where(s => s.EmailRequested)
                .Select(s => s.ShipmentId)
                .ToListAsync();
            foreach (var shipmentId in shipmentIds)
            {
                if (await SendEmail(shipmentId, emailService))
                {
                    success = true;
                }
            }

            return shipmentIds.Count == 0 || success;
        }

        public async Task<bool> SendEmail(long shipmentId, IEmailService emailService)
        {
            await using var db = new DB.CPPContext(_options);

            var cQuery = db.Shipments.AsQueryable();
            cQuery = cQuery.Where(x => x.ShipmentId == shipmentId);

            var shipment = await cQuery.FirstOrDefaultAsync();
            if (shipment == null)
            {
                return false;
            }

            List<int> groups = new();
            List<long> items = new();
            
            if (!string.IsNullOrWhiteSpace(shipment.ItemGroupIDs))
            {
                groups = shipment.ItemGroupIDs.Split("|").Select(int.Parse).ToList();
            }

            if (!string.IsNullOrWhiteSpace(shipment.ItemIDs))
            {
                items = shipment.ItemIDs.Split("|").Select(long.Parse).ToList();
            }

            if (groups.Count > 0)
            {
                foreach (var g in groups)
                {
                    var groupItems = await db.ItemGroupMappings.Where(x => x.ItemGroupId == g).ToListAsync();

                    foreach (var gi in groupItems)
                    {
                        if (!items.Contains(gi.ItemId))
                        {
                            items.Add(gi.ItemId);
                        }
                    }
                }
            }

            var shipmentName = shipment.Name;
            List<string> successEmails = new();
            List<string> failedEmails = new();

            if (items.Count > 0)
            {
                List<string> emails = new();
                List<Generic.EmailGroup> locations = new();

                foreach (var i in items)
                {
                    var code = await db.Items.Where(x => x.ItemId == i && x.Active == true).AsNoTracking().FirstOrDefaultAsync();

                    if (code != null)
                    {
                        var locs = await db.LocationItems
                            .Include(li => li.Location)
                                .ThenInclude(l => l.Customer)
                                    .ThenInclude(c => c.CustomerLogins)
                            .Where(li => li.Item == code.Name && li.Location.Status == 2)
                            .Select(li => new Generic.EmailGroup
                            {
                                LocationId = li.LocationId,
                                CustomerId = li.Location.CustomerId,
                                Emails = li.Location.Customer.CustomerLogins
                                    .Select(cl => new Generic.EmailGroupItem
                                    {
                                        Email = cl.Email,
                                        SendNotification = li.Location.Customer.Active &&
                                                           li.Location.Customer.EmailShipments &&
                                                           cl.SendNotifications
                                    })
                                    .ToList()
                            })
                            .AsNoTracking()
                            .ToListAsync();

                        foreach (var loc in locs)
                        {
                            var existing = locations.Where(x => x.LocationId == loc.LocationId).FirstOrDefault();
                            if (existing == null)
                            {
                                locations.Add(loc);
                            }
                        }
                    }
                }

                var customers = locations
                    .GroupBy(x => x.CustomerId)
                    .Select(g => new
                    {
                        g.First().CustomerId,
                        Locations = g.ToList()
                    })
                    .ToList();

                foreach (var c in customers)
                {
                    var emailList = c.Locations.First().Emails.Where(x => x.SendNotification).ToList();

                    foreach (var l in emailList)
                    {
                        if (!emails.Contains(l.Email))
                        {
                            emails.Add(l.Email);
                        }
                    }
                }

                EmailType emailType = EmailType.ShipmentUpdate;
                string emailSubject = "Mandatory Shipment Update - " + shipmentName;

                var emailLogs = await db.EmailLogs
                    .Where(l => l.Type == (int)emailType && l.Subject == emailSubject && l.Status == 1 && l.Recipient != null &&
                                l.Created > DateTime.UtcNow.AddMonths(-1)) // last 30d
                    .ToListAsync();

                List<string> emailsSent = new();
                foreach (DB.Entities.EmailLog emailLog in emailLogs)
                {
                    string[] recipients =
                        emailLog.Recipient.Split(EmailLogRepo.RecipientsSeparator, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string recipient in recipients)
                    {
                        if (!emailsSent.Contains(recipient, StringComparer.OrdinalIgnoreCase))
                        {
                            emailsSent.Add(recipient);
                        }
                    }
                }

                foreach (var email in emails)
                {
                    if (emailsSent.Contains(email, StringComparer.OrdinalIgnoreCase))
                    {
                        successEmails.Add(email);
                        
                        continue;
                    }

                    EmailMessage em = new()
                    {
                        Type = emailType,
                    };

                    em.To = email;

                    em.Subject = emailSubject;

                    em.Message = "<style>p {margin: 0;padding: 0;}</style>";
                    em.Message += shipment.EmailTemplate;

                    bool sent = await emailService.SendEmailAsync(em);
                    if (sent)
                    {
                        successEmails.Add(email);
                    }
                    else
                    {
                        failedEmails.Add(email);
                    }
                }

                await using var dbUpdate = new DB.CPPContext(_options);

                List<DB.Entities.NotificationHistory> adds = new();

                foreach (var location in locations)
                {
                    var existing = adds.FirstOrDefault(x => x.LocationId == location.LocationId);
                    if (existing == null)
                    {
                        DB.Entities.NotificationHistory nh = new();
                        nh.LocationId = location.LocationId;
                        nh.CustomerId = Convert.ToInt64(location.CustomerId);
                        nh.Name = "Shipment Creation";
                        nh.DateSent = DateTime.Now;
                        nh.Description = shipment.Name;
                        adds.Add(nh);
                    }
                }

                dbUpdate.AddRange(adds);
                await dbUpdate.SaveChangesAsync();
            }

            shipment.EmailRequested = false;
            shipment.EmailSent = true;
            shipment.EmailDate = DateTime.Now;
            shipment.EmailSentTo = string.Join(',', successEmails).Trim();
            shipment.EmailSentToFailed = string.Join(',', failedEmails).Trim();

            db.Update(shipment);
            await db.SaveChangesAsync();

            return true;
        }

        public async Task<Shipment> Add(Shipment shipment) {
            using var _db = new DB.CPPContext(_options);

            var defaultTemplate = "<p>Dear Valued Compliance Protection Plan™ Participant,</p><p><br></p><p>We wanted to inform you that<span class=\"ql-color-red\"> [ENTER STATE NAME]</span> has recently released a new<strong> mandatory</strong><span class=\"ql-color-red\"> [ENTER POSTER NAME]</span>. Since this is a mandatory change, new complete posters will be shipped.</p><p><br></p><ul><li>To view a copy of the updated<span class=\"ql-color-red\"> [ENTER STATE NAME]</span> Complete poster, please click&nbsp;<a href=\"https://www.complianceprotectionplan.com\" target=\"_blank\">here</a>.</li><li>To view a copy of the new<span class=\"ql-color-red\"> [ENTER POSTER NAME]</span> section of the poster, please click&nbsp;<a href=\"https://www.complianceprotectionplan.com\" target=\"_blank\">here</a>.</li></ul><p><br></p><p>Please log into your account at&nbsp;<a href=\"https://www.complianceprotectionplan.com\" target=\"_blank\">www.complianceprotectionplan.com</a> to confirm your<span class=\"ql-color-red\"> [ENTER STATE NAME]</span> address(es) in the View Locations page.<strong> You must confirm your address no later than</strong><strong class=\"ql-color-red\"> [ENTER DATE TO CONFIRM BY]</strong><strong>.</strong> If you don't know your log in information, please use the 'Forgot Your Password?' link on the login page.</p><p><br></p><p><strong>When to Expect Delivery:</strong></p><p>Posters will begin shipping to the address on file on<span class=\"ql-color-red\"> [ENTER DELIVERY DATE]</span> with an anticipated delivery time of 7-10 business days, but may arrive sooner.</p><p><br></p><p><strong>You are receiving this update because of your Compliance Protection Plan with us. There is no additional cost for this poster.</strong></p><p><br></p><p>As always, your Compliance Team are happy to answer any questions you may have about your account or this update. Feel free to contact us any time by calling 800-745-9970 or emailing&nbsp;<a href=\"mailto:complianceservice@laborlawcenter.com\" target=\"_blank\">complianceservice@laborlawcenter.com.</a></p><p><br></p><p>Thank you for your continued business,</p><p>Your Compliance Management Team</p><p><br></p><p><br></p><p><img alt=\"OutSolve LaborLawCenter\" src=\"https://www.complianceprotectionplan.com/images/LLC_logo.jpg\" style=\"display:block\" width=\"256\" height=\"49\"></p><p>1651 E Saint Andrew Pl | Santa Ana, CA 92705</p><p>Toll-Free: 800-745-9970 | Fax: 714-276-6445</p><p>Email:&nbsp;<a href=\"mailto:complianceservice@laborlawcenter.com\" target=\"_blank\">complianceservice@laborlawcenter.com</a></p><p>Website:&nbsp;<a href=\"https://www.complianceprotectionplan.com\" target=\"_blank\">www.complianceprotectionplan.com</a></p>";

            DB.Entities.Shipment c = new DB.Entities.Shipment {
                Name = shipment.Name,
                Description = shipment.Description,
                ItemGroupIDs = shipment.ItemGroupIDs,
                ItemIDs = shipment.ItemIDs,
                CreatedDate = DateTime.Now,
                LastRunDate = null,
                ShowOnHomepage = shipment.ShowOnHomepage,
                QtrState = shipment.QtrState,
                QtrMonth = shipment.QtrMonth,
                QtrYear = shipment.QtrYear,
                QtrDescription = shipment.QtrDescription,
                QtrReason = shipment.QtrReason,
                EmailSent = false,
                EmailTemplate = defaultTemplate,
                ComplianceCode = shipment.ComplianceCode
            };

            _db.Update(c);
            await _db.SaveChangesAsync();

            shipment.ShipmentId = c.ShipmentId;
            return shipment;
        }



        public async Task<bool> Update(int id, JsonPatchDocument patch) {

            using var _db = new DB.CPPContext(_options);

            var shipment = await _db.Shipments.Where(x => x.ShipmentId == id).FirstOrDefaultAsync();

            if (shipment == null) {
                return false;
            }

            _db.Update(shipment);
            patch.ApplyTo(shipment);
           

            await _db.SaveChangesAsync();

            return true;
        }




        public async Task<bool> Delete(int id) {

            using var _db = new DB.CPPContext(_options);
            var shipment = await _db.Shipments.Where(x => x.ShipmentId == id).FirstOrDefaultAsync();

            if (shipment == null) {
                return false;
            }

            _db.Remove(shipment);
            await _db.SaveChangesAsync();


            var items = await _db.ShipmentQueues.Where(x => x.ShipmentId == id).ToListAsync();

            foreach(var item in items) {
                _db.Remove(item);
            }

            await _db.SaveChangesAsync();

            return true;
        }

        private static Shipment Map(DB.Entities.Shipment shipment)
        {
            return new Shipment
            {
                ShipmentId = shipment.ShipmentId,
                Name = shipment.Name,
                Description = shipment.Description,
                ItemGroupIDs = shipment.ItemGroupIDs,
                ItemIDs = shipment.ItemIDs,
                CreatedDate = shipment.CreatedDate,
                LastRunDate = shipment.LastRunDate,
                QtrState = shipment.QtrState,
                QtrMonth = shipment.QtrMonth,
                QtrYear = shipment.QtrYear,
                QtrReason = shipment.QtrReason,
                QtrDescription = shipment.QtrDescription,
                ShowOnHomepage = shipment.ShowOnHomepage,
                EmailSent = shipment.EmailSent,
                EmailDate = shipment.EmailDate,
                EmailTemplate = shipment.EmailTemplate,
                EmailSentTo = shipment.EmailSentTo,
                EmailSentToFailed = shipment.EmailSentToFailed,
                EmailRequested = shipment.EmailRequested,
                ComplianceCode = shipment.ComplianceCode
            };
        }
    }
}
