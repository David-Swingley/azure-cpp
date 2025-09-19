using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CPP.Data.Business.Roles {
    public class RoleRepo {
        private DbContextOptions<DB.CPPContext> _options;
        public RoleRepo(DbContextOptions<DB.CPPContext> options) {
            _options = options;
        }

        public async Task<List<Role>> ListAsync() {
            using var _db = new DB.CPPContext(_options);

            var list =  await _db.Roles
                                .Include(x => x.Users)
                                .Include(x => x.Dashboard)
                                .Include(x => x.Menu)
                                .Where(x => x.RoleId != 1)
                                .Select(r => new Role {
                                    RoleId = r.RoleId,
                                    Name = r.Name,
                                    Description = r.Description,
                                    UserCount = r.Users.Count,
                                    Dashboard = new Dashboards.Dashboard {
                                        Name = r.Dashboard.Name
                                    },
                                    Menu = new Menus.Menu {
                                        Name = r.Menu.Name
                                    }
                                }).OrderBy(x => x.Name).ToListAsync();

            return list;
        }

        public async Task<List<Role>> SearchAsync(Generic.SearchRequest request) {

            List<Role> results = new List<Role>();

            if (!string.IsNullOrWhiteSpace(request.Query)) {
                using var _db = new DB.CPPContext(_options);

                var roleQuery = _db.Roles
                                    .Include(x => x.Users)
                                    .Include(x => x.Dashboard)
                                    .Include(x => x.Menu)
                                    .Where(x => EF.Functions.Like(x.Name, "%" + request.Query.Replace(" ", "%") + "%") && x.RoleId != 1);
                results = await roleQuery.Select(r => new Role {
                    RoleId = r.RoleId,
                    Name = r.Name,
                    Description = r.Description,
                    UserCount = r.Users.Count,
                    Dashboard = new Dashboards.Dashboard {
                        Name = r.Dashboard.Name
                    },
                    Menu = new Menus.Menu {
                        Name = r.Menu.Name
                    }
                }).OrderBy(x => x.Name).ToListAsync();
            }

            return results;
        }

        public async Task<Role> GetByIdAsync(int id) {
            if (id == 1)  //cant return system role
                return null;

            using var _db = new DB.CPPContext(_options);
            return await _db.Roles
                                .Include(x => x.Users)
                                .Include(x => x.Dashboard)
                                .Include(x => x.Menu)
                                .Where(x => x.RoleId == id).Select(r => new Role {
                                    RoleId = r.RoleId,
                                    Name = r.Name,
                                    Description = r.Description,
                                    UserCount = r.Users.Count,
                                    DashboardId = r.DashboardId,
                                    Dashboard = new Dashboards.Dashboard {
                                        DashboardId = r.Dashboard.DashboardId,
                                        Name = r.Dashboard.Name,
                                        ViewName = r.Dashboard.ViewName
                                    },
                                    MenuId = r.MenuId,
                                    Menu = new Menus.Menu {
                                        MenuId = r.Menu.MenuId,
                                        Name = r.Menu.Name,
                                        ViewName = r.Menu.ViewName
                                    }
                                }).FirstOrDefaultAsync();
        }


        public async Task<bool> Update(int id, JsonPatchDocument patch) {
            if (id == 1) //cant update system roles
                return false;

            using var _db = new DB.CPPContext(_options);

            var role = await _db.Roles.Include(x => x.Users).Where(x => x.RoleId == id).FirstOrDefaultAsync();

            if (role == null) {
                return false;
            }

            _db.Update(role);
            patch.ApplyTo(role);
            

            await _db.SaveChangesAsync();

            return true;
        }


        public async Task<bool> Delete(int id) {
            if (id == 1) //cant delete system roles
                return false;

            using var _db = new DB.CPPContext(_options);

            var role = await _db.Roles.Include(x=> x.Users).Where(x => x.RoleId == id).FirstOrDefaultAsync();
            if(role.Users.Count > 0) { //cant delete role with a users attached
                return false;
            }

            if (role == null) {
                return false;
            }

            _db.Remove(role);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<Role> Add(Role role) {
            using var _db = new DB.CPPContext(_options);

            DB.Entities.Role r = new DB.Entities.Role {
                Name = role.Name,
                Description = role.Description,
                DashboardId = role.DashboardId,
                MenuId = role.MenuId
            };

            _db.Update(r);
            await _db.SaveChangesAsync();

            role.RoleId = r.RoleId;
            return role;
        }
    }
}
