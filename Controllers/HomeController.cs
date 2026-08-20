using System.Diagnostics;
using System.Security.Claims;
using INFass1.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace INFass1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        // GET: /Home/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Home/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // TODO: add real authentication logic here (check against database)
            // For now, we'll just accept any login and sign them in

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, model.Email),
                new Claim(ClaimTypes.Name, model.Email)
            };

            var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            await HttpContext.SignInAsync("CookieAuth", claimsPrincipal);

            return RedirectToAction("Index");
        }

        // GET: /Home/Logout
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Login");
        }

        // GET: /Home/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Home/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            TempData["InsertQuery"] = model.ToInsertSqlQuery();
            return View(model);
        }

        // GET home of the update
        [HttpGet]
        public IActionResult Update()
        {
            var currentEmail = User.Identity?.Name ?? string.Empty;
            var model = new RegisterViewModel
            {
                Email = currentEmail
            };
            return View(model);
        }

        // POST home of the update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Always use the currently logged-in user's email as the WHERE condition
            var currentEmail = User.Identity?.Name ?? string.Empty;
            TempData["UpdateQuery"] = model.ToUpdateSqlQuery("Email", currentEmail);
            return View(model);
        }

        // POST: /Home/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int Id, string Email)
        {
            // Build the DELETE SQL query
            var deleteQuery = "DELETE FROM Users WHERE Id = " + Id + ";";
            TempData["DeleteQuery"] = deleteQuery;

            // Redirect back to Update page so the query is displayed
            var model = new RegisterViewModel
            {
                Id = Id,
                Email = Email ?? string.Empty
            };
            return View("Update", model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
