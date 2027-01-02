
using Cinema.Models;
using Cinema.Repository.IRepository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe.Checkout;
using System.Linq;

namespace Cinema.Controllers
{
    public class ShoppingCartController(
        UserManager<ApplicationUser> userManager,
        IShoppingCartRepository shoppingCartRepository
    ) : Controller
    {
        private readonly UserManager<ApplicationUser> userManager = userManager;
        private readonly IShoppingCartRepository shoppingCartRepository =
            shoppingCartRepository;





        public IActionResult AddToCart(int movieId, int count) // ربط اليوزر مع الكونت 
        {
            var ApplicationUserId = userManager.GetUserId(User);

            if (ApplicationUserId == null)
            {
                return Challenge();
            }

            if (count <= 0)
            {
                TempData["error"] = "Invalid quantity.";
                return RedirectToAction("Index", "Home");
            }

            ShoppingCart shoppingCart = new ShoppingCart()
            {
                MovieId = movieId,
                Count = count,
                ApplicationUserId = ApplicationUserId
            };

            var item = shoppingCartRepository.GetAll().Include(e => e.movie).Where(e => e.ApplicationUserId == ApplicationUserId && e.MovieId ==movieId );

            //if(item != null)
            //{
            //    item.Count +=count;
            //}
            //else
            //{

            //}

            shoppingCartRepository.Create(shoppingCart);
            shoppingCartRepository.Commit();

            TempData["success"] = "Movie added to cart successfully.";

            return RedirectToAction("Index", "Home");
        } 




        public IActionResult Index()// صفحة الحساب 
        {
            var ApplicationUserId = userManager.GetUserId(User);

            var shoppingCart = shoppingCartRepository.GetAll().Include(e => e.movie).Where(e => e.ApplicationUserId == ApplicationUserId).ToList();
            ViewBag.TotalPrice = shoppingCartRepository.GetAll().Where(e => e.ApplicationUserId == ApplicationUserId).Sum(e => e.movie.Price * e.Count);
            return View(shoppingCart);
        }


        public IActionResult Increment(int movieId)// صفحة الحساب 
        {
            var ApplicationUserId = userManager.GetUserId(User);

            var item = shoppingCartRepository.GetAll().Include(e => e.movie).FirstOrDefault(e => e.ApplicationUserId == ApplicationUserId && e.MovieId == movieId);

            if(item != null)
            {
                item.Count++;
            }

            shoppingCartRepository.Commit();

            return RedirectToAction("Index");
        }

        
        public IActionResult Decrement(int movieId)
        {
            var applicationUserId = userManager.GetUserId(User);

            var item = shoppingCartRepository.GetAll().Include(e => e.movie).FirstOrDefault(e => e.ApplicationUserId == applicationUserId && e.MovieId == movieId);
            if (item != null)
            {
                if (item.Count > 1)
                {
                    item.Count--;
                }
               
            }

            shoppingCartRepository.Commit();

            return RedirectToAction("Index");
        }

        public IActionResult Pay()
        {
            var options = new SessionCreateOptions
            {
                AllowedPaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment",
                SuccessUrl = $"{Request.Scheme}://{Request.Host}/checkout/success",
                CancelUrl = $"{Request.Scheme}://{Request.Host}/checkout/cancel",
            };

            var applicationUserId = userManager.GetUserId(User);

            var ShoppingCarts = shoppingCartRepository.GetAll().Include(e => e.movie).Where(e => e.ApplicationUserId == applicationUserId).ToList();

            foreach (var item in ShoppingCarts)
            {
                options.LineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "egp",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.movie.Name,
                            Description = item.movie.Description,
                        },
                        UnitAmount = (long)item.movie.Price * 100,
                    },
                    Quantity = item.Count,
                });
            }

            var service = new SessionService();
            var session = service.Create(options);
            return Redirect(session.Url);
        }

    }
}
