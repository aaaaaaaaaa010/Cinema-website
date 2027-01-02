using Cinema.Repository.IRepository;
using Cinema.Models;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers
{
    public class MovieController(IMovieRepository movieRepository, ICategoryRepository categoryRepository, ICinemaRepository cinemaRepository, IActorRepository actorRepository) : Controller
    {
        private readonly IMovieRepository movieRepository = movieRepository;
        private readonly ICategoryRepository categoryRepository = categoryRepository;
        private readonly ICinemaRepository cinemaRepository = cinemaRepository;
        private readonly IActorRepository actorRepository = actorRepository;

        public IActionResult Index()
        {
            var movies = movieRepository
                .GetAll("Cinema", "Category", "ActorMovies.Actor")
                .ToList();

            return View(movies);
        }

        public IActionResult Create() // create
        {
            Movie movie = new Movie();

            ViewData["AllCatgories"] = categoryRepository.GetAll().ToList();
            ViewData["AllCinmas"] = cinemaRepository.GetAll().ToList();
            ViewData["AllACTORS"] = actorRepository.GetAll().ToList();

            return View(movie);
        }

        [HttpPost]
        public IActionResult Create(Movie movie, IFormFile ImgUrl) // Changed parameter name to match view: name="Imageurl"
        {
            if (ImgUrl == null || ImgUrl.Length == 0)
            {
                ModelState.AddModelError("ImgUrl", "Please select an image.");
                ViewData["AllCatgories"] = categoryRepository.GetAll().ToList();
                ViewData["AllCinmas"] = cinemaRepository.GetAll().ToList();
                ViewData["AllACTORS"] = actorRepository.GetAll().ToList();

                return View(movie);
            }

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImgUrl.FileName);

            var filePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "images",
                "movies",
                fileName
            );

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                ImgUrl.CopyTo(stream);
            }

            movie.ImgUrl = fileName;

            movieRepository.Create(movie);
            movieRepository.Commit();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Update(int MovieId)
        {
            var movie = movieRepository
                .GetOne(m => m.MovieId == MovieId);

            if (movie == null)
            {
                return RedirectToAction("NotFoundPage", "Home");
            }

            ViewData["AllCatgories"] =
                categoryRepository.GetAll().ToList();

            ViewData["AllCinmas"] =
                cinemaRepository.GetAll().ToList();

            ViewData["AllACTORS"] =
                actorRepository.GetAll().ToList();

            return View(movie);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(Movie movie)
        {
            if (!ModelState.IsValid)
            {
                ViewData["AllCatgories"] =
                    categoryRepository.GetAll().ToList();

                ViewData["AllCinmas"] =
                    cinemaRepository.GetAll().ToList();

                ViewData["AllACTORS"] =
                    actorRepository.GetAll().ToList();

                return View(movie);
            }

            movieRepository.Edit(movie);
            movieRepository.Commit();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var movie = movieRepository.GetOne(m => m.MovieId == id);

            if (movie == null)
            {
                return RedirectToAction("NotFoundPage", "Home");
            }

            movieRepository.Delete(movie);
            movieRepository.Commit();

            return RedirectToAction(nameof(Index));
        }
    }
}

