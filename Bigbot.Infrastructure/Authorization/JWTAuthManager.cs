using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Bigbot.Infrastructure.CustomModal;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Bigbot.Infrastructure.Authorization
{
    public class JWTAuthManager
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<JWTAuthManager> _logger;

        public JWTAuthManager(IConfiguration configuration, ILogger<JWTAuthManager> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public string GetJWT(UserModal pUser)
        {
            var lClaims = new Claim[]
            {
                new Claim(ClaimTypes.Name, pUser.UserID.ToString()),
                new Claim("UserId", pUser.UserID.ToString()),
                new Claim("Email",pUser.Email.ToString())
                //new Claim("IsSuperAdmin", pUser.IsSuperAdmin.ToString())
            }.ToList();

            return GenerateJWT(lClaims);
        }

        public string GenerateJWT(List<Claim> pClaims)
        {
            JwtSecurityTokenHandler lTokenHandler = new JwtSecurityTokenHandler();
            byte[] lKey = Encoding.ASCII.GetBytes(_configuration.GetValue<string>("Secret"));
            SecurityTokenDescriptor lTokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(pClaims),
                Expires = DateTime.UtcNow.AddDays(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(lKey), SecurityAlgorithms.HmacSha256Signature)
            };

            return lTokenHandler.WriteToken(lTokenHandler.CreateToken(lTokenDescriptor));
        }

        public string RenewToken(string pToken)
        {
            pToken = string.IsNullOrEmpty(pToken) ? null : pToken.Replace("Bearer ", "");

            JwtSecurityTokenHandler JwtSecurity = new JwtSecurityTokenHandler();
            if (pToken != null && JwtSecurity.CanReadToken(pToken))
            {
                SecurityToken securityToken;
                byte[] lKey = Encoding.ASCII.GetBytes(_configuration.GetValue<string>("Secret"));
                ClaimsPrincipal claimsPrincipal = JwtSecurity.ValidateToken(pToken, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(lKey),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = false
                }, out securityToken);
                return GenerateJWT(claimsPrincipal.Claims.ToList());
            }
            return null;
        }

        public UserModal User { get; set; }
    }
}
