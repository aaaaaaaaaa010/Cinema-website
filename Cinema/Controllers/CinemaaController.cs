using Cinema.Repository.IRepository;
using Cinema.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.Identity.Client.Platforms.Features.DesktopOs.Kerberos;

namespace Cinema.Controllers
{
    public class CinemaaController(ICinemaRepository cinemaRepository) : Controller
    {
        private readonly ICinemaRepository cinemaRepository = cinemaRepository;

        public IActionResult Index()
        {
            var cinemas = cinemaRepository.GetAll().ToList();

            return View(cinemas);
        }

        public IActionResult Create()
        {
            Cinemaa cinemaa = new Cinemaa(); 
            return View(cinemaa);
        }



        [HttpPost]
        public IActionResult Create(Cinemaa cinemaa)
        {
            if (ModelState.IsValid)
            {
                cinemaRepository.Create(cinemaa);
                cinemaRepository.Commit();
            }


            return View(cinemaa);
        }

        public IActionResult Update(int CinemaId) // connect with View
        {
            {
                //var categories = dbContext.Categories.Where(e=>e.Name == name).ToList();
                //var category = dbContext.Categories.Find(categoryId);
                var cinema = cinemaRepository.GetOne(e => e.CinemaId == CinemaId);

                if (cinema != null)

                    return View(cinema);

                return RedirectToAction("NotFoundPage", "Home");
            }

        }

        [HttpPost] // save with database 
        public IActionResult Update(Cinemaa cinemaa)
        {
            if (ModelState.IsValid)
            {
                cinemaRepository.Edit(cinemaa);
                cinemaRepository.Commit();

                return RedirectToAction("Index");

            }

            return View(cinemaa);

        }


        public IActionResult Delete(int CinemaId)
        {
            Cinemaa cinemaa = new Cinemaa() { CinemaId = CinemaId };
            if (cinemaa == null)
            {
                return NotFound();
            }

            cinemaRepository.Delete(cinemaa);
            cinemaRepository.Commit();

            return RedirectToAction(nameof(Index));

        }
    }
}

