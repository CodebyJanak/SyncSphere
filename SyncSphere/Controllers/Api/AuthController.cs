using System;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;
using SyncSphere.Models.Auth;
using SyncSphere.Security;
using SyncSphere.Services;

namespace SyncSphere.Controllers.Api
{
    [RoutePrefix("api/auth")]
    [RequireHttpsApi]
    public class AuthController : ApiController
    {
        [AllowAnonymous]
        [HttpPost]
        [Route("register")]
        public async Task<IHttpActionResult> Register(RegisterRequestDto request)
        {
            if (request == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await AuthenticationService.RegisterAsync(request);
            if (user == null)
            {
                ModelState.AddModelError("Email", "An account with this email already exists.");
                return BadRequest(ModelState);
            }

            return Content(HttpStatusCode.Created, user);
        }

        [Authorize]
        [HttpPost]
        [Route("logout")]
        public async Task<IHttpActionResult> Logout()
        {
            var authorization = Request.Headers.Authorization;
            if (authorization == null || !string.Equals(authorization.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) ||
                string.IsNullOrWhiteSpace(authorization.Parameter))
            {
                return Unauthorized();
            }

            var tokenHash = TokenHashing.ComputeSha256(authorization.Parameter);
            var expiresAtUtc = DateTime.UtcNow.Add(AuthenticationSettings.AccessTokenLifetime);
            await AuthenticationService.RevokeTokenAsync(tokenHash, expiresAtUtc);
            return StatusCode(HttpStatusCode.NoContent);
        }

        [Authorize]
        [HttpGet]
        [Route("me")]
        public async Task<IHttpActionResult> Me()
        {
            var identity = User.Identity as ClaimsIdentity;
            int userId;
            if (identity == null || !int.TryParse(identity.FindFirst(ClaimTypes.NameIdentifier)?.Value, out userId))
            {
                return Unauthorized();
            }

            var user = await AuthenticationService.GetUserResponseAsync(userId);
            if (user == null)
            {
                return Unauthorized();
            }

            return Ok(user);
        }

        [Authorize]
        [HttpPost]
        [Route("change-password")]
        public async Task<IHttpActionResult> ChangePassword(ChangePasswordRequestDto request)
        {
            if (request == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var identity = User.Identity as ClaimsIdentity;
            int userId;
            if (identity == null || !int.TryParse(identity.FindFirst(ClaimTypes.NameIdentifier)?.Value, out userId))
            {
                return Unauthorized();
            }

            var result = await AuthenticationService.ChangePasswordAsync(userId, request.CurrentPassword, request.NewPassword);
            if (result == PasswordChangeResult.InvalidCurrentPassword)
            {
                ModelState.AddModelError("CurrentPassword", "The current password is incorrect.");
                return BadRequest(ModelState);
            }

            if (result == PasswordChangeResult.UserUnavailable)
            {
                return Unauthorized();
            }

            var authorization = Request.Headers.Authorization;
            if (authorization == null || !string.Equals(authorization.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) ||
                string.IsNullOrWhiteSpace(authorization.Parameter))
            {
                return Unauthorized();
            }

            var tokenHash = TokenHashing.ComputeSha256(authorization.Parameter);
            var expiresAtUtc = DateTime.UtcNow.Add(AuthenticationSettings.AccessTokenLifetime);
            await AuthenticationService.RevokeTokenAsync(tokenHash, expiresAtUtc);
            return StatusCode(HttpStatusCode.NoContent);
        }

        [ApiRoleAuthorize(Roles = "Admin")]
        [HttpGet]
        [Route("admin-check")]
        public IHttpActionResult AdminCheck()
        {
            return Ok(new { authorized = true });
        }
    }
}
