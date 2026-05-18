using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NEXUS_SERVICE_MARKETING_SYSTEM.Data;
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Controllers
{
    public class CustomerSearchController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CustomerSearchController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: CustomerSearch
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // POST: CustomerSearch
        [HttpPost]
        public async Task<IActionResult> Index(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                ViewBag.Message = "Please enter a valid Email or Customer ID.";
                return View();
            }

            Customer customer = null;

            // Try to parse query as ID first
            if (int.TryParse(query, out int id))
            {
                customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
            }
            else
            {
                customer = await _context.Customers.FirstOrDefaultAsync(c => c.Email == query);
            }

            if (customer == null)
            {
                ViewBag.Message = "Customer not found.";
                return View();
            }

            return View("CustomerDetails", customer);
        }
    }
}