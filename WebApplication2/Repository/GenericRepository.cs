using Microsoft.EntityFrameworkCore;
using WebApplication2.Contract;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Repository
{



    public class GenericRepository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                entity.IsDeleted = true;
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _dbSet.AnyAsync(x=>x.Id == id);
        }

        public async Task<IEnumerable<T>> GetAllFromDbAsync()
        {
            return await _dbSet.Where(x=>!x.IsDeleted).AsNoTracking().ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FirstOrDefaultAsync(x=>x.Id == id);
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
        }
        public IQueryable<T> GetAllFromDb()
        {
            return _dbSet.OrderByDescending(x=>x.Id);
        }
    }
}
