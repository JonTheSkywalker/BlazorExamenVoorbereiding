using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BlazorExamenVoorbereiding.Models.Accounts;
using Microsoft.IdentityModel.Tokens;

namespace BlazorExamenVoorbereiding.Services.Authentications
{
    public interface ITokenService
    {
        string CreateToken(User user, string? roleName);
    }

    public class TokenService : ITokenService
    {
        private static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(8);

        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string CreateToken(User user, string? roleName)
        {
            // same key that AddJwtBearer validates with (ServiceCollectionExtensions)
            var signingKey = _configuration["Authentication:Bearer:SigningKey"];
            if (string.IsNullOrWhiteSpace(signingKey))
            {
                throw new InvalidOperationException("Authentication:Bearer:SigningKey is not configured.");
            }

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.NameId, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };
            if (!string.IsNullOrWhiteSpace(roleName))
            {
                claims.Add(new Claim("role", roleName));
            }

            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(signingKey));
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.Add(TokenLifetime),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
