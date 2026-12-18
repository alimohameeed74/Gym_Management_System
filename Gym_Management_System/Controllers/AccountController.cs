using Gym_Management_System.Entities.Identity;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Gym_Management_System.MailHelpers;

namespace Gym_Management_System.Controllers
{

    public class AccountController : Controller


    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMailService _mailService;

        public AccountController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IMailService mailService)
        {
           _userManager = userManager;
            _signInManager = signInManager;
            _mailService = mailService;
        }
        [HttpGet,AllowAnonymous]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost,ValidateAntiForgeryToken, AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel data)
        {
            if (!ModelState.IsValid)
            {
                return View(data);
            }
            var user = await _userManager.FindByEmailAsync(data.Email);
            if(user is not null)
            {
                var result = await _signInManager.PasswordSignInAsync(user, data.Password, data.RememberMe,
                 lockoutOnFailure: true);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Account Locked out, Please Try Again Later.");
                    return View(data);
                }
            }
                ModelState.AddModelError(string.Empty, "Invalid Email or Password");
                return View(data);  
        }

        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet,AllowAnonymous]
        public IActionResult ForgetPassword()
        {
            return View();
        }
        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel data)
        {
            if (!ModelState.IsValid) return View(data);
            var user = await _userManager.FindByEmailAsync(data.Email);
            if(user is not null) {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resetLink = Url.Action("ResetPassword", "Account",
                    new { email = data.Email, token }, Request.Scheme);

                // Mail Service
                await _mailService.SendEmail(new Email
                {
                    To = data.Email,
                    Subject = "Reset your password",
                    Body =EmailTemplates.ResetPassword(user.FirstName,resetLink!)

                });

            }
            return RedirectToAction(nameof(CheckYourInbox));
        }

        [HttpGet,AllowAnonymous]
        public IActionResult CheckYourInbox()
        {
            return View();
        }

        [HttpGet,AllowAnonymous]
        public IActionResult ResetPassword([FromQuery] string email, [FromQuery] string token)
        {
            var model = new ResetPasswordViewModel()
            {
                Email = email,
                Token = token
            };
            return View(model);
        }
    }
}
