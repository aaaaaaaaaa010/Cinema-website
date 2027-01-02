using Cinema.Data;
using Cinema.Models;
using Cinema.Repository.IRepository;

namespace Cinema.Repository
{
    public class CinemaRepository : Repository<Cinemaa>, ICinemaRepository
    {
        private readonly ApplicationDbContext dbContext;

        public CinemaRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }
    }
}