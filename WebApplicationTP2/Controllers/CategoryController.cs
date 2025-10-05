using Microsoft.AspNetCore.Mvc;
using WebApplicationTP2.Models;
using WebApplicationTP2.Models.Repositories;
using System.Collections.Generic;

namespace WebApplicationTP2.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository _categoryRepo;

        public CategoryController(ICategoryRepository categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        // GET: CategoryController
        public IActionResult Index()
        {
            List<Category> categories = _categoryRepo.GetAll().ToList(); return View(categories ?? new List<Category>());
        }

        // GET: CategoryController/Details/5
        public IActionResult Details(int id)
        {
            var category = _categoryRepo.GetById(id);
            if (category == null) return NotFound();
            return View(category);
        }

        // GET: CategoryController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CategoryController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category category)
        {
            // <-- breakpoint ici
            if (ModelState.IsValid)
            {
                try
                {
                    _categoryRepo.Add(category);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    // Affiche l’erreur dans la page
                    ModelState.AddModelError("", ex.Message);
                    return View(category);
                }
            }
            return View(category);
        }

        // GET: CategoryController/Edit/5
        public IActionResult Edit(int id)
        {
            var category = _categoryRepo.GetById(id);
            if (category == null) return NotFound();
            return View(category);
        }

        // POST: CategoryController/Edit/5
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

        // GET: CategoryController/Delete/5
        public IActionResult Delete(int id)
        {
            var category = _categoryRepo.GetById(id);
            if (category == null) return NotFound();
            return View(category);
        }

        // POST: CategoryController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _categoryRepo.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}