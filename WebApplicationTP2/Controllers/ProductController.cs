using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplicationTP2.Models;
using WebApplicationTP2.Models.Repositories;
using WebApplicationTP2.ViewModels;

namespace WebApplicationTP2.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IWebHostEnvironment _host;

        public ProductController(IProductRepository pr, ICategoryRepository cr, IWebHostEnvironment host)
        {
            _productRepo = pr;
            _categoryRepo = cr;
            _host = host;
        }

        public IActionResult Index() => View(_productRepo.GetAll());

        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(_categoryRepo.GetAll(), "CategoryId", "CategoryName");
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                string uniqueFileName = null;
                if (model.ImagePath != null)
                {
                    string uploads = Path.Combine(_host.WebRootPath, "images");
                    uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImagePath.FileName;
                    string filePath = Path.Combine(uploads, uniqueFileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                        model.ImagePath.CopyTo(stream);
                }

                var product = new Product
                {
                    Name = model.Name,
                    Price = model.Price,
                    QteStock = model.QteStock,
                    CategoryId = model.CategoryId,
                    Image = uniqueFileName
                };

                _productRepo.Add(product);
                return RedirectToAction("Details", new { id = product.ProductId });
            }

            ViewBag.CategoryId = new SelectList(_categoryRepo.GetAll(), "CategoryId", "CategoryName");
            return View(model);
        }

        public IActionResult Details(int id)
        {
            var product = _productRepo.GetById(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // GET: ProductController/Edit/5
        public IActionResult Edit(int id)
        {
            var product = _productRepo.GetById(id);
            if (product == null) return NotFound();

            var model = new EditViewModel
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Price = product.Price,
                QteStock = product.QteStock,
                CategoryId = product.CategoryId,
                ExistingImagePath = product.Image
            };

            ViewBag.CategoryId = new SelectList(_categoryRepo.GetAll(), "CategoryId", "CategoryName");
            return View(model);
        }

        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Edit(EditViewModel model)
        {
            ViewBag.CategoryId = new SelectList(_categoryRepo.GetAll(), "CategoryId", "CategoryName");
            // Check if the provided data is valid, if not rerender the edit view
            // so the user can correct and resubmit the edit form
            if (ModelState.IsValid)
            {
                var product = _productRepo.GetById(model.ProductId);
                product.Name = model.Name;
                product.Price = model.Price;
                product.QteStock = model.QteStock;
                product.CategoryId = model.CategoryId;

                if (model.ImagePath != null)
                {
                    if (model.ExistingImagePath != null)
                    {
                        string oldPath = Path.Combine(_host.WebRootPath, "images", model.ExistingImagePath);
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }

                    product.Image = ProcessUploadedFile(model);
                }

                _productRepo.Update(product);
                return RedirectToAction("Index");
            }

            ViewBag.CategoryId = new SelectList(_categoryRepo.GetAll(), "CategoryId", "CategoryName");
            return View(model);
        }

        [NonAction]
        private string ProcessUploadedFile(EditViewModel model)
        {
            string uniqueFileName = null;
            if (model.ImagePath != null)
            {
                string uploads = Path.Combine(_host.WebRootPath, "images");
                uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImagePath.FileName;
                string filePath = Path.Combine(uploads, uniqueFileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                    model.ImagePath.CopyTo(stream);
            }
            return uniqueFileName;
        }

        public IActionResult Delete(int id)
        {
            var product = _productRepo.GetById(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _productRepo.Delete(id);
            return RedirectToAction("Index");
        }

        public IActionResult Search(string val)
        {
            var result = _productRepo.FindByName(val);
            return View("Index", result);
        }
    }
}
