using NEXUS_SERVICE_MARKETING_SYSTEM.Data;
using Microsoft.AspNetCore.Mvc;
using NEXUS_SERVICE_MARKETING_SYSTEM.viewModels;

namespace Dot_Net_Paratice_Project.Controllers
{
    public class ProductShopController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductShopController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var products = _context.Products.OrderByDescending(p => p.ProductId).ToList();
            var plans = _context.Plans.ToList(); // Optional
            var feedbacks = _context.feedbacks.ToList(); // Optional

            var viewModel = new PlansAndFeedbackViewModel
            {
                products = products,
                Plans = plans,
                Feedbacks = feedbacks
            };

            return View("~/Views/Customer/Services.cshtml", viewModel);
        }
    }
}
