using BlazorExamenVoorbereiding.DataContext;
using BlazorExamenVoorbereiding.Models.Accounts;
using Org.BouncyCastle.Utilities;

namespace BlazorExamenVoorbereiding.Services
{

    public interface IRoleService
    {
        Task<Role> ReadByName(string roleName);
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

    }
}
