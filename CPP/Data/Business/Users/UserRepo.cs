using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CPP.Data.Business.Users {
    public class UserRepo {
        private readonly DbContextOptions<DB.CPPContext> _options;
        public UserRepo(DbContextOptions<DB.CPPContext> options) {
            _options = options;
        }

        public async Task<List<User>> ListAsync() {
            using var _db = new DB.CPPContext(_options);

            var list =  await _db.Users.Include(x => x.Role).Where(x => x.UserId != 1)
                            .Select(r => new User {
                                UserId = r.UserId,
                                UserName = r.UserName,
                                FirstName = r.FirstName,
                                LastName = r.LastName,
                                Email = r.Email,
                                Active = r.Active,
                                Role = new Roles.Role {
                                    RoleId = r.Role.RoleId,
                                    Name = r.Role.Name
                                }
                            }).OrderBy(x => x.FirstName).ToListAsync();

            return list;
        }

        public async Task<List<User>> SearchAsync(Generic.SearchRequest request) {

            List<Users.User> results = new List<Users.User>();

            if (!string.IsNullOrWhiteSpace(request.Query)) {
                using var _db = new DB.CPPContext(_options);

                //search name
                var userQuery = _db.Users.Include(x => x.Role).Where(x => EF.Functions.Like(x.FirstName + " " + x.LastName, "%" + request.Query.Replace(" ", "%") + "%") && x.UserId != 1);
                var users = await userQuery.Select(r => new Users.User {
                    UserId = r.UserId,
                    UserName = r.UserName,
                    FirstName = r.FirstName,
                    LastName = r.LastName,
                    Email = r.Email,
                    Active = r.Active,
                    Role = new Roles.Role {
                        RoleId = r.Role.RoleId,
                        Name = r.Role.Name
                    }
                }).ToListAsync();
                results.AddRange(users);


                //search username
                userQuery = _db.Users.Include(x => x.Role).Where(x => EF.Functions.Like(x.UserName, "%" + request.Query.Replace(" ", "%") + "%") && x.UserId != 1);
                users = await userQuery.Select(r => new Users.User {
                    UserId = r.UserId,
                    UserName = r.UserName,
                    FirstName = r.FirstName,
                    LastName = r.LastName,
                    Email = r.Email,
                    Active = r.Active,
                    Role = new Roles.Role {
                        RoleId = r.Role.RoleId,
                        Name = r.Role.Name
                    }
                }).ToListAsync();
                results.AddRange(users);


                //search email address
                userQuery = _db.Users.Include(x => x.Role).Where(x => EF.Functions.Like(x.Email, "%" + request.Query.Replace(" ", "%") + "%") && x.UserId != 1);
                users = await userQuery.Select(r => new Users.User {
                    UserId = r.UserId,
                    UserName = r.UserName,
                    FirstName = r.FirstName,
                    LastName = r.LastName,
                    Email = r.Email,
                    Active = r.Active,
                    Role = new Roles.Role {
                        RoleId = r.Role.RoleId,
                        Name = r.Role.Name
                    }
                }).ToListAsync();
                results.AddRange(users);


                results = results
                              .GroupBy(p => p.UserId)
                              .Select(g => g.First())
                              .OrderBy(x => x.FirstName)
                              .ToList();
            }


            return results;
        }

        public async Task<User> GetByIdAsync(int id) {
            if (id == 1) //cant return system user
                return null;

            using var _db = new DB.CPPContext(_options);
            return await _db.Users.Include(x => x.Role).Where(x => x.UserId == id).Select(r => new User {
                UserId = r.UserId,
                UserName = r.UserName,
                FirstName = r.FirstName,
                LastName = r.LastName,
                Email = r.Email,
                Active = r.Active,
                RoleId = r.Role.RoleId,
                Role = new Roles.Role {
                    RoleId = r.Role.RoleId,
                    Name = r.Role.Name
                }
            }).FirstOrDefaultAsync();
        }

        public async Task<bool> Delete(int id) {
            if (id == 1) //cant return system user
                return false;

            using var _db = new DB.CPPContext(_options);
            var user = await _db.Users.Where(x => x.UserId == id).FirstOrDefaultAsync();

            if (user == null) {
                return false;
            }

            _db.Remove(user);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Update(int id, JsonPatchDocument patch) {
            if (id == 1) //cant update system user
                return false;

            using var _db = new DB.CPPContext(_options);

            var user = await _db.Users.Where(x => x.UserId == id).FirstOrDefaultAsync();

            if (user == null) {
                return false;
            }

            var password = patch.Operations.Where(x => x.path == "/newPassword").FirstOrDefault();
            if(password != null) {
                user.Hash = Security.Crypto.HashPassword(password.value.ToString());

                patch.Operations.Remove(password);
            }

            _db.Update(user);
            patch.ApplyTo(user);


            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<User> Add(User user) {
            using var _db = new DB.CPPContext(_options);

            //var tempPwd = Security.Crypto.RandomPassword();


            DB.Entities.User u = new DB.Entities.User {
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Active = user.Active,
                Email = user.Email,
                Hash = Security.Crypto.HashPassword(user.NewPassword),
                MustChangePassword = false,
                RoleId = user.RoleId,
            };

            _db.Update(u);
            await _db.SaveChangesAsync();

            user.UserId = u.UserId;
            return user;
        }


    }
}
