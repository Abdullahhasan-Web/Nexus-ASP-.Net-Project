using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NEXUS_SERVICE_MARKETING_SYSTEM.Data;
using PaymentMethod.Models;
using Stripe.Checkout;

namespace PaymentMethod.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;

        public PaymentController(IConfiguration config, ApplicationDbContext context)
        {
            _config = config;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var transactions = await _context.PaymentTransactions
                .OrderByDescending(t => t.PaymentDate)
                .ToListAsync();

            return View(transactions);
        }

        //[HttpGet]
        //public IActionResult Pay(string accountId)
        //{
        //    if (string.IsNullOrEmpty(accountId))
        //        accountId = "DEFAULT123"; // fallback if null

        //    var bill = new PaymentViewModel
        //    {
        //        CustomerName = "Abdullah Hasan",
        //        CustomerEmail = "abdullah@email.com",
        //        Amount = 10000,
        //        AccountId = accountId,
        //        Description = "Monthly Broadband Bill"
        //    };

        //    ViewBag.PublishableKey = _config["Stripe:PublishableKey"];
        //    return View(bill);
        //}
        [HttpGet]
        public IActionResult Pay(string accountId, int amount, string customerName, string customerEmail, string description)
        {
            var bill = new PaymentViewModel
            {
                CustomerName = customerName,
                CustomerEmail = customerEmail,
                Amount = amount, // already in cents
                AccountId = accountId,
                Description = description
            };

            ViewBag.PublishableKey = _config["Stripe:PublishableKey"];
            return View(bill);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCheckoutSession([FromForm] PaymentViewModel model)
        {
            try
            {
                if (string.IsNullOrEmpty(model.AccountId))
                    return BadRequest("Account ID is missing.");

                if (model.Amount <= 0)
                    return BadRequest("Invalid payment amount.");

                var options = new SessionCreateOptions
                {
                    PaymentMethodTypes = new List<string> { "card" },
                    LineItems = new List<SessionLineItemOptions>
                    {
                        new SessionLineItemOptions
                        {
                            PriceData = new SessionLineItemPriceDataOptions
                            {
                                UnitAmount = model.Amount,
                                Currency = "usd",
                                ProductData = new SessionLineItemPriceDataProductDataOptions
                                {
                                    Name = model.Description
                                }
                            },
                            Quantity = 1
                        }
                    },
                    Mode = "payment",
                    //SuccessUrl = Url.Action("Success", "Payment", new { sessionId = "{CHECKOUT_SESSION_ID}" }, Request.Scheme),

                    SuccessUrl = "https://localhost:7191/Payment/Success?sessionId={CHECKOUT_SESSION_ID}",

                    CancelUrl = Url.Action("Cancel", "Payment", null, Request.Scheme),
                    CustomerEmail = model.CustomerEmail
                };

                var service = new SessionService();
                var session = service.Create(options);

                var transaction = new PaymentTransaction
                {
                    CustomerName = model.CustomerName,
                    CustomerEmail = model.CustomerEmail,
                    AccountId = model.AccountId,
                    Amount = model.Amount,
                    Description = model.Description,
                    StripeSessionId = session.Id,
                    Status = "Pending",
                    PaymentDate = DateTime.UtcNow
                };

                _context.PaymentTransactions.Add(transaction);
                await _context.SaveChangesAsync();

                return Redirect(session.Url);
            }
            catch (Exception ex)
            {
                return Content("Stripe/DB Error: " + ex.Message + "<br><br>" + ex.StackTrace);
            }
        }

        //[HttpGet]
        //public async Task<IActionResult> Success(string sessionId)
        //{
        //    if (string.IsNullOrEmpty(sessionId))
        //        return Content("Missing session ID");

        //    var transaction = await _context.PaymentTransactions
        //        .FirstOrDefaultAsync(t => t.StripeSessionId == sessionId);

        //    //if (transaction == null)
        //    //    return Content("Transaction not found");

        //    transaction.Status = "Success";
        //    await _context.SaveChangesAsync();

        //    return View(transaction);
        //}
        [HttpGet]
        public async Task<IActionResult> Success(string sessionId)
        {
            if (string.IsNullOrEmpty(sessionId))
                return Content("Missing session ID");

            var transaction = await _context.PaymentTransactions
                .FirstOrDefaultAsync(t => t.StripeSessionId == sessionId);

            if (transaction == null)
                return Content("Transaction not found");

            // Update status to 'Success'
            transaction.Status = "Success";
            await _context.SaveChangesAsync();

            // Optional: set a success message to show in MyOrders view
            TempData["PaymentMessage"] = "Payment successful!";

            // Redirect to the MyOrders page in the Checkout controller
            return RedirectToAction("MyOrders", "Checkout");
        }

        public IActionResult Cancel()
        {
            return View();
        }
    }
}
