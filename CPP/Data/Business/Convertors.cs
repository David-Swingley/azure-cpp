using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace CPP.Data.Business {
    public static class Converters {
        public static Users.User Convert(DB.Entities.User source) {
            if (source == null) {
                return null;
            }

            return new Users.User {
                UserId = source.UserId,
                UserName = source.UserName,
                FirstName = source.FirstName,
                LastName = source.LastName,
                Email = source.Email,
                Active = source.Active
            };
        }

        public static IEnumerable<Users.User> Convert(IEnumerable<DB.Entities.User> source) {
            if (source == null) {
                return null;
            }

            return source
                .Select(x => Convert(x));
        }

        public static Roles.Role Convert(DB.Entities.Role source) {
            if (source == null) {
                return null;
            }

            return new Roles.Role {
                RoleId = source.RoleId,
                Name = source.Name,
                UserCount = source.Users.Count
            };
        }

        public static IEnumerable<Roles.Role> Convert(IEnumerable<DB.Entities.Role> source) {
            if (source == null) {
                return null;
            }

            return source
                .Select(x => Convert(x));
        }
    }
}
