using Cinema.Repository.IRepository;
using Cinema.Models;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers
{
    public class ActorController(IActorRepository actorRepository) : Controller
    {
        private readonly IActorRepository actorRepository = actorRepository;

        public IActionResult Index()
        {
            var actors = actorRepository.GetAll().ToList();

            return View(actors);
        }

        public IActionResult Create()
        {
            Actor actor = new Actor();
            return View(actor);
        }



        [HttpPost]
        public IActionResult Create(Actor actor)
        {
            if (ModelState.IsValid)
            {
                actorRepository.Create(actor);
                actorRepository.Commit();
            }


            return View(actor);
        }

        public IActionResult Update(int ActorId) // connect with View
        {
            {
                //var categories = dbContext.Categories.Where(e=>e.Name == name).ToList();
                //var category = dbContext.Categories.Find(categoryId);
                var actor = actorRepository.GetOne(e => e.ActorId == ActorId);

                if (actor != null)

                    return View(actor);

                return RedirectToAction("NotFoundPage", "Home");
            }

        }

        [HttpPost] // save with database 
        public IActionResult Update(Actor actor)
        {
            if (ModelState.IsValid)
            {
                actorRepository.Edit(actor);
                actorRepository.Commit();

                return RedirectToAction("Index");

            }

            return View(actor);

        }


        public IActionResult Delete(int ActorId)
        {
            Actor actor = new Actor() { ActorId = ActorId };
            if (actor == null)
            {
                return NotFound();
            }

            actorRepository.Delete(actor);
            actorRepository.Commit();

            return RedirectToAction(nameof(Index));

        }
    }
}

