using WebApplication2.Contract;
using WebApplication2.Data;
using WebApplication2.IService;
using WebApplication2.Models;
using WebApplication2.Repository;

namespace WebApplication2.Service
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public IRepository<Category> Categories { get; }
        //public IRepository<Product> Products { get; }
        public IProductRepository Products { get; }
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Categories = new GenericRepository<Category>(context);
            //Products = new GenericRepository<Product>(context);
            Products = new ProductRepository(context);
        }

         

        public async Task<int> CommitAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task RollBackDatabase()
        {
            await _context.Database.RollbackTransactionAsync();
        }
    }
}
