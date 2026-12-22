using System.Security.Claims;
using System;
using HeatTransferCalculation.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Practic_MPIS_AndreevaD.D_.Data;
using Practic_MPIS_AndreevaD.D_.Models;
using Microsoft.AspNetCore.Authentication;

namespace Practic_MPIS_AndreevaD.D_.Controllers
{
    public class LoginController : Controller
    {

        private readonly ILogger<LoginController> _logger;
        private readonly TeploobmenContext _context;
        private readonly HeatTransferCalculator _calculator = new HeatTransferCalculator();

        public LoginController(ILogger<LoginController> logger, TeploobmenContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == model.Email && x.Password == model.Password);

            if (user == null)
            {
                ModelState.AddModelError("user-exists", "Неверный логин или пароль");
            }
            if (!ModelState.IsValid)
            {
                return View();
            }

            await Auth(user.UserId, model.Email);

            return RedirectToAction("List", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(LoginViewModel model)
        {
            var existUser =_context.Users.FirstOrDefault(x => x.Email == model.Email);

            if (existUser != null)
            {
                ModelState.AddModelError("user-exists", "Такой пользователь уже существует");                
            }
            if (!ModelState.IsValid)
            {
                return View();
            }

            var user = new User
            {
                Email = model.Email,
                Password = model.Password
            };

            _context.Users.Add(user);

            _context.SaveChanges();

            await Auth(user.UserId, model.Email);

            return View();
        }
        private async Task Auth(int userId, string email)
        {
            var claims = new List<Claim>
            {
                new("UserId", userId.ToString()),
                new(ClaimTypes.Name, email)
            };
            var claimsIdentity = new ClaimsIdentity(claims, "Cookies");
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
