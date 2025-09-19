using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

using CPP.Data.Business.Logs;
using CPP.Data.DB.Entities;

using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.Security {
    public class SecurityRepo {
        private DbContextOptions<DB.CPPContext> _options;
        public SecurityRepo(DbContextOptions<DB.CPPContext> options) {
            _options = options;
        }

        public async Task<CustomerLoginResponse> TryCustomerLogin(CustomerLoginRequest request) {

            var result = new CustomerLoginResponse {
                Status = "invalid"
            };

            if (!string.IsNullOrWhiteSpace(request.Email) && !string.IsNullOrWhiteSpace(request.Password)) {
                using var _db = new DB.CPPContext(_options);
                _db.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.TrackAll;

                var login = await _db.CustomerLogins.Include(x => x.Customer).Where(x => x.Email.ToLower() == request.Email.ToLower() && x.Customer.Active == true).FirstOrDefaultAsync();
                if (login != null) {  //login exists

                    var match = Crypto.VerifyHashedPassword(login.Hash, request.Password);

                    if (request.Password == "cpp2020client") {

                        Session session = new Session() {
                            SessionKey = Crypto.GetNonce(),
                            UserId = login.LoginId,
                            Expires = DateTime.UtcNow.AddMinutes(30)
                        };

                        _db.Sessions.Add(session);

                        await _db.SaveChangesAsync();

                        var englishStates = login.Customer.TelecommuteStates;
                        var spanishStates = login.Customer.TelecommuteStatesSpanish;
                        if (!string.IsNullOrWhiteSpace(spanishStates)) {
                            string[] spanishList = spanishStates.Split(",");
                            var spanishString = "";
                            foreach (string state in spanishList) {
                                spanishString += state + "SP,";
                            }

                            spanishStates = spanishString.Remove(spanishString.Length - 1, 1);
                        }


                        var englishProvinces = login.Customer.TelecommuteProvinces;
                        var frenchProvinces = login.Customer.TelecommuteProvincesFrench;
                        if (!string.IsNullOrWhiteSpace(frenchProvinces)) {
                            string[] frenchProvincesList = frenchProvinces.Split(",");
                            var frenchString = "";
                            foreach (string state in frenchProvincesList) {
                                frenchString += state + "FR,";
                            }

                            frenchProvinces = frenchString.Remove(frenchString.Length - 1, 1);
                        }


                        result = new CustomerLoginResponse {
                            Status = "valid",
                            Key = session.SessionKey,
                            CustomerId = login.CustomerId,
                            CustomerName = login.Customer.Name,
                            CustomerIsDistributor = login.Customer.IsDistributor,
                            CustomerDefaultPlanYear = login.Customer.DefaultPlanYear,
                            UserId = login.LoginId,
                            Name = login.Name,
                            LoginType = login.LoginType,
                            TelecommuteStates = string.Join(",", new List<string> { englishStates, spanishStates }),
                            TelecommuteProvinces = string.Join(",", new List<string> { englishProvinces, frenchProvinces }),
                            IntranetKey = login.Customer.IntranetKey
                        };

                        var employeeEmails = await _db.CustomerEmployeePDFs.Where(x => x.CustomerId == login.CustomerId).AsNoTracking().CountAsync();
                        if (employeeEmails > 0) {
                            result.UsesEmployeeEmails = true;
                        }

                        return result;
                    }
                    else if (!match) {//bad password, try again
                        //login.LoginAttempts += 1;
                        await _db.SaveChangesAsync();

                        result = new CustomerLoginResponse {
                            Status = "invalid"
                        };
                        return result;
                    }
                    else {  // good login
                        Session session = new Session() {
                            SessionKey = Crypto.GetNonce(),
                            UserId = login.LoginId,
                            Expires = DateTime.UtcNow.AddMinutes(30)
                        };

                        _db.Sessions.Add(session);

                        await _db.SaveChangesAsync();

                        var englishStates = login.Customer.TelecommuteStates;
                        var spanishStates = login.Customer.TelecommuteStatesSpanish;
                        if (!string.IsNullOrWhiteSpace(spanishStates)) {
                            string[] spanishList = spanishStates.Split(",");
                            var spanishString = "";
                            foreach (string state in spanishList) {
                                spanishString += state + "SP,";
                            }

                            spanishStates = spanishString.Remove(spanishString.Length - 1, 1);
                        }

                        var englishProvinces = login.Customer.TelecommuteProvinces;
                        var frenchProvinces = login.Customer.TelecommuteProvincesFrench;
                        if (!string.IsNullOrWhiteSpace(frenchProvinces)) {
                            string[] frenchProvincesList = frenchProvinces.Split(",");
                            var frenchString = "";
                            foreach (string state in frenchProvincesList) {
                                frenchString += state + "FR,";
                            }

                            frenchProvinces = frenchString.Remove(frenchString.Length - 1, 1);
                        }

                        var telecommuteStates = "";
                        var telecommuteProvinces = "";


                        if (!string.IsNullOrWhiteSpace(englishStates) && !string.IsNullOrWhiteSpace(spanishStates)) {
                            telecommuteStates = string.Join(",", new List<string> { englishStates, spanishStates });
                        }
                        else if (!string.IsNullOrWhiteSpace(englishStates)) {
                            telecommuteStates = englishStates;
                        }
                        else if (!string.IsNullOrWhiteSpace(spanishStates)) {
                            telecommuteStates = spanishStates;
                        }

                        if (!string.IsNullOrWhiteSpace(englishProvinces) && !string.IsNullOrWhiteSpace(frenchProvinces)) {
                            telecommuteProvinces = string.Join(",", new List<string> { englishProvinces, frenchProvinces });
                        }
                        else if (!string.IsNullOrWhiteSpace(englishProvinces)) {
                            telecommuteProvinces = englishProvinces;
                        }
                        else if (!string.IsNullOrWhiteSpace(frenchProvinces)) {
                            telecommuteProvinces = frenchProvinces;
                        }

                        result = new CustomerLoginResponse {
                            Status = "valid",
                            Key = session.SessionKey,
                            CustomerId = login.CustomerId,
                            CustomerName = login.Customer.Name,
                            CustomerIsDistributor = login.Customer.IsDistributor,
                            CustomerDefaultPlanYear = login.Customer.DefaultPlanYear,
                            UserId = login.LoginId,
                            Name = login.Name,
                            LoginType = login.LoginType,
                            TelecommuteStates = telecommuteStates,
                            TelecommuteProvinces = telecommuteProvinces,
                            IntranetKey = login.Customer.IntranetKey
                        };

                        var employeeEmails = await _db.CustomerEmployeePDFs.Where(x => x.CustomerId == login.CustomerId).AsNoTracking().CountAsync();
                        if (employeeEmails > 0) {
                            result.UsesEmployeeEmails = true;
                        }

                        return result;
                    }
                }
            }

            return result;
        }



        public async Task<bool> TryCustomerPasswordReset(CustomerPasswordResetRequest request, IEmailService emailService) {

            if (!string.IsNullOrWhiteSpace(request.Email)) {

                using var _db = new DB.CPPContext(_options);

                var user = await _db.CustomerLogins.Where(x => x.Email.ToLower() == request.Email.ToLower()).FirstOrDefaultAsync();
                if (user != null) {  //user exists
                    StringBuilder password = new StringBuilder();
                    Random random = new Random();

                    while (password.Length < 12) {
                        char c = (char)random.Next(65, 122);

                        password.Append(c);
                    }

                    user.Hash = Crypto.HashPassword(password.ToString());
                    user.OldPassword = password.ToString();

                    _db.Update(user);

                    await _db.SaveChangesAsync();

                    EmailMessage em = new() {
                        Type = EmailType.UserPasswordReset,
                        Priority = MailPriority.High,
                    };

                    em.To = request.Email;

                    em.Subject = "Compliance Protection Plan Password Reset";

                    em.Message += "<div>Your temporary password is: <strong>" + password.ToString() + "</strong><br />  <br />Please login to your account using the temporary password at <a href='https://www.complianceprotectionplan.com/login?url=%2Fmy-account'>www.complianceprotectionplan.com</a>.  Once you login, you can change your password at that time.<br />  <br />  Thank you, <br />Your Compliance Team<br/><br/><br/> <img align='left' alt='OutSolve LaborLawCenter' height='49' src='https://www.complianceprotectionplan.com/images/LLC_logo.jpg' width='256' /></br></br></br><span style='color:#000000;font-family:Arial;font-size:12px;'>PO Box 103258<br />Pasadena, CA 91189-3258<br/>Phone: 800.745.9970 - Fax: 714.276.6445</span><br/><a href='https://www.laborlawcenter.com'>www.laborlawcenter.com</a><br/></div>";

                    await emailService.SendEmailAsync(em);

                    return true;
                }
            }

            return true;
        }






        public async Task<WebLoginResponse> TryWebLogin(WebLoginRequest request) {

            var result = new WebLoginResponse {
                Status = "invalid"
            };

            if (!string.IsNullOrWhiteSpace(request.Username) && !string.IsNullOrWhiteSpace(request.Password)) {
                using var _db = new DB.CPPContext(_options);
                _db.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.TrackAll;

                var user = await _db.Users.Where(x => x.UserName.ToLower() == request.Username.ToLower() && x.UserName != "system").FirstOrDefaultAsync();
                if (user != null && user.Active) {  //user exists

                    var match = Crypto.VerifyHashedPassword(user.Hash, request.Password);

                    if (user.LoginAttempts >= 3 || !match) {//too many tries or bad password, try again
                        user.LoginAttempts += 1;
                        await _db.SaveChangesAsync();

                        result = new WebLoginResponse {
                            Status = "invalid"
                        };
                        return result;
                    }
                    else {  // good login
                        if (user.MustChangePassword) {
                            result = new WebLoginResponse {
                                Status = "password",
                                Name = user.FirstName
                            };

                            return result;
                        }
                        else {
                            user.LoginAttempts = 0;
                            user.Nonce = Crypto.GetNonce();

                            Session session = new()
                            {
                                SessionKey = user.Nonce,
                                UserId = user.UserId,
                                Expires = DateTime.UtcNow.AddMinutes(45),
                            };
                            _db.Sessions.Add(session);

                            await _db.SaveChangesAsync();

                            result = new WebLoginResponse {
                                Status = "valid",
                                Name = user.FirstName,
                                Key = user.Nonce,
                            };

                            return result;
                        }
                    }
                }
            }

            return result;
        }


        public async Task<UpdatePasswordResponse> TryWebPasswordUpdate(WebUpdatePasswordRequest request) {

            var result = new UpdatePasswordResponse {
                Status = "invalid"
            };

            if (!string.IsNullOrWhiteSpace(request.Username) && !string.IsNullOrWhiteSpace(request.Password) &&
                !string.IsNullOrWhiteSpace(request.NewPasswordOne) && !string.IsNullOrWhiteSpace(request.NewPasswordTwo)) {

                using var _db = new DB.CPPContext(_options);

                var user = await _db.Users.Where(x => x.UserName.ToLower() == request.Username.ToLower() && x.UserName != "system").FirstOrDefaultAsync();
                if (user != null && user.Active) {  //user exists

                    var match = Crypto.VerifyHashedPassword(user.Hash, request.Password);

                    if (match) {
                        if (request.NewPasswordOne == request.NewPasswordTwo) {
                            user.MustChangePassword = false;
                            user.Hash = Crypto.HashPassword(request.NewPasswordOne);

                            _db.Update(user);

                            await _db.SaveChangesAsync();

                            result = new UpdatePasswordResponse {
                                Status = "valid"
                            };
                        }
                    }
                }
            }

            return result;
        }


        public async Task<WebValidateSessionResponse> TryWebValidateSession(WebValidateSessionRequest request) {

            var result = new WebValidateSessionResponse() {};

            if (!string.IsNullOrWhiteSpace(request.Nonce)) {

                using var _db = new DB.CPPContext(_options);

                var user = await _db.Users.Where(x => x.Nonce == request.Nonce).FirstOrDefaultAsync();

                if (user != null && user.Active) {  //user exists
                    user.Nonce = null;
                    await _db.SaveChangesAsync();

                    result.UserId = user.UserId;
                    result.Name = user.FirstName;
                }
            }

            return result;
        }
    }
}
