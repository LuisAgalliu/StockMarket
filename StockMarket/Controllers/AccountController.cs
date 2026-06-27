using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using StockMarket.Models;
using StockMarket.Services;

namespace StockMarket.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private const string XsrfKey = "XsrfId";

        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;
        private readonly ResendEmailService _emailService;

        public AccountController()
        {
            _emailService = new ResendEmailService();
        }

        public AccountController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
        {
            UserManager = userManager;
            SignInManager = signInManager;
            _emailService = new ResendEmailService();
        }

        public ApplicationSignInManager SignInManager
        {
            get
            {
                return _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
            }
            private set
            {
                _signInManager = value;
            }
        }

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email
            };

            var result = await UserManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await UserManager.AddToRoleAsync(user.Id, "User");

                var code = await UserManager.GenerateEmailConfirmationTokenAsync(user.Id);
                var encodedCode = HttpUtility.UrlEncode(code);

                var callbackUrl = Url.Action(
                    "ConfirmEmail",
                    "Account",
                    new { userId = user.Id, code = encodedCode },
                    protocol: Request.Url.Scheme);

                await _emailService.SendEmailConfirmationAsync(user.Email, callbackUrl);

                TempData["SuccessMessage"] = "Llogaria u krijua me sukses. Ju lutem kontrolloni email-in për verifikim.";
                return RedirectToAction("RegisterSuccess");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }

            return View(model);
        }

        [AllowAnonymous]
        public ActionResult RegisterSuccess()
        {
            return View();
        }

        [AllowAnonymous]
        public async Task<ActionResult> ConfirmEmail(string userId, string code)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(code))
            {
                return View("Error");
            }

            var decodedCode = HttpUtility.UrlDecode(code);
            var result = await UserManager.ConfirmEmailAsync(userId, decodedCode);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Email-i u verifikua me sukses. Tani mund të hyni.";
                return RedirectToAction("Login");
            }

            return View("Error");
        }

        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await UserManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Email ose fjalëkalim i pavlefshëm.");
                return View(model);
            }

            if (!await UserManager.IsEmailConfirmedAsync(user.Id))
            {
                ModelState.AddModelError("", "Ju duhet të verifikoni email-in para se të hyni.");
                return View(model);
            }

            var result = await SignInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                shouldLockout: false);

            switch (result)
            {
                case SignInStatus.Success:
                    return RedirectToLocal(returnUrl);

                default:
                    ModelState.AddModelError("", "Email ose fjalëkalim i pavlefshëm.");
                    return View(model);
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ExternalLogin(string provider, string returnUrl)
        {
            return new ChallengeResult(provider, Url.Action("ExternalLoginCallback", "Account", new { returnUrl }));
        }

        [AllowAnonymous]
        public async Task<ActionResult> ExternalLoginCallback(string returnUrl)
        {
            var loginInfo = await AuthenticationManager.GetExternalLoginInfoAsync();

            if (loginInfo == null)
            {
                TempData["ErrorMessage"] = "Google login dështoi. Ju lutem provoni përsëri.";
                return RedirectToAction("Login");
            }

            var result = await SignInManager.ExternalSignInAsync(loginInfo, isPersistent: false);

            switch (result)
            {
                case SignInStatus.Success:
                    return RedirectToLocal(returnUrl);

                case SignInStatus.LockedOut:
                    return View("Lockout");

                case SignInStatus.RequiresVerification:
                    return RedirectToAction("Login");

                case SignInStatus.Failure:
                default:
                    var user = await UserManager.FindByEmailAsync(loginInfo.Email);

                    if (user == null)
                    {
                        user = new ApplicationUser
                        {
                            UserName = loginInfo.Email,
                            Email = loginInfo.Email,
                            EmailConfirmed = true
                        };

                        var createResult = await UserManager.CreateAsync(user);

                        if (!createResult.Succeeded)
                        {
                            foreach (var error in createResult.Errors)
                            {
                                ModelState.AddModelError("", error);
                            }

                            return View("Login");
                        }

                        await UserManager.AddToRoleAsync(user.Id, "User");

                        var addLoginToNewUser = await UserManager.AddLoginAsync(user.Id, loginInfo.Login);
                        if (!addLoginToNewUser.Succeeded)
                        {
                            foreach (var error in addLoginToNewUser.Errors)
                            {
                                ModelState.AddModelError("", error);
                            }

                            return View("Login");
                        }
                    }
                    else
                    {
                        var existingLogins = await UserManager.GetLoginsAsync(user.Id);
                        var alreadyLinked = existingLogins.Any(x =>
                            x.LoginProvider == loginInfo.Login.LoginProvider &&
                            x.ProviderKey == loginInfo.Login.ProviderKey);

                        if (!alreadyLinked)
                        {
                            var addLoginResult = await UserManager.AddLoginAsync(user.Id, loginInfo.Login);

                            if (!addLoginResult.Succeeded)
                            {
                                foreach (var error in addLoginResult.Errors)
                                {
                                    ModelState.AddModelError("", error);
                                }

                                return View("Login");
                            }
                        }

                        if (!user.EmailConfirmed)
                        {
                            user.EmailConfirmed = true;
                            await UserManager.UpdateAsync(user);
                        }
                    }

                    await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                    return RedirectToLocal(returnUrl);
            }
        }

        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await UserManager.FindByEmailAsync(model.Email);

            if (user == null || !(await UserManager.IsEmailConfirmedAsync(user.Id)))
            {
                return RedirectToAction("ForgotPasswordConfirmation", "Account");
            }

            var hasPassword = await UserManager.HasPasswordAsync(user.Id);
            if (!hasPassword)
            {
                TempData["SuccessMessage"] = "Kjo llogari përdor hyrje me Google. Ju lutem hyni me Google.";
                return RedirectToAction("ForgotPasswordConfirmation", "Account");
            }

            var code = await UserManager.GeneratePasswordResetTokenAsync(user.Id);
            var encodedCode = HttpUtility.UrlEncode(code);

            var callbackUrl = Url.Action(
                "ResetPassword",
                "Account",
                new { code = encodedCode, email = user.Email },
                protocol: Request.Url.Scheme);

            await _emailService.SendPasswordResetAsync(user.Email, callbackUrl);

            return RedirectToAction("ForgotPasswordConfirmation", "Account");
        }

        [AllowAnonymous]
        public ActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult ResetPassword(string code, string email)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return View("Error");
            }

            var model = new ResetPasswordViewModel
            {
                Code = code,
                Email = email
            };

            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await UserManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                return RedirectToAction("ResetPasswordConfirmation", "Account");
            }

            var decodedCode = HttpUtility.UrlDecode(model.Code);
            var result = await UserManager.ResetPasswordAsync(user.Id, decodedCode, model.Password);

            if (result.Succeeded)
            {
                return RedirectToAction("ResetPasswordConfirmation", "Account");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }

            return View(model);
        }

        [AllowAnonymous]
        public ActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return RedirectToAction("Index", "Home");
        }

        private IAuthenticationManager AuthenticationManager
        {
            get { return HttpContext.GetOwinContext().Authentication; }
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Dashboard", "Home");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_userManager != null)
                {
                    _userManager.Dispose();
                    _userManager = null;
                }

                if (_signInManager != null)
                {
                    _signInManager.Dispose();
                    _signInManager = null;
                }
            }

            base.Dispose(disposing);
        }

        internal class ChallengeResult : HttpUnauthorizedResult
        {
            public ChallengeResult(string provider, string redirectUri)
                : this(provider, redirectUri, null)
            {
            }

            public ChallengeResult(string provider, string redirectUri, string userId)
            {
                LoginProvider = provider;
                RedirectUri = redirectUri;
                UserId = userId;
            }

            public string LoginProvider { get; set; }
            public string RedirectUri { get; set; }
            public string UserId { get; set; }

            public override void ExecuteResult(ControllerContext context)
            {
                var properties = new AuthenticationProperties { RedirectUri = RedirectUri };
                if (UserId != null)
                {
                    properties.Dictionary[XsrfKey] = UserId;
                }
                context.HttpContext.GetOwinContext().Authentication.Challenge(properties, LoginProvider);
            }
        }
    }
}