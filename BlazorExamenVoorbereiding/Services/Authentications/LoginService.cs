using BlazorExamenVoorbereiding.DataContext;
using BlazorExamenVoorbereiding.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;

namespace BlazorExamenVoorbereiding.Services.Authentications
{
    public class LoginResult
    {
        public bool IsSuccesfull { get; init; }
        public int StatusCode { get; init; }
        public Guid UserId { get; init; }
        public string Email { get; init; } = string.Empty;

        /// <summary>The JWT; only filled in on success.</summary>
        public string? Model { get; init; }
    }

    public interface ILoginService
    {
        Task<LoginResult> Login(string email, string password);
    }

    public class LoginService : ILoginService
    {
        private readonly AppDataContext _db;
        private readonly ITokenService _tokenService;
        private readonly HashingHelper _hashingUtil;




        public LoginService(AppDataContext db, ITokenService tokenService, HashingHelper hashingUtil)
        {
            _db = db;
            _tokenService = tokenService;
            _hashingUtil = hashingUtil;
        }


        public async Task<LoginResult> Login(string email, string password)
        {
            var passwordHash = _hashingUtil.Encrypt(password);

            var user = await _db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email && u.IsActive);

            if (user == null || passwordHash != user.Password)
            {
                return new LoginResult { IsSuccesfull = false, StatusCode = 401 };
            }

            return new LoginResult
            {
                IsSuccesfull = true,
                StatusCode = 200,
                UserId = user.Id,
                Email = user.Email,
                Model = _tokenService.CreateToken(user, user.Role?.Name),
            };
        }
    }
}
