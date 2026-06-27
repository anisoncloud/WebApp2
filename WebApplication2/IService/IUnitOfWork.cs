using WebApplication2.Contract;
using WebApplication2.Models;

namespace WebApplication2.IService
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Category> Categories { get; }
        //IRepository<Product> Products { get; }
        IProductRepository Products { get; }
        Task<int> CommitAsync();
        Task RollBackDatabase();
    }
}
