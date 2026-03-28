using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KCDemoHome1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return Challenge(
                new AuthenticationProperties { RedirectUri = Url.Action("Index", "Home") },
                OpenIdConnectDefaults.AuthenticationScheme);
        }


        public IActionResult Register()
        {
            return View();
        }

        [Authorize(Roles = "user")]
        public IActionResult UserPage()
        {
            return View();
        }

        [Authorize(Roles = "admin")]
        public IActionResult AdminPage()
        {
            return View();
        }

        public IActionResult Logout()
        {
            return SignOut(
                new AuthenticationProperties
                {
                    RedirectUri = Url.Action("Index", "Home")
                },
                CookieAuthenticationDefaults.AuthenticationScheme,
                OpenIdConnectDefaults.AuthenticationScheme);
        }

    }
}