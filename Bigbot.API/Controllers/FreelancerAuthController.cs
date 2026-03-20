using Bigbot.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bigbot.API.Controllers
{
    [Route("api/freelancer/auth")]
    [ApiController]
    public class FreelancerAuthController : ControllerBase
    {
        private readonly IFreelancerAuthService _auth;

        public FreelancerAuthController(IFreelancerAuthService auth) => _auth = auth;

        [HttpGet("connect")]
        public IActionResult Connect([FromQuery] string appUserId)
        {
            if (string.IsNullOrWhiteSpace(appUserId))
                return BadRequest("appUserId is required.");

            var url = _auth.BuildAuthorizeUrl(appUserId);
            return Ok(new { authorizeUrl = url });
        }

        [HttpGet("callback")]
        public async Task<IActionResult> Callback(
       [FromQuery] string code,
       [FromQuery] string state, // we used appUserId as state
       CancellationToken ct)
        {
            await _auth.HandleCallbackAsync(state, code, ct);
            return Redirect("https://YOUR_ANGULAR_DOMAIN/settings/freelancer?connected=true");
        }
    }
}
