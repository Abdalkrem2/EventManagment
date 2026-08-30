using EventManagement.API.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EventManagement.API.Helpers
{
    public class JwtHelper
    {
        private readonly IConfiguration _configuration;//هي الواجهة اللي بتقرأ من خلالها أي إعداد خارجي — أهمها appsettings.json
        public JwtHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public (string Token, DateTime ExpiresAt) GenerateToken(ApplicationUser user, IList<string> roles)
        {
            // 1. الـ Claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email!), //Null-Forgiving Operator !
                new Claim("FullName", user.FullName)
            };

           
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            // 2. مفتاح التوقيع
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expiresAt = DateTime.UtcNow.AddMinutes(
                Convert.ToDouble(_configuration["Jwt:ExpiryInMinutes"]));

            // 3. بناء التوكن
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            // 4. التحويل لنص
            return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
        }
    }
}
