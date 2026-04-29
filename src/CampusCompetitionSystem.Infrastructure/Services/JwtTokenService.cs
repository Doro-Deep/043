using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using CampusCompetitionSystem.Core.Entities;

namespace CampusCompetitionSystem.Infrastructure.Services
{
    /// <summary>
    /// JWT Token 服务
    /// </summary>
    public interface IJwtTokenService
    {
        /// <summary>
        /// 生成JWT Token
        /// </summary>
        /// <param name="user">用户信息</param>
        /// <returns>Token字符串和过期时间</returns>
        (string Token, DateTime ExpiresAt) GenerateToken(User user);

        /// <summary>
        /// 验证Token并获取ClaimsPrincipal
        /// </summary>
        /// <param name="token">Token字符串</param>
        /// <returns>ClaimsPrincipal</returns>
        ClaimsPrincipal? ValidateToken(string token);

        /// <summary>
        /// 从Token中获取用户ID
        /// </summary>
        /// <param name="token">Token字符串</param>
        /// <returns>用户ID</returns>
        int? GetUserIdFromToken(string token);
    }

    /// <summary>
    /// JWT Token 服务实现
    /// </summary>
    public class JwtTokenService : IJwtTokenService
    {
        private readonly IConfiguration _configuration;
        private readonly SymmetricSecurityKey _securityKey;

        public JwtTokenService(IConfiguration configuration)
        {
            _configuration = configuration;
            var secretKey = _configuration["Jwt:SecretKey"] 
                ?? throw new InvalidOperationException("JWT SecretKey is not configured");
            _securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        }

        /// <summary>
        /// 生成JWT Token
        /// </summary>
        public (string Token, DateTime ExpiresAt) GenerateToken(User user)
        {
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];
            var expiresMinutes = int.Parse(_configuration["Jwt:ExpiresInMinutes"] ?? "120");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.GivenName, user.RealName),
                new Claim(ClaimTypes.Role, user.Role?.RoleCode ?? SystemRoles.Student),
                new Claim("RoleId", user.RoleId.ToString()),
            };

            if (!string.IsNullOrEmpty(user.Email))
            {
                claims.Add(new Claim(ClaimTypes.Email, user.Email));
            }

            var credentials = new SigningCredentials(_securityKey, SecurityAlgorithms.HmacSha256);

            var expiresAt = DateTime.Now.AddMinutes(expiresMinutes);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenString = tokenHandler.WriteToken(token);

            return (tokenString, expiresAt);
        }

        /// <summary>
        /// 验证Token并获取ClaimsPrincipal
        /// </summary>
        public ClaimsPrincipal? ValidateToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = issuer,
                ValidAudience = audience,
                IssuerSigningKey = _securityKey,
                ClockSkew = TimeSpan.Zero
            };

            try
            {
                var principal = tokenHandler.ValidateToken(token, validationParameters, out _);
                return principal;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 从Token中获取用户ID
        /// </summary>
        public int? GetUserIdFromToken(string token)
        {
            var principal = ValidateToken(token);
            if (principal == null)
                return null;

            var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
                return null;

            return userId;
        }
    }
}
