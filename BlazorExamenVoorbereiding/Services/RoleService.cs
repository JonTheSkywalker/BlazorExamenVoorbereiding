using BlazorExamenVoorbereiding.DataContext;
using BlazorExamenVoorbereiding.Models.Accounts;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Utilities;

namespace BlazorExamenVoorbereiding.Services
{

    public interface IRoleService
    {
        Task<Role> ReadByName(string roleName);
        Task<Role> Create(Role role);
        Task<Role> Update(Guid id, Role role);
        Task<List<Role>> ReadAll();
        Task<bool> Delete(Guid id);
        Task<Role> ReadById(Guid id);
    }
    public class RoleService(AppDataContext db) : IRoleService
    {

        private readonly AppDataContext _db = db;


        public async Task<Role> ReadByName(string roleName)
        {
            //var role = await _db.Roles.FirstOrDefaultAsync(r => r.name == roleName);
            //if (role != null) return role;
            //throw new Exception("Role not found");
            return null;
        }

        public async Task<Role> Create(Role role)
        {
            var existingRoles = await _db.Roles
                .FirstOrDefaultAsync(a => a.Name == role.Name);

            if (existingRoles != null)
            {
                throw new InvalidOperationException("OperaHouseFacilities_Exists");
            }

            var newRole = new Role
            {
                Name = role.Name,
            };

            _db.Roles.Add(newRole);
            await _db.SaveChangesAsync();

            return newRole;
        }

        public async Task<Role> Update(Guid id, Role command)
        {
            var existingRoles = await _db.Roles
                .FirstOrDefaultAsync(a => a.Id == id);

            if (existingRoles == null)
                throw new KeyNotFoundException("Role_Not_Found");

            existingRoles.Name = command.Name;

            await _db.SaveChangesAsync();

            return existingRoles;
        }

        public async Task<List<Role>> ReadAll()
        {
            var roles = await _db.Roles
                .Select(r => new Role
                {
                    Id = r.Id,
                    Name = r.Name,
                })
                .ToListAsync();

            return roles;
        }

        public async Task<bool> Delete(Guid id)
        {
            var existingRoles = await _db.Roles
                .FirstOrDefaultAsync(c => c.Id == id);

            if (existingRoles == null)
                throw new KeyNotFoundException("Role_Not_Found");

            _db.Roles.Remove(existingRoles);

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<Role> ReadById(Guid id)
        {
            var existingRoles = await _db.Roles
                .FirstOrDefaultAsync(a => a.Id == id);

            if (existingRoles == null)
                throw new KeyNotFoundException("Role_Not_Found");

            return new Role
            {
                Id = existingRoles.Id,
                Name = existingRoles.Name
            };
        }

    }
}
