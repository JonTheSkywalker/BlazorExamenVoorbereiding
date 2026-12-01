using BlazorExamenVoorbereiding.DataContext;
using BlazorExamenVoorbereiding.Models.Accounts;
using Microsoft.EntityFrameworkCore;

namespace BlazorExamenVoorbereiding.Services.Authentications
{
    public interface IPasswordHistoryService
    {
        Task<PasswordHistory> GetPasswordHistoryByUserId(Guid userId);
        Task<PasswordHistory> CreatePasswordHistory(PasswordHistory passwordHistory);

        Task<PasswordHistory> SetPasswordHistoryFalse(Guid UserId);
    }


    public class PasswordHistoryService(AppDataContext _db) : IPasswordHistoryService
    {

        //get password history by user id
        public async Task<PasswordHistory> GetPasswordHistoryByUserId(Guid userId)
        {
            var passwordHistory = await _db.PasswordHistories
                .Where(ph => ph.UserId == userId && ph.IsActive == true)
                .OrderByDescending(ph => ph.CreatedAt)
                .FirstOrDefaultAsync();

            return passwordHistory;
        }

        //set all password history to false for a user
        public async Task<PasswordHistory> SetPasswordHistoryFalse(Guid UserId)
        {
            var passwordHistory = await _db.PasswordHistories
                .Where(ph => ph.UserId == UserId && ph.IsActive == true)
                .ToListAsync();
            foreach (var ph in passwordHistory)
            {
                ph.IsActive = false;
            }
            await _db.SaveChangesAsync();
            return passwordHistory.FirstOrDefault();
        }

        //create password history
        public async Task<PasswordHistory> CreatePasswordHistory(PasswordHistory passwordHistory)
        {
            await SetPasswordHistoryFalse(passwordHistory.UserId);

            _db.PasswordHistories.Add(passwordHistory);
            await _db.SaveChangesAsync();
            return passwordHistory;
        }

    }
}
