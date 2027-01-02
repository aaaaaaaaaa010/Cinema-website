using System.Diagnostics;
using Cinema.Models;
using Cinema.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers
{
    public class HomeController(
        ILogger<HomeController> logger,
        IMovieRepository movieRepository) : Controller
    {
        private readonly ILogger<HomeController> _logger = logger;
        private readonly IMovieRepository movieRepository = movieRepository;

        public IActionResult Index()
        {
            var movies = movieRepository
                         .GetAll("Cinema", "Category", "ActorMovies.Actor")
                         .ToList();

            return View(movies);
        }

        public IActionResult Details(int MovieId)
        {
            var movie = movieRepository
                .GetAll("Category", "Cinema", "ActorMovies.Actor")
                .FirstOrDefault(m => m.MovieId == MovieId);

            if (movie == null)
            {
                return RedirectToAction("NotFoundPage", "Home");
            }

            return View(movie);
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}