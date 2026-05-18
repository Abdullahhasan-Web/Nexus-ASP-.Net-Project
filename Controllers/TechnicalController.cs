using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NEXUS_SERVICE_MARKETING_SYSTEM.Data;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Controllers
{
 
    public class TechnicalController : Controller
    {


        private readonly ApplicationDbContext _context;
        public TechnicalController(ApplicationDbContext context)
        {

            this._context = context;
        

        }




        [Authorize(Roles = "Technical,Admin")]

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ViewProduct(int page = 1, int pagesize = 5)
        {
            var totalProducts = _context.Products.Count();
            var products = _context.Products.OrderByDescending(p => p.ProductId)
           .Skip((page - 1) * pagesize)//Skip previous page
           .Take(pagesize)//Take only the requried number
        .ToList();

            ViewData["CurrentPage"] = page;
            ViewData["TotalPage"] = (int)Math.Ceiling((double)totalProducts / pagesize);

            return View(products);
        }
    }
}
