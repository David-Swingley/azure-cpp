using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using System.Net.Mail;
using System.IO;
using System.Globalization;
using CsvHelper;
using CPP.Data.Business.Users;
using CPP.Data.DB.Entities;
using System.Security.Cryptography;
using System.Threading;

namespace CPP.Data.Business.Tasks {
    public class DemoAccount {
        private DbContextOptions<DB.CPPContext> _options;
        private IEmailService _emailService;

        public DemoAccount(DbContextOptions<DB.CPPContext> options, IEmailService email) {
            _options = options;
            _emailService = email;
        }

        public async Task<bool> Reset() {
            var currentDate = DateTime.Now;

            return await ResetPassword();
        }

        private async Task<bool> ResetPassword() {
            using var _db = new DB.CPPContext(_options);

            var login = await _db.CustomerLogins
                                    .Include(x => x.Customer)
                                    .Where(x => x.Email == "taylorj@laborlawcenter.com").FirstOrDefaultAsync();

            if (login != null) {
                var password = "llc" + GenerateRandomNo().ToString();

                login.OldPassword = password;
                login.Hash = Security.Crypto.HashPassword(password);

                login.Customer.IntranetKey = GenerateRandomString();
            }

            _db.Update(login);
            await _db.SaveChangesAsync();

            return true;
        }

        private int GenerateRandomNo() {
            int _min = 1000;
            int _max = 9999;
            Random _rdm = new Random();
            return _rdm.Next(_min, _max);
        }

        private string GenerateRandomString() {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            var stringChars = new char[8];
            var random = new Random();

            for (int i = 0; i < stringChars.Length; i++) {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            return new string(stringChars);
        }
    }
}
