using System.Security.Cryptography;
using BlazorExamenVoorbereiding.DataContext;
using BlazorExamenVoorbereiding.Models.Accounts;
using BlazorExamenVoorbereiding.Services.Email;
using Microsoft.EntityFrameworkCore;

namespace BlazorExamenVoorbereiding.Services.Authentications
{
    public interface ItwofactorService
    {
        Task<bool> CheckmodeTwoFactor(Guid userId, string email);

        Task<bool> SendTwoFactorCode(Guid userId, string email);

        Task<bool> VerifyTwoFactorCode(Guid userId, string code);
    }

    public class twofactorService(AppDataContext db, IEmailService emailService) : ItwofactorService
    {
        private static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(5);

        private readonly AppDataContext _db = db;
        private readonly IEmailService _emailService = emailService;


        //Checks the users 2fa status
        public async Task<bool> CheckmodeTwoFactor(Guid userId, string email)
        {
            
            var isEnabled = await _db.IsUser2FAs.AnyAsync(u => u.UserId == userId && u.IsActive);
            if (!isEnabled)
            {
                return false;
            }

            return await SendTwoFactorCode(userId, email);
        }


        //sends the 2fa code to the users email
        public async Task<bool> SendTwoFactorCode(Guid userId, string email)
        {
            var code = await CreateTwoFactorCode(userId);

            try
            {
                await _emailService.SendTwoFactorCodeEmailAsync(email, code);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send 2FA code: {ex.Message}");
                return false;
            }
        }

        //Verifies the 2fa code entered by the user
        public async Task<bool> VerifyTwoFactorCode(Guid userId, string code)
        {
            if (!int.TryParse(code?.Trim(), out var parsedCode))
            {
                return false;
            }

            var validFrom = DateTime.UtcNow - CodeLifetime;

            var user2FA = await _db._2FAs
                .Where(u => u.UserId == userId && u.Code == parsedCode && u.IsActive && u.CreatedAt >= validFrom)
                .OrderByDescending(u => u.CreatedAt)
                .FirstOrDefaultAsync();

            if (user2FA == null)
            {
                return false;
            }

       
            user2FA.IsActive = false;
            await _db.SaveChangesAsync();

            return true;
        }

        //create f2a code 
        private async Task<string> CreateTwoFactorCode(Guid userId)
        {
            
            var oldCodes = await _db._2FAs
                .Where(u => u.UserId == userId && u.IsActive)
                .ToListAsync();
            foreach (var oldCode in oldCodes)
            {
                oldCode.IsActive = false;
            }

   
            var generatedCode = RandomNumberGenerator.GetInt32(100000, 1000000);

            _db._2FAs.Add(new _2FA
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Code = generatedCode,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            });
            await _db.SaveChangesAsync();

            return generatedCode.ToString();
        }
    }
}
