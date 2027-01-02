using Cinema.Models;
using Cinema.Repository;
using Cinema.Repository.IRepository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers
{
    public class checkoutController : Controller
    {
        private readonly IMovieRepository movieRepository;
        private readonly IShoppingCartRepository shoppingCartRepository;

        public UserManager<ApplicationUser> UserManager { get; }

        public checkoutController(IMovieRepository movieRepository, IShoppingCartRepository shoppingCartRepository, UserManager<ApplicationUser> userManager)
        {
            this.movieRepository = movieRepository;
            this.shoppingCartRepository = shoppingCartRepository;
            UserManager = userManager;
        }
        public IActionResult Success()
        {
            var applicationUserId = UserManager.GetUserId(User);

            // 1. Find all cart items for this user
            var cartItems = shoppingCartRepository.GetAll()
                .Where(e => e.ApplicationUserId == applicationUserId)
                .ToList();

            // 2. Remove them from the cart (clear the cart)
            foreach (var item in cartItems)
            {
                shoppingCartRepository.Delete(item);
            }

            // 3. Save changes to database
            shoppingCartRepository.Commit();

            return View();
        }

        public IActionResult Cancel()
        {
            // Payment cancelled - cart items stay safe, just redirect back to cart/index
            return RedirectToAction("Index");
        }
    }
}
