using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NEXUS_SERVICE_MARKETING_SYSTEM.Data;
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;
using System.Security.Claims;

[Authorize(Roles = "Customer,Admin")]
public class FeedbackController : Controller
{
    private readonly ApplicationDbContext _context;

    public FeedbackController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var userEmail = User.FindFirstValue(ClaimTypes.Email);
        var userRole = User.FindFirstValue(ClaimTypes.Role);

        IQueryable<Feedback> feedbacks = _context.feedbacks.Include(f => f.Customer);

        if (User.IsInRole("Customer"))
        {
            feedbacks = feedbacks.Where(f => f.Email == userEmail);
        }

        return View(feedbacks.OrderByDescending(f => f.SubmittedAt).ToList());
    }


    // GET
    public IActionResult Create()
    {
        return View();
    }

    // POST
    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public IActionResult Create(Feedback model)
    //{
    //    if (ModelState.IsValid)
    //    {
    //        // Email claim se email lein
    //        var userEmail = User.FindFirstValue(ClaimTypes.Email);

    //        if (string.IsNullOrEmpty(userEmail))
    //        {
    //            ModelState.AddModelError("", "User email not found in claims.");
    //            return View(model);
    //        }

    //        var customer = _context.Customers
    //            .FirstOrDefault(c => c.Email.ToLower() == userEmail.ToLower());

    //        if (customer != null)
    //        {
    //            model.CustomerId = customer.Id;
    //            model.Email = userEmail;
    //            model.SubmittedAt = DateTime.Now;

    //            _context.feedbacks.Add(model);
    //            _context.SaveChanges();

    //            return RedirectToAction("Index", "Customer");
    //        }

    //        ModelState.AddModelError("", "Customer not found.");
    //    }

    //    return View(model);
    //}

    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public IActionResult Create(Feedback feedback)
    //{
    //    if (ModelState.IsValid)
    //    {
    //        _context.feedbacks.Add(feedback);
    //        _context.SaveChanges();
    //        return RedirectToAction("Blog_Details", "Blog");
    //    }

    //    // If invalid, return to Blog_Details with model to preserve form state
    //    var feedbackList = _context.feedbacks
    //        .OrderByDescending(f => f.SubmittedAt)
    //        .Take(5)
    //        .ToList();

    //    var viewModel = new FeedbackViewModel
    //    {
    //        NewFeedback = feedback,
    //        FeedbackList = feedbackList
    //    };

    //    return RedirectToAction("Blog_Details", "Customer");
    //}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(FeedbackViewModel model)
    {
        if (ModelState.IsValid)
        {
            model.NewFeedback.SubmittedAt = DateTime.Now;
            _context.feedbacks.Add(model.NewFeedback);
            _context.SaveChanges();

            return RedirectToAction("Blog_Details", "Customer");
        }

        // Reload list in case of validation error
        model.FeedbackList = _context.feedbacks
            .OrderByDescending(f => f.SubmittedAt)
            .Take(5)
            .ToList();

        return View("~/Views/Customer/Blog_Details.cshtml", model);
    }

}