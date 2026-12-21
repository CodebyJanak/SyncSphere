using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using SyncSphere.Models.Auth;
using SyncSphere.Security;
using SyncSphere.Services;

namespace SyncSphere.Controllers
{
    [RequireHttpsMvc]
    public class AccountController : Controller
    {
        [AllowAnonymous]
        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            if (Request.IsAuthenticated)
            {
                return RedirectToAction("Profile");
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ReturnUrl = returnUrl;
                return View(model);
            }

            var user = await AuthenticationService.ValidateCredentialsAsync(model.Email, model.Password);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "The email or password is invalid.");
                ViewBag.ReturnUrl = returnUrl;
                return View(model);
            }

            var identity = AuthenticationService.CreateClaimsIdentity(user, CookieAuthenticationDefaults.AuthenticationType);
            HttpContext.GetOwinContext().Authentication.SignIn(
                new AuthenticationProperties { IsPersistent = model.RememberMe },
                identity);

            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Profile");
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult Register()
        {
            return View(new RegisterRequestDto());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            var user = await AuthenticationService.RegisterAsync(request);
            if (user == null)
            {
                ModelState.AddModelError("Email", "An account with this email already exists.");
                return View(request);
            }

            var authenticatedUser = await AuthenticationService.ValidateCredentialsAsync(request.Email, request.Password);
            var identity = AuthenticationService.CreateClaimsIdentity(authenticatedUser, CookieAuthenticationDefaults.AuthenticationType);
            HttpContext.GetOwinContext().Authentication.SignIn(new AuthenticationProperties { IsPersistent = false }, identity);
            return RedirectToAction("Profile");
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult> Profile()
        {
            int userId;
            if (!int.TryParse(((ClaimsIdentity)User.Identity).FindFirst(ClaimTypes.NameIdentifier)?.Value, out userId))
            {
                return new HttpUnauthorizedResult();
            }

            var user = await AuthenticationService.GetUserResponseAsync(userId);
            if (user == null)
            {
                return new HttpUnauthorizedResult();
            }

            return View(user);
        }

        [Authorize]
        [HttpGet]
        public ActionResult ChangePassword()
        {
            return View(new ChangePasswordRequestDto());
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangePassword(ChangePasswordRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            int userId;
            if (!int.TryParse(((ClaimsIdentity)User.Identity).FindFirst(ClaimTypes.NameIdentifier)?.Value, out userId))
            {
                return new HttpUnauthorizedResult();
            }

            var result = await AuthenticationService.ChangePasswordAsync(userId, request.CurrentPassword, request.NewPassword);
            if (result == PasswordChangeResult.InvalidCurrentPassword)
            {
                ModelState.AddModelError("CurrentPassword", "The current password is incorrect.");
                return View(request);
            }

            if (result == PasswordChangeResult.UserUnavailable)
            {
                return new HttpUnauthorizedResult();
            }

            HttpContext.GetOwinContext().Authentication.SignOut(CookieAuthenticationDefaults.AuthenticationType);
            return RedirectToAction("Login");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            HttpContext.GetOwinContext().Authentication.SignOut(CookieAuthenticationDefaults.AuthenticationType);
            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult AccessDenied()
        {
            return View();
        }
    }
}
