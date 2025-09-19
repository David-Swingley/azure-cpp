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
using System.Security.Cryptography.X509Certificates;

namespace CPP.Data.Business.Tasks {
    public class SessionsManagement {
        private DbContextOptions<DB.CPPContext> _options;
        private IEmailService _emailService;

        public SessionsManagement(DbContextOptions<DB.CPPContext> options, IEmailService email) {
            _options = options;
            _emailService = email;
        }

        public async Task<bool> ClearSessions() {
            using var _db = new DB.CPPContext(_options);

            var currentTime = DateTime.UtcNow;

            var expiredSessions = await _db.Sessions.Where(x => x.Expires < currentTime).ToListAsync();

            _db.RemoveRange(expiredSessions);
            await _db.SaveChangesAsync();

            return true;
        }

    }
}
