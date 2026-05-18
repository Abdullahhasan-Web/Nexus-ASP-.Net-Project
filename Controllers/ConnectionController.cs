using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NEXUS_SERVICE_MARKETING_SYSTEM.Data;
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Controllers
{
    public class ConnectionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ConnectionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Connection
        public async Task<IActionResult> Index(string searchString)
        {
            var connections = _context.connections
                .Include(c => c.Customer)
                .Include(c => c.Plan)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                connections = connections.Where(c =>
                    c.ConnectionCode.Contains(searchString) ||
                    c.ConnectionType.Contains(searchString) ||
                    c.Status.Contains(searchString) ||
                    c.Customer.Name.Contains(searchString) ||
                    c.Plan.PlanName.Contains(searchString)
                );
            }

            return View(await connections.ToListAsync());
        }

        //public async Task<IActionResult> Index()
        //{
        //    var connections = _context.connections
        //                              .Include(c => c.Customer)
        //                              .Include(c => c.Plan);
        //    return View(await connections.ToListAsync());
        //}

        // GET: Connection/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var connection = await _context.connections
                .Include(c => c.Customer)
                .Include(c => c.Plan)
                .FirstOrDefaultAsync(m => m.ConnectionId == id);

            if (connection == null) return NotFound();

            return View(connection);
        }

        // GET: Connection/Create
        public IActionResult Create()
        {
            ViewBag.CustomerId = new SelectList(_context.Customers.ToList(), "Id", "Name");
            ViewBag.PlanId = new SelectList(_context.Plans.ToList(), "PlanId", "PlanName");
            return View();
        }

        // POST: Connection/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Connection connection)
        {
            //if (ModelState.IsValid)
            //{
            connection.AssignedDate = DateTime.Now;
            connection.ConnectionCode = GenerateConnectionCode();
            _context.Add(connection);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
            //}

            //ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "Name", connection.CustomerId);
            //ViewData["PlanId"] = new SelectList(_context.Plans, "PlanId", "Name", connection.PlanId);
            //return View(connection);
        }

        // GET: Connection/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var connection = await _context.connections.FindAsync(id);
            if (connection == null) return NotFound();

            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "Name", connection.CustomerId);
            ViewData["PlanId"] = new SelectList(_context.Plans, "PlanId", "Name", connection.PlanId);
            return View(connection);
        }

        // POST: Connection/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Connection connection)
        {
            if (id != connection.ConnectionId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(connection);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ConnectionExists(connection.ConnectionId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "Name", connection.CustomerId);
            ViewData["PlanId"] = new SelectList(_context.Plans, "PlanId", "Name", connection.PlanId);
            return View(connection);
        }

        // GET: Connection/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var connection = await _context.connections
                .Include(c => c.Customer)
                .Include(c => c.Plan)
                .FirstOrDefaultAsync(m => m.ConnectionId == id);

            if (connection == null) return NotFound();

            return View(connection);
        }

        // POST: Connection/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var connection = await _context.connections.FindAsync(id);
            if (connection != null)
            {
                _context.connections.Remove(connection);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ConnectionExists(int id)
        {
            return _context.connections.Any(e => e.ConnectionId == id);
        }

        private string GenerateConnectionCode()
        {
            return $"C{DateTime.Now.Ticks.ToString().Substring(5, 10)}";
        }
    }
}
