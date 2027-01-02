using Cinema.Models;
using Cinema.Repository.IRepository;
using Cinema.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers
{
    [Authorize(Roles =$"{SD.adminrole}")]
    public class CategoryController(ICategoryRepository categoryRepository) : Controller
    {
        private readonly ICategoryRepository categoryRepository = categoryRepository;

        public IActionResult Index()
        {
            var catgories = categoryRepository.GetAll().ToList();

            return View(catgories);
        }

        public IActionResult Create()
        {
            Category category = new Category();
            return View(category);
        }



        [HttpPost]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                categoryRepository.Create(category);
                categoryRepository.Commit();
            }


            return View(category);
        }

        public IActionResult Update(int CategoryId) // connect with View
        {
            {
                //var categories = dbContext.Categories.Where(e=>e.Name == name).ToList();
                //var category = dbContext.Categories.Find(categoryId);
                var category = categoryRepository.GetOne(e => e.CategoryId == CategoryId);

                if (category != null)

                    return View(category);

                return RedirectToAction("NotFoundPage", "Home");
            }

        }

        [HttpPost] // save with database 
        public IActionResult Update(Category category)
        {
            if (ModelState.IsValid)
            {
                categoryRepository.Edit(category);
                categoryRepository.Commit();

                return RedirectToAction("Index");

            }

            return View(category);

        }


        public IActionResult Delete(int CategoryId)
        {
            Category category = new Category() { CategoryId = CategoryId };
            if (category == null)
            {
                return NotFound();
            }

            categoryRepository.Delete(category);
            categoryRepository.Commit();

            return RedirectToAction(nameof(Index));

        }
    }
}

