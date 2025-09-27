using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using ToDoList.DAL.Data.Context;
using ToDoListDAL.Interfaces;

namespace ToDoListDAL.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ToDoListDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(ToDoListDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

        public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) =>
            await _dbSet.Where(predicate).ToListAsync();

        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

        public void Remove(T entity) => _dbSet.Remove(entity);
    }
}
