using Bigbot.Infrastructure.CustomModal;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Bigbot.API.Controllers;
using Bigbot.Infrastructure.Interfaces;

namespace Bigbot.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : BaseController
    {
        private readonly ILoginService _loginService;
        private readonly ILogger<LoginController> _logger;

        public LoginController(ILoginService loginService, ILogger<LoginController> logger)
        {
            _loginService = loginService;
            _logger = logger;

        }

        // POST api/login
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModal loginRequest)
        {
            try
            {
                _logger.LogInformation("Login API Hit ");
                // 1. Validate emailOrPhone (required, not empty or whitespace)
                if (string.IsNullOrWhiteSpace(loginRequest.email))
                {
                    return BadRequest("Enter valid email.");
                }

                loginRequest.email = loginRequest.email.Trim();

                // 2. Validate password (required, not empty)
                if (string.IsNullOrEmpty(loginRequest.Password))
                {
                    return BadRequest("Enter password.");
                }

                if (Regex.IsMatch(loginRequest.email, @"^\d+$"))
                {
                    return BadRequest("Enter valid email.");
                }

                // Proceed to call login service
                var response = _loginService.Login(loginRequest.email, loginRequest.Password);

                // 5. If login service returns null or user not found, return a consistent error message
                if (response == null)
                {
                    return BadRequest("Invalid credentials");
                }
                _logger.LogInformation("API hit successfully");
                return HandleResponse<UserModal>(response);
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex.Message);
                throw ex;
            }

        }
    }
}
