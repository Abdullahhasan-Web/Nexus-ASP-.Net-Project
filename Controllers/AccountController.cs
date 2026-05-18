using System.Runtime.Intrinsics.Arm;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using NEXUS_SERVICE_MARKETING_SYSTEM.Data;
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }
        //Get: /Account/Register
        public IActionResult Register()
        {
            return View();
        }

        //Post: /Account/Register
        [HttpPost]
        public async Task <IActionResult> Register(Customer customer)
        {
            if (ModelState.IsValid)
            {
                var exits = _context.Customers.Any(u => u.Email == customer.Email);
                if (exits) 
                {
                    ModelState.AddModelError("", "User Already exits");
                    return View(customer);
                }
                customer.Name = customer.Name;
                customer.PasswordHash = HashPassword(customer.PasswordHash);
                customer.Role = "Customer"; //Deafult role = Customer
                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();
                return RedirectToAction("Login");
            }
            return View(customer);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        //Get: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        //Post: /Account/Login
        [HttpPost]
        public async Task <IActionResult> Login(string email, string password)
        {
              // Validate if email and password are filled out
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Email and Password are required.");
                return View();
            }
            string hashed = HashPassword(password);
            var customer = await _context.Customers.FirstOrDefaultAsync(u => u.Email == email);
            if (customer != null && VerifyPassword(password, customer.PasswordHash))
            {
                // Store CustomerId in Session
                HttpContext.Session.SetInt32("CustomerId", customer.Id);

                var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, customer.Name),
        new Claim(ClaimTypes.Email, customer.Email),
        new Claim(ClaimTypes.Role, customer.Role),
    };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                // Redirect based on role
                return customer.Role switch
                {
                    "Admin" => RedirectToAction("Index", "Admin"),
                    "Accounts" => RedirectToAction("Index", "Accounts"),
                    "Technical" => RedirectToAction("Index", "Technical"),
                    "Retail" => RedirectToAction("Index", "Retail"),
                    _ => RedirectToAction("Index", "Customer"),
                };
            }

            ModelState.AddModelError("", "Invalid Login Attempt");
            return View();
        }

        private bool VerifyPassword(string InputPassword, string StoredHash)
        {
            var hashofInput = HashPassword(InputPassword);
            return StringComparer.OrdinalIgnoreCase.Compare(hashofInput, StoredHash) == 0;
        }

       


        //Get : /Account/AccessDenied
        public IActionResult AccessDenied()
        {
            return View();
        }

        //Get ;/Account/Logout
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }
    }
}
