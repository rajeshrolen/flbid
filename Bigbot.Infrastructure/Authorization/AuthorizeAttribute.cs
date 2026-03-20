using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Bigbot.Infrastructure.CustomModals;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using Bigbot.Core.DBModels;
using System.Security.Claims;
using Microsoft.Extensions.Logging;
using NLog;



namespace Bigbot.Infrastructure.Authorization
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly int[] _allowedRoles;
        

        public AuthorizeAttribute(params int[] roles)
        {
            _allowedRoles = roles;
            
        }
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            

            // Retrieve the token from the Authorization header (Bearer token)
            var token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            if (string.IsNullOrEmpty(token))
            {
                // No token provided
                
                context.Result = new JsonResult(new { message = "Unauthorized", StatusCode = StatusCodes.Status401Unauthorized })
                {
                    StatusCode = StatusCodes.Status401Unauthorized
                };
                return;
            }


            // Decode the JWT token and extract claims
            var user = DecodeJwtToken(token);
            if (user == null)
            {
                // not logged in
                context.Result = new JsonResult(new { message = "Unauthorized - Invalid token" }) { StatusCode = StatusCodes.Status401Unauthorized };
                return;
            }

            var logger = NLog.LogManager.Setup()
           .LoadConfigurationFromFile("NLog.config") // Load from NLog.config file explicitly
           .GetCurrentClassLogger();
            //logger.Error(user.FkRoleId + "==========================In Decode JWT Token========================");

            //if (_allowedRoles != null && !_allowedRoles.Contains(user.FkRoleId))
            //{
            //    context.Result = new JsonResult(new { message = "Forbidden - Access denied for your role" })
            //    {
            //        StatusCode = StatusCodes.Status403Forbidden
            //    };
            //    return;
            //}

            // You can store user info for use in controller via HttpContext.Items if needed
            //context.HttpContext.Items["User"] = user;

        }

        private UserResponse DecodeJwtToken(string token)
        {
            var logger = NLog.LogManager.Setup()
            .LoadConfigurationFromFile("NLog.config") // Load from NLog.config file explicitly
            .GetCurrentClassLogger();
            logger.Error( token + "==========================In Auth Attribute========================");
            //logger.LogInformation(token + " AuthorizeAttribute >>>>>>>>>>>>>>>>>>>>");
            var tokenHandler = new JwtSecurityTokenHandler();
            var jsonToken = tokenHandler.ReadToken(token) as JwtSecurityToken;

            if (jsonToken == null)
                return null;

            // Try to parse the UserId claim
            var userIdClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
            int.TryParse(userIdClaim, out int userId);

            // Try to parse the UserId claim
            //var roleIdClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == "RoleId")?.Value;
            //int.TryParse(roleIdClaim, out int roleId);

            // Try to parse the UserId claim
            //var createdByClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == "Createdby")?.Value;
            //int.TryParse(createdByClaim, out int createdBy);

            // Extract the claims from the token
            var user = new UserResponse
            {
                UserId = userId,
                Email = jsonToken?.Claims.FirstOrDefault(c => c.Type == "Email")?.Value
            };
            return user;
        }
    }
}
