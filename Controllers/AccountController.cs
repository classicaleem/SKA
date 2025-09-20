// Controllers/AccountController.cs - ULTRA SIMPLE
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SKA.Repositories;
using System.Security.Claims;

namespace SKA.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserRepository _userRepository;

        public AccountController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password, bool rememberMe = false)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Username and password are required";
                return View();
            }

            try
            {
                var isValid = await _userRepository.ValidateLoginAsync(username, password);
                if (isValid)
                {
                    var user = await _userRepository.GetByUsernameAsync(username);
                    if (user != null)
                    {
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.Name, user.Username),
                            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                            new Claim(ClaimTypes.GivenName, user.FullName ?? user.Username),
                            new Claim(ClaimTypes.Role, user.Role ?? "User"),
                            new Claim("UserId", user.UserId.ToString())
                        };

                        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                            claimsPrincipal,
                            new AuthenticationProperties
                            {
                                IsPersistent = rememberMe,
                                ExpiresUtc = DateTime.UtcNow.AddDays(rememberMe ? 30 : 1)
                            });

                        return RedirectToAction("Index", "Home");
                    }
                }

                ViewBag.Error = "Invalid username or password";
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Login failed. Please try again.";
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}

