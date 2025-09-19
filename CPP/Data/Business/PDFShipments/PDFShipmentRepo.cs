using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data.Business.Locations;
using CPP.Data.Business.Logs;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.PDFShipments {
    public class PDFShipmentRepo {
        private readonly DbContextOptions<DB.CPPContext> _options;
        public PDFShipmentRepo(DbContextOptions<DB.CPPContext> options) {
            _options = options;
        }

        public async Task<List<PDFShipments.PDFShipment>> ListAsync() {
            using var _db = new DB.CPPContext(_options);

            var list = await _db.PDFShipments.Select(c => new PDFShipments.PDFShipment {
                                                        PDFShipmentId = c.PDFShipmentId,
                                                        Name = c.Name,
                                                        Description = c.Description,
                                                        CreatedDate = c.CreatedDate,
                                                        State = c.State,
                                                        EmailSent = c.EmailSent
                                                    })
                                                    .OrderByDescending(x => x.CreatedDate)
                                                    .AsNoTracking()
                                                    .ToListAsync();

            return list;
        }


        public async Task<List<PDFShipments.PDFShipment>> SearchAsync(Generic.SearchRequest request) {

            List<PDFShipments.PDFShipment> results = new List<PDFShipments.PDFShipment>();

            if (!string.IsNullOrWhiteSpace(request.Query)) {
                using var _db = new DB.CPPContext(_options);

                results = await _db.PDFShipments.Select(c => new PDFShipments.PDFShipment {
                    PDFShipmentId = c.PDFShipmentId,
                    Name = c.Name,
                    Description = c.Description,
                    CreatedDate = c.CreatedDate,
                    State = c.State,
                    EmailSent = c.EmailSent
                })
                .Where(x => EF.Functions.Like(x.Name, "%" + request.Query.Replace(" ", "%") + "%"))
                .OrderByDescending(x => x.CreatedDate)
                .AsNoTracking()
                .ToListAsync();
            }


            return results;
        }

        public async Task<PDFShipments.PDFShipment> GetByIdAsync(long id) {
            using var _db = new DB.CPPContext(_options);

            var cQuery = _db.PDFShipments
                        .AsQueryable();

            cQuery = cQuery.Where(x => x.PDFShipmentId == id);

            var c = await cQuery
                    .Select(c => new PDFShipments.PDFShipment {
                        PDFShipmentId = c.PDFShipmentId,
                        Name = c.Name,
                        Description = c.Description,
                        CreatedDate = c.CreatedDate,
                        State = c.State,
                        EmailSent = c.EmailSent
                    })
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

            if (c == null)
                return null;

            return c;
        }


        public async Task<PDFShipments.PDFShipment> GetWithEmailByIdAsync(long id) {
            using var _db = new DB.CPPContext(_options);

            var cQuery = _db.PDFShipments
                        .AsQueryable();

            cQuery = cQuery.Where(x => x.PDFShipmentId == id);

            var c = await cQuery
                    .Select(c => new PDFShipments.PDFShipment {
                        PDFShipmentId = c.PDFShipmentId,
                        Name = c.Name,
                        Description = c.Description,
                        CreatedDate = c.CreatedDate,
                        State = c.State,
                        EmailSent = c.EmailSent,
                        EmailTemplate = c.EmailTemplate
                    })
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

            if (c == null)
                return null;

            return c;
        }





        public async Task<bool> SendEmail(int pdfShipmentId, IEmailService _emailService) {
            using var _db = new DB.CPPContext(_options);

            var cQuery = _db.PDFShipments
                        .AsQueryable();

            cQuery = cQuery.Where(x => x.PDFShipmentId == pdfShipmentId);

            var shipment = await cQuery.FirstOrDefaultAsync();

            if (shipment == null)
                return false;

            List<string> emails = new List<string>();

            var customers = await _db.Customers
                .Include(c => c.CustomerLogins)
                .Include(c => c.Locations.Where(l => l.LocationType == LocationType.Physical.ToInt() && l.Status == 2))
                .Where(c => c.Active &&
                            EF.Functions.Like(c.TelecommuteStates, "%" + shipment.State + "%") &&
                            c.Locations.Count > 0)
                .AsNoTracking()
                .ToListAsync();


            foreach (var c in customers) {
                var emailList = c.CustomerLogins.Where(x => x.SendNotifications == true).ToList();

                foreach (var l in emailList) {
                    if (!emails.Contains(l.Email)) {
                        emails.Add(l.Email);
                    }
                }
            }


            foreach (var email in emails) {

                EmailMessage em = new() {
                    Type = EmailType.PdfUpdate,
                };
                    
                em.To = email;

                em.Subject = "PDF File Update";
                    
                em.Message = "<style>p {margin: 0;padding: 0;}</style>";
                em.Message += shipment.EmailTemplate;

                await _emailService.SendEmailAsync(em);

            }

            shipment.EmailSent = true;
            _db.Update(shipment);
            await _db.SaveChangesAsync();

            return true;
        }





        public async Task<PDFShipment> Add(PDFShipment shipment) {
            using var _db = new DB.CPPContext(_options);

            var defaultTemplate = "<p>Dear Valued Compliance Protection Plan™ Participant,</p><p><br></p><p>We wanted to inform you that<span class=\"ql-color-red\"> [ENTER STATE NAME]</span> has recently released a new<strong> mandatory</strong><span class=\"ql-color-red\"> [ENTER POSTER NAME]</span>. Since this is a mandatory change, your PDF download has been updated.</p><p><br></p><ul><li>To retrieve the new<span class=\"ql-color-red\"> [ENTER STATE NAME]</span> Remote Worker's PDF, please click&nbsp;<a href=\"https://www.complianceprotectionplan.com/telecommute\" target=\"_blank\">here</a> to download the file.</li></ul><p><br></p><p><strong>You are receiving this update because you are enrolled in our remote worker product line. There is no additional cost for this update.</strong></p><p><br></p><p>To view all of your current PDFs, please log into your account at <a href=\"https://www.complianceprotectionplan.com\" target=\"_blank\">https://www.complianceprotectionplan.com</a> and go to the 'Telecoummute Resources' tab.</p><p>As always, your Compliance Team are happy to answer any questions you may have about your account or this update. Feel free to contact us any time by calling 800-745-9970 or emailing&nbsp;<a href=\"mailto:complianceservice@laborlawcenter.com\" target=\"_blank\">complianceservice@laborlawcenter.com.</a></p><p><br></p><p>Thank you for your continued business,</p><p>Your Compliance Management Team</p><p><br></p><p><br></p><p><img alt=\"OutSolve LaborLawCenter\" src=\"https://www.complianceprotectionplan.com/images/LLC_logo.jpg\" style=\"display:block\" width=\"256\" height=\"49\"></p><p>1651 E Saint Andrew Pl | Santa Ana, CA 92705</p><p>Toll-Free: 800-745-9970 | Fax: 714-276-6445</p><p>Email:&nbsp;<a href=\"mailto:complianceservice@laborlawcenter.com\" target=\"_blank\">complianceservice@laborlawcenter.com</a></p><p>Website:&nbsp;<a href=\"https://www.complianceprotectionplan.com\" target=\"_blank\">www.complianceprotectionplan.com</a></p>";

            DB.Entities.PDFShipment c = new DB.Entities.PDFShipment {
                Name = shipment.Name,
                Description = shipment.Description,
                CreatedDate = DateTime.Now,
                State = shipment.State,
                EmailSent = false,
                EmailTemplate = defaultTemplate
            };

            _db.Update(c);
            await _db.SaveChangesAsync();

            shipment.PDFShipmentId = c.PDFShipmentId;
            return shipment;
        }



        public async Task<bool> Update(int id, JsonPatchDocument patch) {

            using var _db = new DB.CPPContext(_options);

            var shipment = await _db.PDFShipments.Where(x => x.PDFShipmentId == id).FirstOrDefaultAsync();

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
            var shipment = await _db.PDFShipments.Where(x => x.PDFShipmentId == id).FirstOrDefaultAsync();

            if (shipment == null) {
                return false;
            }

            _db.Remove(shipment);
            await _db.SaveChangesAsync();

            return true;
        }
    }
}
