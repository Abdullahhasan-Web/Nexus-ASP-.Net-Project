using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NEXUS_SERVICE_MARKETING_SYSTEM.Data;
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;
//using X.PagedList.Extensions;
namespace NEXUS_SERVICE_MARKETING_SYSTEM.Controllers
{
    [Authorize(Roles = "Admin,Retail,Technical")]

    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        //// GET: Order/Create
        //public IActionResult Create()
        //{
        //    ViewBag.Plans = _context.Plans.ToList();
        //    ViewBag.Connection = _context.connections.ToList();
        //    return View();
        //}
        // GET: Order/AdminOrders

        //public async Task<IActionResult> Index()
        //{
        //    var orders = await _context.orders
        //        .Include(o => o.Plan)
        //        .Include(o => o.Customer)
        //        .ToListAsync();

        //    return View(orders);
        //}
        //[Authorize (Roles = "Technical")]
        public IActionResult Index(string searchString, int page = 1, int pageSize = 5)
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


        public IActionResult Create()
        {
            ViewBag.Plans = _context.Plans.ToList();

            // Extract unique ConnectionType values (e.g., Dial-up, Broadband)
            ViewBag.ConnectionTypes = _context.connections
                                               .Select(c => c.ConnectionType)
                                               .Distinct()
                                               .ToList();
            return View();
        }

        // POST: Order/Create
        [HttpPost]
        public async Task<IActionResult> Create(Order order)
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
                return RedirectToAction("Login", "Account");

            // Always set this
            ViewBag.Plans = _context.Plans.ToList();

            //if (ModelState.IsValid)
            //{
                order.CustomerId = customerId.Value;
                order.OrderDate = DateTime.Now;
                order.Status = "Pending";
                order.IsFeasible = false;
                order.OrderCode = GenerateOrderCode(order.ConnectionType);

                _context.orders.Add(order);
                await _context.SaveChangesAsync();

                TempData["Message"] = "Order placed successfully!";
                return RedirectToAction("Track", new { id = order.OrderCode });
            //}

            return View(order);
        }



        // GET: Order/Track?id=B0000000001
        public async Task<IActionResult> Track(string id)
        {
            var order = await _context.orders
                            .Include(o => o.Plan)
                            .Include(o => o.Customer)
                            .FirstOrDefaultAsync(o => o.OrderCode == id);

            if (order == null)
                return NotFound();

            return View(order);
        }
        // POST: Order/UpdateStatus/5
        [HttpPost]
        [Authorize(Roles = "Admin,Technical")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var order = await _context.orders.FindAsync(id);
            if (order == null) return NotFound();

            order.Status = status;
            _context.orders.Update(order);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // POST: Order/ToggleFeasibility/5
        [HttpPost]
        [Authorize(Roles = "Admin,Technical")]
        public async Task<IActionResult> ToggleFeasibility(int id)
        {
            var order = await _context.orders.FindAsync(id);
            if (order == null) return NotFound();

            order.IsFeasible = !order.IsFeasible;
            _context.orders.Update(order);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private string GenerateOrderCode(string type)
        {
            // Type: D (Dial-Up), B (Broadband), T (Telephone)
            string prefix = (type.ToUpper()) switch
            {
                "DIAL-UP" => "D",
                "BROADBAND" => "B",
                "TELEPHONE" => "T",
                _ => "U"
            };

            int count = _context.orders.Count() + 1;
            return prefix + count.ToString("D10"); // e.g., B0000000012
        }
    }
}