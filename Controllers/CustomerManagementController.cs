using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NEXUS_SERVICE_MARKETING_SYSTEM.Data;
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Controllers
{
    public class CustomerManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomerManagementController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index(string searchString)
        {
            var customers = from c in _context.Customers
                            select c;

            if (!string.IsNullOrEmpty(searchString))
            {
                customers = customers.Where(c =>
                    c.Name.Contains(searchString) ||
                    c.Email.Contains(searchString) ||
                    c.Role.Contains(searchString));
            }

            return View(customers.ToList());
        }
        //public IActionResult Index()
        //{
        //    var Customers = _context.Customers.ToList();
        //    return View(Customers);
        //}
        public IActionResult Create()
        {
            ViewData["Roles"] = new SelectList(new[] { "Admin", "Customer", "Retail", "Technical", "Accounts" });
            return View();

        }
        [HttpPost]
        public async Task <IActionResult> Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                // Check if user already exists
                var exist = _context.Customers.Any(u => u.Email == customer.Email);
                if (exist)
                {
                    ModelState.AddModelError("", "User already exists!");
                    ViewData["Roles"] = new SelectList(new[] { "Admin", "Customer", "Retail", "Technical", "Accounts" });
                    return View(customer);
                }
                customer.PasswordHash = HashPassword(customer.PasswordHash);
                customer.Role = "Customer"; // Default role = User
                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "CustomerManagement");
            }
            ViewData["Roles"] = new SelectList(new[] { "Admin", "Customer", "Retail", "Technical", "Accounts" });
            return RedirectToAction("Index", "CustomerManagement");
        }
        public IActionResult Edit(int id)
        {
            var customer = _context.Customers.FirstOrDefault(x => x.Id == id);
            if (customer == null)
            {
                return NotFound();
            }
            ViewData["Roles"] = new SelectList(new[] { "Admin", "Customer", "Retail", "Technical", "Accounts" },customer.Role);
            return View(customer);

        }
        [HttpPost]
        public IActionResult Edit(Customer customer)
        {
            if (ModelState.IsValid)
            {
                var exitingCustomer = _context.Customers.FirstOrDefault(u => u.Id == customer.Id);
                if (exitingCustomer == null)
                {
                    return NotFound();
                }
                exitingCustomer.Name = customer.Name;
                exitingCustomer.Email = customer.Email;
                exitingCustomer.Role = customer.Role;
                exitingCustomer.PasswordHash = HashPassword(customer.PasswordHash);
                //exitingCustomer.PasswordHash = customer.PasswordHash;

                _context.SaveChanges();
                return RedirectToAction("Index");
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
        public IActionResult Delete(int id)
        {

            var customer = _context.Customers.FirstOrDefault(x => x.Id == id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
