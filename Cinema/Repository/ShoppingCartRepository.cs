using Cinema.Controllers;
using Cinema.Data;
using Cinema.Models;
using Cinema.Repository.IRepository;

namespace Cinema.Repository
{
    public class ShoppingCartRepository :Repository<ShoppingCart>,IShoppingCartRepository
    {
        private readonly ApplicationDbContext dbContext;

        public ShoppingCartRepository(ApplicationDbContext dbContext ) :base( dbContext )
        {
            this.dbContext = dbContext;
        }

    }
}
