using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NEXUS_SERVICE_MARKETING_SYSTEM.Data;
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;
using NEXUS_SERVICE_MARKETING_SYSTEM.viewModels;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Customer,Admin")]


        //public IActionResult Index()
        //{
        //    return View();
        //}
        public async Task<IActionResult> Index()
        {
            var model = new PlansAndFeedbackViewModel
            {
                Plans = await _context.Plans.ToListAsync(),
                Feedbacks = await _context.feedbacks.ToListAsync()
            };

            return View(model);
        }

        public async Task<IActionResult> About()
        {
            var model = new PlansAndFeedbackViewModel
            {
                Plans = await _context.Plans.ToListAsync(),
                Feedbacks = await _context.feedbacks.ToListAsync()
            };

            return View(model);
        }
        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Blog_Details()
        {
            var feedbackList = _context.feedbacks
                .OrderByDescending(f => f.SubmittedAt)
                .Take(5)
                .ToList();

            var viewModel = new FeedbackViewModel
            {
                FeedbackList = feedbackList
            };

            return View(viewModel);
        }


        public IActionResult Login()
        {
            return View();
        }
        //public async Task<IActionResult> Services()
        //{
        //    var Plans = await _context.Plans.ToListAsync();
        //    var products = _context.Products.OrderByDescending(p => p.ProductId).ToList();
        //    return View(products);
        //}
        public async Task<IActionResult> Services()
        {
            var model = new PlansAndFeedbackViewModel
            {
                Plans = await _context.Plans.ToListAsync(),
                products = _context.Products.OrderByDescending(p => p.ProductId).ToList()
            };

            return View(model);
        }
        public IActionResult SignUp()
        {
            return View();
        }
        public IActionResult Team()
        {
            return View();
        }
        public IActionResult Plans()
        {
            var plans = _context.Plans.ToList(); // Ya order/filter bhi laga sakte ho
            return View(plans); // Pass plans to view
        }
    }
}
