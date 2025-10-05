using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using WebApplicationTP2.Models;
using WebApplicationTP2.Models.Repositories;

namespace WebApplicationTP2.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository _categoryRepo;

        public CategoryController(ICategoryRepository categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        // ✅ Accessible à tous (même non connectés)
        [AllowAnonymous]
        public IActionResult Index()
        {
            List<Category> categories = _categoryRepo.GetAll().ToList();
            return View(categories ?? new List<Category>());
        }

        // ✅ Accessible à tous (même non connectés)
        [AllowAnonymous]
        public IActionResult Details(int id)
        {
            var category = _categoryRepo.GetById(id);
            if (category == null) return NotFound();
            return View(category);
        }

        // ❌ Nécessite Admin ou Manager (gardé par l'attribut de classe)
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _categoryRepo.Add(category);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                    return View(category);
                }
            }
            return View(category);
        }

        // ❌ Nécessite Admin ou Manager (gardé par l'attribut de classe)
        public IActionResult Edit(int id)
        {
            var category = _categoryRepo.GetById(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Category category)
        {
            if (id != category.CategoryId) return NotFound();

            if (ModelState.IsValid)
            {
                _categoryRepo.Update(category);
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // ❌ Nécessite Admin ou Manager (gardé par l'attribut de classe)
        public IActionResult Delete(int id)
        {
            var category = _categoryRepo.GetById(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _categoryRepo.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}