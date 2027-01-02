using System.Linq.Expressions;

namespace Cinema.Repository.IRepository
{
    public interface IRepository<T>
        where T : class
    {
        IQueryable<T> GetAll(
            params string[] includes);

        T? GetOne(
            Expression<Func<T, bool>> expression);

        void Create(T entity);

        void Edit(T entity);

        void Delete(T entity);

        void Commit();
    }
}