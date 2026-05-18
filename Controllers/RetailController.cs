using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NEXUS_SERVICE_MARKETING_SYSTEM.Data;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Controllers
{
    public class RetailController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RetailController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize (Roles = "Retail,Admin")]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ViewRetail(string searchString, int page = 1, int pageSize = 5)
        {
            var ordersQuery = _context.orders
            .Include(o => o.Customer)
            .Include(o => o.Plan)
            .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                ordersQuery = ordersQuery.Where(o =>
                    o.OrderCode.Contains(searchString) ||
                    o.Customer.Name.Contains(searchString));
            }

            var totalRecords = ordersQuery.Count();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            var orders = ordersQuery
                .OrderByDescending(o => o.OrderDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchString = searchString;

            return View(orders);
        }

    }
}
