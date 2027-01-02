using Cinema.Models;

namespace Cinema.Repository.IRepository
{
    public interface ICinemaRepository : IRepository<Cinemaa>
    {
        void Create(Cinemaa cinemaa);
    }
}
