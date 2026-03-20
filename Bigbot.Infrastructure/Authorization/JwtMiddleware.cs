using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Bigbot.Infrastructure.CustomModal;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace Bigbot.Infrastructure.Authorization
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly JWTAuthManager _jWTAuthManager;
        private readonly ILogger<JwtMiddleware> _logger;
        public JwtMiddleware(RequestDelegate next, IConfiguration configuration, JWTAuthManager jWTAuthManager, ILogger<JwtMiddleware> logger)
        {
            _next = next;
            _configuration = configuration;
            _jWTAuthManager = jWTAuthManager;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
          var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
           _logger.LogInformation(token + " Middleware >>>>>>>>>>>>>>>>>>>>");
            _logger.LogInformation(context.Request.Headers + " Header Middleware >>>>>>>>>>>>>>>>>>>>");
            if (token != null)
                attachUserToContext(context, token);

            _logger.LogInformation(context.Request.ToString() + " Context ----->>>>>>>>>>>>>>>>>>>>");
            await _next(context);
        }
        private void attachUserToContext(HttpContext context, string token)
        {
            try
            {
                var Secret = _configuration.GetValue<string>("Secret");

                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(Secret);
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    // set clockskew to zero so tokens expire exactly at token expiration time (instead of 5 minutes later)
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;
                var User = new UserModal();
                User.UserID = int.Parse(jwtToken.Claims.First(x => x.Type == "UserId").Value);
                User.Email = jwtToken.Claims.First(x => x.Type == "Email").Value;

                // Logging to verify user info is attached
                _logger.LogInformation($"User attached to context: {User.UserID}, {User.Email}");
                _jWTAuthManager.User = User;
                context.Request.HttpContext.Items["user"] = User;
            }
            catch (Exception ex)
            {
                // do nothing if jwt validation fails
                // user is not attached to context so request won't have access to secure routes
                Console.WriteLine(ex.Message);
            }
        }
    }
}
