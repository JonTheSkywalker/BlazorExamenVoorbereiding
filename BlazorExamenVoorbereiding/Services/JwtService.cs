using BlazorExamenVoorbereiding.DataContext;
using BlazorExamenVoorbereiding.Models.Accounts;
using BlazorExamenVoorbereiding.Utilities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BlazorExamenVoorbereiding.Services
{
    public interface IJwtService
    {
        string CreateToken(User account);
    }
    public class JwtService(HashingHelper hashingHelper, AppDataContext context, IConfiguration configuration) : IJwtService
    {
        private readonly IConfiguration _configuration = configuration;
        private readonly HashingHelper _hashingHelper = hashingHelper;
        private readonly AppDataContext _context = context;
        public string CreateToken(User account)
        {
            var role = _context.Roles.First(r => r.Id == account.RoleId);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()),
                new Claim(ClaimTypes.Email, account.Email),
                new Claim(ClaimTypes.Role, _hashingHelper.Encrypt(role.Name))
            };

            var handler = new JwtSecurityTokenHandler();
            var token = handler.CreateToken(new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(1),

                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(
                                       SHA256.HashData(Encoding.UTF8.GetBytes(_configuration["HASHINGKEY:KEY"]!)))
                    , SecurityAlgorithms.HmacSha256)
            });
            return handler.WriteToken(token);
        }
    }
}
