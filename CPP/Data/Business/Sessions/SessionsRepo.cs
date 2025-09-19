using System;
using System.Threading.Tasks;

using CPP.Data.Business.App;
using CPP.Data.Business.CustomerLogins;

using Microsoft.EntityFrameworkCore;

using Newtonsoft.Json;

namespace CPP.Data.Business.Sessions
{
    public class SessionRepo
    {
        private readonly DbContextOptions<DB.CPPContext> _options;

        public SessionRepo(DbContextOptions<DB.CPPContext> options)
        {
            _options = options;
        }

        public async Task<SessionUser> Validate(string key, AppType app)
        {
            if (string.IsNullOrWhiteSpace(key) || app == AppType.API)
            {
                return null;
            }

            await using var db = new DB.CPPContext(_options);

            DB.Entities.Session session = await db.Sessions
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SessionKey == key);
            if (session == null)
            {
                return null;
            }

            SessionUser sessionUser = null;

            switch (app)
            {
                case AppType.BE:
                    DB.Entities.User user = await db.Users.FirstOrDefaultAsync(u =>
                        u.UserId == session.UserId && u.Nonce == session.SessionKey);
                    if (user != null)
                    {
                        sessionUser = new SessionUser
                        {
                            Id = user.UserId,
                            Name = user.UserName,
                            Email = user.Email,
                            LoginType = CustomerLoginTypes.Admin,
                            DataJson = JsonConvert.SerializeObject(user),
                        };

                        session.Expires = DateTime.UtcNow.AddMinutes(45);
                        await db.SaveChangesAsync();
                    }

                    break;
                case AppType.FE:
                    DB.Entities.CustomerLogin login =
                        await db.CustomerLogins.FirstOrDefaultAsync(l => l.LoginId == session.UserId);
                    if (login != null)
                    {
                        sessionUser = new SessionUser
                        {
                            Id = login.LoginId,
                            Name = login.Name,
                            Email = login.Email,
                            LoginType = login.LoginType,
                            DataJson = JsonConvert.SerializeObject(login),
                        };

                        session.Expires = DateTime.UtcNow.AddMinutes(30);
                        await db.SaveChangesAsync();
                    }

                    break;
            }

            return sessionUser;
        }
    }
}
