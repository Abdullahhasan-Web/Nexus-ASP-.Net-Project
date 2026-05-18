using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NEXUS_SERVICE_MARKETING_SYSTEM.Data;
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;
using QuestPDF.Infrastructure;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CheckoutController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize(Roles = "Customer,Admin")]
        // View Customer Orders
        public async Task<IActionResult> MyOrders()
        {
            var email = User.Identity?.Name;
            var user = await _context.Customers
                .FirstOrDefaultAsync(u => u.Name == email || u.Email == email);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var checkouts = await _context.Checkouts
                .Where(c => c.CustomerId == user.Id)
                .Include(c => c.Order)
                    .ThenInclude(o => o.OrderItems)
                        .ThenInclude(oi => oi.Product)
                .OrderByDescending(c => c.ConfirmationDate)
                .ToListAsync();

            return View(checkouts);
        }


        [HttpPost]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            var email = User.Identity?.Name;
            var user = await _context.Customers.FirstOrDefaultAsync(u => u.Name == email || u.Email == email);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Fetch the order including its items
            var order = await _context.orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderId == orderId && o.CustomerId == user.Id);

            if (order == null || order.Status != "Pending")
            {
                TempData["Error"] = "Only pending orders can be cancelled.";
                return RedirectToAction("MyOrders");
            }

            // Mark as cancelled
            order.Status = "Cancelled";
            _context.orders.Update(order);

            // Restore items to Cart
            foreach (var item in order.OrderItems)
            {
                var existingCart = await _context.Carts
                    .FirstOrDefaultAsync(c => c.ProductId == item.ProductId && c.CustomerId == user.Id);

                if (existingCart != null)
                {
                    existingCart.StockCount += item.StockCount;
                    _context.Carts.Update(existingCart);
                }
                else
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product != null)
                    {
                        _context.Carts.Add(new tblCart
                        {
                            ProductId = item.ProductId,
                            ProductName = product.ProductName,
                            Description = product.Description,
                            StockCount = item.StockCount,
                            Price = item.Price,
                            ImagePath = product.ImagePath,
                            CustomerId = user.Id
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Order cancelled and items restored to cart.";
            return RedirectToAction("MyOrders");
        }

        public async Task<IActionResult> GenerateBill(int orderId)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var email = User.Identity?.Name;
            var user = await _context.Customers
                .FirstOrDefaultAsync(u => u.Email == email || u.Name == email);

            if (user == null)
                return RedirectToAction("Login", "Account");

            var order = await _context.orders
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.OrderId == orderId && o.CustomerId == user.Id);

            if (order == null)
                return NotFound("Order not found.");

            var taxPercent = 12.24m;
            var discountPercent = 10m; // Flat 10% discount

            var subtotal = order.OrderItems.Sum(i => i.Price * i.StockCount);
            var taxAmount = Math.Round((subtotal * taxPercent) / 100, 2);
            var discountAmount = Math.Round((subtotal * discountPercent) / 100, 2);
            var totalWithTax = subtotal + taxAmount;
            var grandTotal = Math.Round(totalWithTax - discountAmount, 2);

            var pdf = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(14));

                    page.Header().Text("NEXUS COMMUNICATION SYSTEM\nBILL RECEIPT")
                        .SemiBold().FontSize(20).AlignCenter();

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        col.Spacing(5);
                        col.Item().Text($"Customer: {order.Customer.Name}");
                        col.Item().Text($"Order Code: {order.OrderCode}");
                        col.Item().Text($"Order Date: {order.OrderDate:g}");
                        col.Item().Text("Items:");

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.ConstantColumn(60);
                                columns.ConstantColumn(60);
                                columns.ConstantColumn(80);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("Product");
                                header.Cell().Text("Qty");
                                header.Cell().Text("Price");
                                header.Cell().Text("Total");
                            });

                            foreach (var item in order.OrderItems)
                            {
                                var total = item.Price * item.StockCount;
                                table.Cell().Text(item.Product.ProductName);
                                table.Cell().Text(item.StockCount.ToString());
                                table.Cell().Text($"{item.Price:C}");
                                table.Cell().Text($"{total:C}");
                            }
                        });

                        col.Item().PaddingTop(10).Text($"Subtotal: {subtotal:C}");
                        col.Item().Text($"Tax ({taxPercent}%): {taxAmount:C}");
                        col.Item().Text($"Discount ({discountPercent}%): -{discountAmount:C}");
                        col.Item().Text($"Grand Total: {grandTotal:C}").Bold();
                    });

                    page.Footer().AlignCenter().Text("Thank you for your order!");
                });
            });

            var stream = new MemoryStream();
            pdf.GeneratePdf(stream);
            stream.Position = 0;

            return File(stream, "application/pdf", $"Bill_{order.OrderCode}.pdf");
        }


        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> ShowBill(int orderId)
        //{
        //    var email = User.Identity?.Name;
        //    var user = await _context.Customers
        //    .FirstOrDefaultAsync(u => u.Email == email || u.Name == email);
        //    if (user == null)
        //        return RedirectToAction("Login", "Account");

        //    var order = await _context.orders
        //        .Include(o => o.OrderItems)
        //            .ThenInclude(oi => oi.Product)
        //        .Include(o => o.Customer)
        //        .FirstOrDefaultAsync(o => o.OrderId == orderId && o.CustomerId == user.Id);

        //    if (order == null)
        //        return NotFound("Order not found.");

        //    return View("ShowBill", order);
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ShowBill(int orderId)
        {
            var email = User.Identity?.Name;
            var user = await _context.Customers
                .FirstOrDefaultAsync(u => u.Email == email || u.Name == email);

            if (user == null)
                return RedirectToAction("Login", "Account");

            var order = await _context.orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.OrderId == orderId && o.CustomerId == user.Id);

            if (order == null)
                return NotFound("Order not found.");

            // Optional: Set discount logic here
            ViewBag.DiscountPercent = 10; // Example: 10% discount

            return View("ShowBill", order);
        }

    }
}
