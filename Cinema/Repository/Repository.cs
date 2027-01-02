using Cinema.Data;
using Cinema.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Cinema.Repository
{
    public class Repository<T> : IRepository<T>
        where T : class
    {
        private readonly ApplicationDbContext dbContext;
        private readonly DbSet<T> dbSet;


        public Repository(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
            dbSet = dbContext.Set<T>();
        }


        public IQueryable<T> GetAll(
            params string[] includes)
        {
            IQueryable<T> query = dbSet;

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return query;
        }


        public T? GetOne(
            Expression<Func<T, bool>> expression)
        {
            return dbSet.FirstOrDefault(expression);
        }


        public void Create(T entity)
        {
            dbSet.Add(entity);
        }


        public void Edit(T entity)
        {
            dbSet.Update(entity);
        }


        public void Delete(T entity)
        {
            dbSet.Remove(entity);
        }


        public void Commit()
        {
            dbContext.SaveChanges();
        }
    }
}