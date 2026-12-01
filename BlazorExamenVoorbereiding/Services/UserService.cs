using BlazorExamenVoorbereiding.DataContext;
using BlazorExamenVoorbereiding.Models.Accounts;
using BlazorExamenVoorbereiding.Utilities;
using Microsoft.EntityFrameworkCore;

namespace BlazorExamenVoorbereiding.Services
{
    public interface IUserService
    {


        Task<User> GetUserById(Guid id);
        Task<List<User>> GetAllUsers();
        Task<User> UpdateUser(User user);
        Task DeleteUser(Guid id);
        Task<Role> GetUserRole(Guid userId);
        Task<User> ChangePassword(Guid userId, string newPassword);
        Task<User> GetUserByEmail(string email);

    }

    public class UserService(AppDataContext db, HashingHelper hashingUtil) : IUserService
    {
        private readonly AppDataContext _db = db;



        private readonly HashingHelper _hashingUtil = hashingUtil;




        //soft delete users
        public async Task DeleteUser(Guid id)
        {
            var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (existingUser == null) throw new Exception("User not found");

            existingUser.IsActive = false;
            await _db.SaveChangesAsync();
        }


        //update user
        public async Task<User> UpdateUser(User user)
        {
            var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
            if (existingUser == null) throw new Exception("User not found");

            if (!string.IsNullOrWhiteSpace(user.Email)) existingUser.Email = user.Email;
            if (!string.IsNullOrWhiteSpace(user.Password)) existingUser.Password = user.Password;
            if (user.RoleId != Guid.Empty) existingUser.RoleId = user.RoleId;

            await _db.SaveChangesAsync();
            return existingUser;
        }

        //change user password
        public async Task<User> ChangePassword(Guid userId, string newPassword)
        {
            var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (existingUser == null) throw new Exception("User not found");

            var encreptedPassword = _hashingUtil.Encrypt(newPassword);

            existingUser.Password = encreptedPassword;
            await _db.SaveChangesAsync();
            return existingUser;
        }

        //get user role
        public async Task<Role> GetUserRole(Guid userId)
        {
            var user = await _db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user != null) return user.Role;
            throw new Exception("User not found");
        }

        //get user by email

        public async Task<User> GetUserByEmail(string email)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user != null) return user;
            throw new Exception("Kon geen gebruiker vinden met opgegeven e-mailadres");
        }

        //get user by id
        public async Task<User> GetUserById(Guid id)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user != null) return user;
            throw new Exception("Kon geen gebruiker vinden met opgegeven ID");
        }

        //get all users
        public async Task<List<User>> GetAllUsers()
        {
            return await _db.Users.ToListAsync();
        }


    }
}
