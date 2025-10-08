using System.Security.Claims;
using DepartsCRUD.Helpers;
using DepartsCRUD.Model;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace DepartsCRUD.Controllers
{
    public class AccountController : Controller
    {
        // GET: AccountController
        public IActionResult Login()
        {
            return View(new CredentialViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(CredentialViewModel credential)
        {
            if (!ModelState.IsValid)
            {
                return View("Error", ModelStateHelper.GetErrors(ModelState));
            }

            if (credential.EmailAddress == "admin@company.com" && credential.Password == "password"
                || credential.EmailAddress == "user@company.com" && credential.Password == "password")
            {
                var claims = new List<Claim>();
                claims.Add(new Claim("Name", credential.EmailAddress));

                if (credential.EmailAddress == "admin@company.com")
                {
                    claims.Add(new Claim("Role", "Admin"));
                }
                else
                {
                    claims.Add(new Claim("Role", "User"));
                }

                var identity = new ClaimsIdentity(claims, "Cookie");
                var userPrincipal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync("Cookie", userPrincipal);
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("Error", "Invalid login attempt.");
            }
            return View(credential);

        }
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync("Cookie");

            return RedirectToAction("Index", "Home");
        }

    }
}
