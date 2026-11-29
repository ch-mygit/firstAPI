using Models;

namespace Repositorys
{
    public interface IProductRepository
    {
        Task<List<Product>> Get();
    }
}