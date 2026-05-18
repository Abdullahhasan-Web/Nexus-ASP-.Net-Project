using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NEXUS_SERVICE_MARKETING_SYSTEM.Data;
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Controllers
{
    public class BillingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BillingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Billing
        public async Task<IActionResult> Index()
        {
            var billings = _context.billings
                .Include(b => b.Customer)
                .Include(b => b.Plan);
            return View(await billings.ToListAsync());
        }

        // GET: Billing/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var billing = await _context.billings
                .Include(b => b.Customer)
                .Include(b => b.Plan)
                .FirstOrDefaultAsync(m => m.BillingId == id);

            if (billing == null)
                return NotFound();

            return View(billing);
        }

        // GET: Billing/Create
        public IActionResult Create()
        
        {
            ViewBag.CustomerId = new SelectList(_context.Customers.ToList(), "Id", "Name");
            ViewBag.PlanId = new SelectList(_context.Plans.ToList(), "PlanId", "PlanName");
            return View(new Billing());
        }

        // POST: Billing/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CustomerId,PlanId,BillDate,Amount,ServiceTaxPercent,IsPaid,PaidOn")] Billing billing)
        {
            if (ModelState.IsValid)
            {
                // Optional: override BillDate
                billing.BillDate = DateTime.Now;

                // Do not manually assign TotalAmount here, use computed property in model
                _context.Add(billing);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Billing record created successfully.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "FullName", billing.CustomerId);
            ViewData["PlanId"] = new SelectList(_context.Plans, "PlanId", "PlanName", billing.PlanId);
            return View(billing);
        }

        // GET: Billing/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var billing = await _context.billings.FindAsync(id);
            if (billing == null)
                return NotFound();

            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "FullName", billing.CustomerId);
            ViewData["PlanId"] = new SelectList(_context.Plans, "PlanId", "PlanName", billing.PlanId);
            return View(billing);
        }

        // POST: Billing/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BillingId,CustomerId,PlanId,BillDate,Amount,ServiceTaxPercent,IsPaid,PaidOn")] Billing billing)
        {
            if (id != billing.BillingId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(billing);
                    await _context.SaveChangesAsync();
                    TempData["Message"] = "Billing record updated.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BillingExists(billing.BillingId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "FullName", billing.CustomerId);
            ViewData["PlanId"] = new SelectList(_context.Plans, "PlanId", "PlanName", billing.PlanId);
            return View(billing);
        }

        // GET: Billing/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var billing = await _context.billings
                .Include(b => b.Customer)
                .Include(b => b.Plan)
                .FirstOrDefaultAsync(m => m.BillingId == id);

            if (billing == null)
                return NotFound();

            return View(billing);
        }

        // POST: Billing/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var billing = await _context.billings.FindAsync(id);
            if (billing != null)
            {
                _context.billings.Remove(billing);
                await _context.SaveChangesAsync();
            }

            TempData["Message"] = "Billing record deleted.";
            return RedirectToAction(nameof(Index));
        }

        private bool BillingExists(int id)
        {
            return _context.billings.Any(e => e.BillingId == id);
        }
    }
}
