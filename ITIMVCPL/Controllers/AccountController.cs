using AutoMapper;
using DAL.Models;
using ITIMVCPL.Helper;
using ITIMVCPL.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ITIMVCPL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMapper _mapper;
        private readonly EmailSetting _emailSetting;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IMapper mapper, EmailSetting emailSetting)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mapper = mapper;
            _emailSetting = emailSetting;
        }


        #region Step-0 Register (Identification)

        [HttpGet]
        public IActionResult Register()
            => View(new RegisterViewModel());

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
        {
            if (ModelState.IsValid)
            {
                var user = _mapper.Map<RegisterViewModel, ApplicationUser>(registerViewModel);
                var result = await _userManager.CreateAsync(user, registerViewModel.Password);
                if (result.Succeeded) 
                {
                   //await _userManager.AddToRoleAsync(user, "Admin"??"");
                    return RedirectToAction(nameof(Login));
                }
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(registerViewModel);
        }
        #endregion






        #region Strp 1 Authentication (LogIn)
        public IActionResult Login()
            => View();


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(loginViewModel.Email);
                if (user is not null)
                {
                    var flag = await _userManager.CheckPasswordAsync(user, loginViewModel.Password);
                    if (flag)
                    {
                        //Claim phone = new Claim("PhoneNumber", user.PhoneNumber);

                        List<Claim> claims = new List<Claim>
                        {
                            new Claim("PhoneNumbwe", user.PhoneNumber!)
                        };

                        //var result = await _signInManager.PasswordSignInAsync(user, loginViewModel.Password, loginViewModel.RememberMe, false );
                        await _signInManager.SignInWithClaimsAsync(user, loginViewModel.RememberMe, claims);

                        //if (result.Succeeded)
                        return RedirectToAction("Index", "Home");
                    }

                    //ModelState.AddModelError(string.Empty, "Password Is Not True");
                }
                ModelState.AddModelError(string.Empty, "Email Or Password  Is Not True.");
            }

            return View(loginViewModel);
        }
        #endregion




        #region SignOut
        public new async Task<IActionResult> SignOut()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
        #endregion




        #region Forget Password
        public IActionResult ForgetPassword()
            => View();


        public async Task<IActionResult> SendEmail(ForgetPasswordViewModel forgetPasswordViewModel)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(forgetPasswordViewModel.Email);
                 
                if (user is not null)
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var ResetPasswordLink = Url.Action("ResetPassword", "Account", new { email = forgetPasswordViewModel.Email, token }, Request.Scheme , Request.Host.ToString() );

                    var email = new Email()
                    {
                        Subject = "Reset Password",
                        To = user.Email!,
                        Body = ResetPasswordLink!
                    };





                    _emailSetting.SendEmail(email);
                    return RedirectToAction(nameof(CheckYourInbox));
                }
                ModelState.AddModelError(string.Empty, "Email isn't Exists ");
            }
            return View("ForgetPassword");

        }






        public IActionResult CheckYourInbox()
            => View();


        public IActionResult ResetPassword(string email, string token)
        {
            TempData["email"] = email;
            TempData["token"] = token;
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel resetPasswordViewModel)
        {
            if (ModelState.IsValid)
            {
                string? email = TempData["email"] as string;
                string? token = TempData["token"] as string;
                var user = await _userManager.FindByEmailAsync(email!);
                if (user is not null)
                {
                    var result = await _userManager.ResetPasswordAsync(user, token!, resetPasswordViewModel.NewPassword);
                    if (result.Succeeded)
                        return RedirectToAction(nameof(Login));

                }

            }
            return View(resetPasswordViewModel);
        }
        #endregion










    }
}
