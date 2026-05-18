
using NEXUS_SERVICE_MARKETING_SYSTEM.Data;
using NEXUS_SERVICE_MARKETING_SYSTEM.Helpers;
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;
using NEXUS_SERVICE_MARKETING_SYSTEM.viewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;



namespace Dot_Net_Paratice_Project.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult AddToCart(int productId)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == productId);
            if (product == null) return NotFound();

            //Check if User is Logged in
            int? userId = null;
            if (User.Identity.IsAuthenticated)
            {
                var email = User.Identity.Name;
                var user = _context.Customers.FirstOrDefault(u => u.Name == email);
                if (user != null)
                {
                    userId = user.Id;
                    //check if product already in cart
                    var exitingCart = _context.Carts.FirstOrDefault(c => c.ProductName == product.ProductName && c.CustomerId == user.Id);
                    if (exitingCart != null)
                    {
                        exitingCart.StockCount += 1;
                        _context.Update(exitingCart);
                    }
                    else
                    {
                        var cart = new tblCart
                        {
                            ProductName = product.ProductName,
                            Description = product.Description,
                            ImagePath = product.ImagePath,
                            Price = product.Price,
                            StockCount = 1,
                            CustomerId = user.Id,
                            ProductId = product.ProductId // ✅ THIS LINE IS MISSING
                        };
                        _context.Carts.Add(cart);
                    }
                    _context.SaveChanges();
                    return RedirectToAction("Index", "ProductShop");
                }
            }
            //If user not logged in use session based cart
            //List<Cart> cartSession = HttpContext.Session.GetObjectFromJson<List<Cart>>("Cart") ?? new List<Cart>();
            var cartSession = HttpContext.Session.GetObjectFromJson<List<tblCart>>("Cart") ?? new List<tblCart>();

            var existingSessionItem = cartSession.FirstOrDefault(c => c.ProductName == product.ProductName);
            if (existingSessionItem != null)
            {
                existingSessionItem.StockCount += 1;
            }
            else
            {
                cartSession.Add(new tblCart
                {
                    ProductName = product.ProductName,
                    Description = product.Description,
                    ImagePath = product.ImagePath,
                    Price = product.Price,
                    StockCount = 1,
                    CustomerId = null,
                });
            }
            //return View();
            HttpContext.Session.SetObjectAsJson("Cart", cartSession);
            return RedirectToAction("Index", "ProductShop");
        }

        //View Cart
        public IActionResult ViewCart()
        {
            //Check If User is Logged in
            int? userId = null;
            List<tblCart> CartItem = null;

            if (User.Identity.IsAuthenticated)
            {
                var email = User.Identity.Name;
                var user = _context.Customers.FirstOrDefault(u => u.Email == email);
                if (user != null)
                {
                    userId = user.Id;

                    CartItem = _context.Carts.Where(c => c.CustomerId == userId).ToList();
                }
            }
            else
            {
                //If user is not logged in use session base cart

                CartItem = HttpContext.Session.GetObjectFromJson<List<tblCart>>("Cart") ?? new List<tblCart>();
            }
            return View(CartItem);
        }

        //Item Remove From Cart
        [HttpPost]
        public IActionResult RemoveFromCart(int cardId)
        {
            //Check If User is Logged in
            int? userId = null;
            if (User.Identity.IsAuthenticated)
            {
                var email = User.Identity.Name;
                var user = _context.Customers.FirstOrDefault(u => u.Email == email);
                if (user != null)
                {
                    userId = user.Id;
                    var CardItem = _context.Carts.FirstOrDefault(c => c.Id == cardId && c.CustomerId == userId);
                    if (CardItem != null)
                    {
                        _context.Remove(CardItem);
                        _context.SaveChanges();
                    }
                }
            }
            else
            {
                //If user is not logged in Remove session base cart

                List<tblCart> CartSession = HttpContext.Session.GetObjectFromJson<List<tblCart>>("Cart") ?? new List<tblCart>();
                var CardItem = CartSession.FirstOrDefault(c => c.Id == cardId);
                if (CardItem != null)
                {
                    CartSession.Remove(CardItem);
                    HttpContext.Session.SetObjectAsJson("Cart", CartSession);
                }
            }
            return RedirectToAction("ViewCart");
        }
        [HttpPost]
        public IActionResult IncreaseQuantity(int cardId)
        {
            var CardItem = _context.Carts.FirstOrDefault(c => c.Id == cardId);
            if (CardItem != null)
            {
                CardItem.StockCount += 1;
                _context.SaveChanges();
            }
            return RedirectToAction("ViewCart");
        }

        [HttpPost]
        public IActionResult DecreaseQuantity(int cardId)
        {
            var CardItem = _context.Carts.FirstOrDefault(c => c.Id == cardId);
            if (CardItem != null && CardItem.StockCount > 1)
            {
                CardItem.StockCount -= 1;
                _context.SaveChanges();
            }
            return RedirectToAction("ViewCart");
        }
        //[HttpGet]
        //public IActionResult Checkout()
        //{
        //    if (!User.Identity.IsAuthenticated)
        //    {
        //        return RedirectToAction("Login", "Account");
        //    }
        //    return View(new CheckoutViewModel());
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Checkout", model);
            }

            var email = User.Identity.Name;
            var user = _context.Customers.FirstOrDefault(u => u.Email == email);
            if (user == null) return RedirectToAction("Login", "Account");

            var UserId = user.Id;
            var cartItems = _context.Carts.Where(c => c.CustomerId == UserId).ToList();

            if (!cartItems.Any())
            {
                return RedirectToAction("ViewCart");
            }
            var order = new Order
            {
                CustomerId = UserId,
                OrderDate = DateTime.Now,
                OrderItems = cartItems.Select(i => new orderItem
                {
                    ProductId = _context.Products
                    .Where(p => p.ProductName == i.ProductName)
                    .Select(p => p.ProductId)
                    .FirstOrDefault(),
                    StockCount = i.StockCount,
                    Price = i.Price,
                }).ToList()
            };
            _context.orders.Add(order);
            _context.Carts.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            return RedirectToAction("OrderConfirmation");
        }

        public IActionResult OrderConfirmation()
        {
            return View();
        }
        [Authorize(Roles = "Customer,Admin")]
        //My Order in Table
        public async Task<IActionResult> MyOrders()
        {
            var email = User.Identity?.Name;
            var user = await _context.Customers.FirstOrDefaultAsync(u => u.Name == email);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cartsItems = await _context.Carts.Where(o => o.CustomerId == user.Id).Select(s => new OrderItem
            {
                ProductId = s.ProductId,
                ProductName = s.ProductName,
                StockCount = s.StockCount,
                Price = s.Price,
                img = s.ImagePath,
                desc = s.Description,
                date = DateTime.Now
            }).ToListAsync();
            return View(cartsItems);
        }
        //Cancel Order
        [HttpPost]
        public async Task<IActionResult> Sub(int productId)
        {

            var email = User.Identity?.Name;
            var user = await _context.Customers.FirstOrDefaultAsync(u => u.Name == email);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var cart = await _context.Carts.FirstOrDefaultAsync(o => o.ProductId == productId && o.CustomerId == user.Id);
            cart.StockCount = cart.StockCount - 1;
            if (cart.StockCount <= 0)
            {
                _context.Carts.Remove(cart);
            }
            else
            {
                _context.Entry(cart).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("MyOrders");
        }
        [HttpPost]
        public async Task<IActionResult> Add(int productId)
        {

            var email = User.Identity?.Name;
            var user = await _context.Customers.FirstOrDefaultAsync(u => u.Name == email);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var cart = await _context.Carts.FirstOrDefaultAsync(o => o.ProductId == productId && o.CustomerId == user.Id);
            cart.StockCount = cart.StockCount + 1;
            _context.Entry(cart).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToAction("MyOrders");
        }


        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            var email = User.Identity?.Name;
            var user = await _context.Customers.FirstOrDefaultAsync(u => u.Name == email || u.Email == email);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cartItems = await _context.Carts.Where(c => c.CustomerId == user.Id).ToListAsync();

            if (cartItems == null || !cartItems.Any())
            {
                TempData["Error"] = "Cart is empty.";
                return RedirectToAction("MyOrders");
            }

            int selectedPlanId = 1; // Placeholder

            // 1️⃣ Create Order
            var newOrder = new Order
            {
                OrderCode = Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                CustomerId = user.Id,
                PlanId = selectedPlanId,
                OrderDate = DateTime.Now,
                Status = "Pending",
                IsFeasible = false,
                ConnectionType = "Online",
                OrderItems = cartItems.Select(item => new orderItem
                {
                    ProductId = item.ProductId,
                    StockCount = item.StockCount,
                    Price = item.Price
                }).ToList()
            };

            _context.orders.Add(newOrder);
            await _context.SaveChangesAsync(); // Save order first to get OrderId

            // 2️⃣ Insert into Checkout table
            var checkout = new Checkout
            {
                OrderId = newOrder.OrderId,
                CustomerId = user.Id,
                ConfirmationDate = DateTime.Now,
                PaymentStatus = "Pending", // or "Paid" if integrated with payment
                Notes = "Checkout created at " + DateTime.Now.ToString("g")
            };

            _context.Checkouts.Add(checkout);

            // 3️⃣ Remove from Cart
            _context.Carts.RemoveRange(cartItems);

            // 4️⃣ Final Save
            await _context.SaveChangesAsync();

            TempData["Success"] = "Order placed and checkout recorded successfully!";
            return RedirectToAction("OrderConfirmation");
        }
    }


    //public IActionResult OrderConfirmation()
    //{
    //    return View();
    //}

}

