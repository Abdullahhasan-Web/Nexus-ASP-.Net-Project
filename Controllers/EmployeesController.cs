using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NEXUS_SERVICE_MARKETING_SYSTEM.Data;
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;
using X.PagedList;

using Microsoft.AspNetCore.Mvc.Rendering;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Controllers
{
    [Authorize(Roles = "Admin")]

    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Employees
        //public async Task<IActionResult> Index()
        //{
        //    var applicationDbContext = _context.employees.Include(e => e.RetailShop);
        //    return View(await applicationDbContext.ToListAsync());
        //}

        //// GET: Employees/Details/5
        //public async Task<IActionResult> Details(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var employee = await _context.employees
        //        .Include(e => e.RetailShop)
        //        .FirstOrDefaultAsync(m => m.EmployeeId == id);
        //    if (employee == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(employee);
        //}
        public async Task<IActionResult> Index(string searchString, string roleFilter, int? page)
        {
            var employeesQuery = _context.employees.Include(e => e.RetailShop).AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(searchString))
            {
                employeesQuery = employeesQuery.Where(e =>
                    e.FullName.Contains(searchString) ||
                    e.Username.Contains(searchString) ||
                    e.Email.Contains(searchString));
            }

            // Filter by Role
            if (!string.IsNullOrEmpty(roleFilter))
            {
                employeesQuery = employeesQuery.Where(e => e.Role == roleFilter);
            }

            // Paging
            int pageSize = 10;
            int pageNumber = page ?? 1;

            // Role dropdown values
            var roles = await _context.employees.Select(e => e.Role).Distinct().ToListAsync();
            ViewData["RoleFilter"] = new SelectList(roles);
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentRole"] = roleFilter;

            return View(await employeesQuery.OrderBy(e => e.FullName).ToPagedListAsync(pageNumber, pageSize));
        }
        // GET: Employees/Create
        public IActionResult Create()
        {
            ViewData["RetailShopId"] = new SelectList(_context.RetailShops, "RetailShopId", "RetailShopId");
            ViewData["Roles"] = new SelectList(new[] { "Admin", "Retail", "Technical", "Accounts" });
            return View();
        }

        // POST: Employees/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmployeeId,FullName,Username,PasswordHash,Email,ContactNumber,Role,IsActive,RetailShopId,CreatedAt,LastLogin")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                employee.PasswordHash = HashPassword(employee.PasswordHash); // Plain-text ko hash karo
                employee.Role = "Customer"; // Default role
                _context.Add(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["RetailShopId"] = new SelectList(_context.RetailShops, "RetailShopId", "ShopName", employee.RetailShopId);
            ViewData["Roles"] = new SelectList(new[] { "Admin", "Retail", "Technical", "Accounts" });

            return View(employee);
        }

        // GET: Employees/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            ViewData["RetailShopId"] = new SelectList(_context.RetailShops, "RetailShopId", "ShopName", employee.RetailShopId);
            ViewData["Roles"] = new SelectList(new[] { "Admin", "Retail", "Technical", "Accounts" });
            return View(employee);
        }

        // POST: Employees/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EmployeeId,FullName,Username,PasswordHash,Email,ContactNumber,Role,IsActive,RetailShopId,CreatedAt,LastLogin")] Employee employee)
        {
            if (id != employee.EmployeeId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingEmployee = await _context.employees.AsNoTracking().FirstOrDefaultAsync(e => e.EmployeeId == id);
                    if (existingEmployee == null) return NotFound();

                    // Only hash password if it is changed
                    if (employee.PasswordHash != existingEmployee.PasswordHash)
                    {
                        employee.PasswordHash = HashPassword(employee.PasswordHash);
                    }

                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeExists(employee.EmployeeId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }


            ViewData["RetailShopId"] = new SelectList(_context.RetailShops, "RetailShopId", "RetailShopId", employee.RetailShopId);
            return View(employee);
        }
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        // GET: Employees/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.employees
                .Include(e => e.RetailShop)
                .FirstOrDefaultAsync(m => m.EmployeeId == id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // POST: Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.employees.FindAsync(id);
            if (employee != null)
            {
                _context.employees.Remove(employee);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(int id)
        {
            return _context.employees.Any(e => e.EmployeeId == id);
        }
    }
}
