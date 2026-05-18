using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Controllers
{
    public class AdminController : Controller
    {
        [Authorize (Roles = "Admin")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
