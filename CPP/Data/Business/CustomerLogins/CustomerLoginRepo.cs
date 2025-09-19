using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data.Business.Logs;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.CustomerLogins {
    public class CustomerLoginRepo {
        private readonly DbContextOptions<DB.CPPContext> _options;
        public CustomerLoginRepo(DbContextOptions<DB.CPPContext> options) {
            _options = options;
        }

        public async Task<List<CustomerLogin>> ListAsync() {
            using var _db = new DB.CPPContext(_options);

            var list = await _db.CustomerLogins
                            .Include(x => x.Customer)
                            .Select(x => new CustomerLogin {
                                LoginId = x.LoginId,
                                Name = x.Name,
                                Email = x.Email,
                                LoginType = x.LoginType,
                                CustomerId = x.CustomerId,
                                SendNotifications = x.SendNotifications,
                                CustomerName = x.Customer.Name
                            }).OrderBy(x => x.Email).AsNoTracking().ToListAsync();

            return list;
        }

        public async Task<List<CustomerLogin>> SearchAsync(Generic.SearchRequest request) {

            List<CustomerLogin> results = new List<CustomerLogin>();

            if (!string.IsNullOrWhiteSpace(request.Query)) {
                using var _db = new DB.CPPContext(_options);

                //search name
                var loginQuery = _db.CustomerLogins
                                    .Include(x => x.Customer)
                                    .Where(x => EF.Functions.Like(x.Email, "%" + request.Query.Replace(" ", "%") + "%"));

                var logins = await loginQuery.Select(x => new CustomerLogin {
                    LoginId = x.LoginId,
                    Name = x.Name,
                    Email = x.Email,
                    LoginType = x.LoginType,
                    CustomerId = x.CustomerId,
                    SendNotifications = x.SendNotifications,
                    CustomerName = x.Customer.Name
                }).AsNoTracking().ToListAsync();

                results.AddRange(logins);
            }

            return results;
        }

        public async Task<CustomerLogin> GetByIdAsync(int id) {
            using var _db = new DB.CPPContext(_options);
            return await _db.CustomerLogins.Where(x => x.LoginId == id).Select(x => new CustomerLogin {
                LoginId = x.LoginId,
                    Name = x.Name,
                    Email = x.Email,
                    LoginType = x.LoginType,
                    CustomerId = x.CustomerId,
                    SendNotifications = x.SendNotifications,
                    OldPassword = x.OldPassword
            }).AsNoTracking().FirstOrDefaultAsync();
        }

        public async Task<bool> Delete(int id) {
            using var _db = new DB.CPPContext(_options);
            var login = await _db.CustomerLogins.Where(x => x.LoginId == id).FirstOrDefaultAsync();

            if (login == null) {
                return false;
            }

            _db.Remove(login);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Update(int id, JsonPatchDocument patch) {
            using var _db = new DB.CPPContext(_options);

            var login = await _db.CustomerLogins.Where(x => x.LoginId == id).FirstOrDefaultAsync();

            if (login == null) {
                return false;
            }

            var email = patch.Operations.Where(x => x.path == "/email").FirstOrDefault();
            if(email != null) {
                var existing = _db.CustomerLogins.Where(x => x.Email.ToLower() == email.value.ToString().ToLower()).FirstOrDefault();

                if (existing != null) {
                    return false;
                }
            }

            var password = patch.Operations.Where(x => x.path == "/oldPassword").FirstOrDefault();
            if (password != null) {
                login.Hash = Security.Crypto.HashPassword(password.value.ToString());
                //patch.Operations.Remove(password);
            }

            _db.Update(login);
            patch.ApplyTo(login);

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<CustomerLogin> Add(CustomerLogin item, IEmailService emailService) {
            using var _db = new DB.CPPContext(_options);

            var existing = _db.CustomerLogins.Where(x => x.Email.ToLower() == item.Email.ToLower()).FirstOrDefault();

            if (existing != null) {
                return null;
            }

            DB.Entities.CustomerLogin login = new DB.Entities.CustomerLogin() {
                Name = item.Name,
                Email = item.Email,
                CustomerId = item.CustomerId,
                LoginType = item.LoginType,
                SendNotifications = item.SendNotifications,
                Hash = Security.Crypto.HashPassword(item.OldPassword),
                OldPassword = item.OldPassword
            };

            _db.Add(login);
            await _db.SaveChangesAsync();

            EmailMessage em = new() {
                Type = EmailType.UserCreate,
            };

            em.To = login.Email;

            em.Subject = "LaborLawCenter’s Compliance Management Site Info";

            em.Message = LoginEmailTemplate.Generate(login.Email, login.OldPassword);

            await emailService.SendEmailAsync(em);

            item.LoginId = login.LoginId;
            return item;
        }
    }
}
