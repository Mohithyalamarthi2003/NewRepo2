using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Ecommerce.Data;
using Ecommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using Microsoft.Identity.Client;

namespace Ecommerce.Controllers
{
    public class AdminProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminProductController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        [Authorize(Roles ="Admin")]
        [HttpGet]

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            //if (product.Image != null && product.Image.Length > 0)
            //{
            //    // Folder inside wwwroot
            //    var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "products");

            //    // Create folder if it doesn't exist
            //    if (!Directory.Exists(uploadsFolder))
            //    {
            //        Directory.CreateDirectory(uploadsFolder);
            //    }

            //    // Unique file name to avoid collisions
            //    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(product.Image.FileName);

            //    // Full physical path
            //    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            //    // Copy file to wwwroot
            //    using (var stream = new FileStream(filePath, FileMode.Create))
            //    {
            //        await product.Image.CopyToAsync(stream);
            //    }

            //    // Store relative URL in DB (this is what the browser will use)
            //    product.ImageUrl = "/images/products/" + uniqueFileName;
            //}

            //uploading the file to cloudinary and getting the url of the image

            var account = new CloudinaryDotNet.Account(
                "ukt5aufl", // Cloud name
                "148152593969165", // API key
                "Q55w4J1g8x9qNtEgSbUIMthV-1I" // API secret
            );
            var cloudinary = new CloudinaryDotNet.Cloudinary(account);
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(
        product.Image.FileName,
        product.Image.OpenReadStream())
            };

            //if (product.Image != null)
            //{
            //    var uploadParams = new ImageUploadParams
            //    {
            //        File = new FileDescription(
            //            product.Image.FileName,
            //            product.Image.OpenReadStream())
            //    };
            //}

                var uploadResult =
                await cloudinary.UploadAsync(uploadParams);

                product.ImageUrl = uploadResult.SecureUrl.ToString();

                var productitem = await _context.Products.AddAsync(product);

                await _context.SaveChangesAsync();

                return RedirectToAction("Index");

            }

        

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var product = await _context.Products.ToListAsync();
            return View(product);
        }

        //for editing of the product 

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? Image)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(product);
            }

            var existingProduct = await _context.Products.FindAsync(id);

            if (existingProduct == null)
            {
                return NotFound();
            }

            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.AvailableQuantity = product.AvailableQuantity;
            existingProduct.Price = product.Price;

            if (Image != null && Image.Length > 0)
            {
                if (Image != null && Image.Length > 0)
                {
                    var account = new CloudinaryDotNet.Account(
                        "ukt5aufl", // Cloud name
                "148152593969165", // API key
                "Q55w4J1g8x9qNtEgSbUIMthV-1I" // API secret
                    );

                    var cloudinary = new CloudinaryDotNet.Cloudinary(account);

                    var uploadParams = new ImageUploadParams
                    {
                        File = new FileDescription(
                            Image.FileName,
                            Image.OpenReadStream())
                    };

                    var uploadResult =
                        await cloudinary.UploadAsync(uploadParams);

                    existingProduct.ImageUrl =
                        uploadResult.SecureUrl.ToString();
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }



        //writing the code for deletion of the product 
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }
            return View(product);

        }

        [HttpPost]

        public async Task <IActionResult> Delete(Product product)
        {
            if(!ModelState.IsValid)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [Authorize]
        [HttpGet]

        public async Task <IActionResult> Complaint()
        {
            var complaints = await _context.Complaints.ToListAsync();
            return View(complaints);
        }
    }
    }

