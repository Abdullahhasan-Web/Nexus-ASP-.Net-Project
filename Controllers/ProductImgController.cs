using NEXUS_SERVICE_MARKETING_SYSTEM.Data;
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using NEXUS_SERVICE_MARKETING_SYSTEM.Data;
using NEXUS_SERVICE_MARKETING_SYSTEM.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;


namespace Dot_Net_Paratice_Project.Controllers
{
    [Authorize(Roles = "Admin")]

    public class ProductImgController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        public ProductImgController(ApplicationDbContext context, IWebHostEnvironment environment)
        {

            this._context = context;
            this._environment = environment;

        }
        //public IActionResult Index()
        //{
        //    var products = _context.Products.OrderByDescending(p=>p.Id).ToList(); // This is an InternalDbSet<Product>
        //    return View(products);
        //}
        //[HttpGet]
        //public IActionResult Index(int page = 1, int pagesize = 5)
        //{
        //    var totalProducts = _context.Products.Count();
        //    var products = _context.Products.OrderByDescending(p => p.ProductId)
        //   .Skip((page - 1) * pagesize)//Skip previous page
        //   .Take(pagesize)//Take only the requried number
        //.ToList();

        //    ViewData["CurrentPage"] = page;
        //    ViewData["TotalPage"] = (int)Math.Ceiling((double)totalProducts / pagesize);

        //    return View(products);
        //}
        [HttpGet]
        public IActionResult Index(string searchTerm, int page = 1, int pageSize = 5)
        {
            var query = _context.Products.AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(p =>
                    p.ProductName.Contains(searchTerm) ||
                    p.Description.Contains(searchTerm));
            }

            // Total count after filtering
            var totalProducts = query.Count();

            // Pagination
            var products = query
                .OrderByDescending(p => p.ProductId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // ViewData
            ViewData["CurrentPage"] = page;
            ViewData["TotalPage"] = (int)Math.Ceiling((double)totalProducts / pageSize);
            ViewData["SearchTerm"] = searchTerm;

            return View(products);
        }
        public IActionResult Create()
        {
            ViewBag.VendorId = _context.Vendors
                .Select(v => new SelectListItem
                {
                    Value = v.VendorId.ToString(),   // dropdown option value
                    Text = v.VendorName              // dropdown displayed text
                }).ToList();

            return View();
        }


        [HttpPost]
        public IActionResult Create(Productdto productDto)
        {
            if (productDto.ImageFile == null || productDto.ImageFile.Length == 0)
            {
                ModelState.AddModelError("ImageFile", "The file is required.");
            }

            if (!ModelState.IsValid)
            {
                // Repopulate dropdown on validation failure
                ViewBag.VendorId = _context.Vendors
                    .Select(v => new SelectListItem
                    {
                        Value = v.VendorId.ToString(),
                        Text = v.VendorName
                    }).ToList();

                return View(productDto);
            }

            // Save image, map dto to Product model
            var newFileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(productDto.ImageFile.FileName);
            var imagePath = Path.Combine(_environment.WebRootPath, "products", newFileName);
            using (var stream = new FileStream(imagePath, FileMode.Create))
            {
                productDto.ImageFile.CopyTo(stream);
            }

            Product product = new Product
            {
                ProductName = productDto.ProductName,
                Description = productDto.Description,
                StockCount = productDto.StockCount,
                Price = productDto.Price,
                VendorId = productDto.VendorId, // Save selected vendor
                ImagePath = newFileName
            };

            _context.Products.Add(product);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }


        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
            {

                return RedirectToAction("Index");

            }
            //Create ProductDto from product
            var productDto = new Productdto()
            {
                ProductName = product.ProductName,
                Description = product.Description,
                StockCount = product.StockCount,
                Price = product.Price,
            };
            ViewData["ProductId"] = product.ProductId;
            ViewData["ImageFileName"] = product.ImagePath;
            return View(productDto);
        }
        [HttpPost]
        public IActionResult Edit(int id, Productdto productDto)
        {
            var product = _context.Products.Find(id);
            if (product == null)
            {
                return RedirectToAction("Index");
            }
            if (!ModelState.IsValid)
            {
                ViewData["ProductId"] = product.ProductId;
                ViewData["ImageFileName"] = product.ImagePath;
                return View(productDto);
            }
            //Update the image file if we have new image file
            string newFileName = product.ImagePath;

            if (productDto.ImageFile != null)
            {
                newFileName = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                newFileName += Path.GetExtension(productDto.ImageFile!.FileName);
                string imageFullPath = _environment.WebRootPath + "/products/" + newFileName;

                using (var stream = System.IO.File.Create(imageFullPath))
                {
                    productDto.ImageFile.CopyTo(stream);
                }
                //delete the old image
                string oldImageFullPath = _environment.WebRootPath + "/products/" + product.ImagePath;
                System.IO.File.Delete(oldImageFullPath);
            }
            //Upadte the Product in the database
            product.ProductName = productDto.ProductName;
            product.Description = productDto.Description;
            product.StockCount = productDto.StockCount;
            product.Price = productDto.Price;
            product.ImagePath = newFileName;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        //Delete
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
            {
                return RedirectToAction("Index", "Products");
            }
            string imageFullPath = _environment.WebRootPath + "/products/" + product.ImagePath;
            System.IO.File.Delete(imageFullPath);
            _context.Products.Remove(product);
            _context.SaveChanges(true);

            return RedirectToAction("Index");
        }
    }
}
