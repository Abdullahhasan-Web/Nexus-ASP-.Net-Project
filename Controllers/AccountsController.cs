using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Controllers
{
    public class AccountsController : Controller
    {
        [Authorize (Roles = "Accounts,Admin")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
