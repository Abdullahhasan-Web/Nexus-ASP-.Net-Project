using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NEXUS_SERVICE_MARKETING_SYSTEM.Data;
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;
using X.PagedList;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Controllers
{
    [Authorize(Roles = "Retail,Admin")]
    public class RetailShopController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RetailShopController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: RetailShop
        public async Task<IActionResult> Index(string? searchString, int? page)
        {
            var query = _context.RetailShops
                .Include(r => r.City)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(r =>
                    r.ShopName.Contains(searchString) ||
                    r.Address.Contains(searchString) ||
                    r.ContactNumber.Contains(searchString) ||
                    r.Email.Contains(searchString) ||
                    r.City.CityCode.Contains(searchString));
            }

            int pageSize = 5;
            int pageNumber = page ?? 1;

            var pagedList = await query.OrderBy(r => r.ShopName).ToPagedListAsync(pageNumber, pageSize);

            ViewBag.CurrentFilter = searchString;

            return View(pagedList);
        }

        //public async Task<IActionResult> Index()
        //{
        //    var applicationDbContext = _context.RetailShops.Include(r => r.City);
        //    return View(await applicationDbContext.ToListAsync());
        //}

        // GET: RetailShop/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var retailShop = await _context.RetailShops
                .Include(r => r.City)
                .FirstOrDefaultAsync(m => m.RetailShopId == id);
            if (retailShop == null)
            {
                return NotFound();
            }

            return View(retailShop);
        }

        // GET: RetailShop/Create
        public IActionResult Create()
        {
            ViewData["CityCode"] = new SelectList(_context.Citys, "CityId", "CityCode");
            return View();
        }

        // POST: RetailShop/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RetailShopId,ShopName,Address,ContactNumber,Email,CityCode")] RetailShop retailShop)
        {
            if (ModelState.IsValid)
            {
                _context.Add(retailShop);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CityCode"] = new SelectList(_context.Citys, "CityId", "CityCode", retailShop.CityCode);
            return View(retailShop);
        }

        // GET: RetailShop/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var retailShop = await _context.RetailShops.FindAsync(id);
            if (retailShop == null)
            {
                return NotFound();
            }
            ViewData["CityCode"] = new SelectList(_context.Citys, "CityId", "CityCode", retailShop.CityCode);
            return View(retailShop);
        }

        // POST: RetailShop/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RetailShopId,ShopName,Address,ContactNumber,Email,CityCode")] RetailShop retailShop)
        {
            if (id != retailShop.RetailShopId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(retailShop);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RetailShopExists(retailShop.RetailShopId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CityCode"] = new SelectList(_context.Citys, "CityId", "CityCode", retailShop.CityCode);
            return View(retailShop);
        }

        // GET: RetailShop/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var retailShop = await _context.RetailShops
                .Include(r => r.City)
                .FirstOrDefaultAsync(m => m.RetailShopId == id);
            if (retailShop == null)
            {
                return NotFound();
            }

            return View(retailShop);
        }

        // POST: RetailShop/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var retailShop = await _context.RetailShops.FindAsync(id);
            if (retailShop != null)
            {
                _context.RetailShops.Remove(retailShop);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RetailShopExists(int id)
        {
            return _context.RetailShops.Any(e => e.RetailShopId == id);
        }
    }
}
