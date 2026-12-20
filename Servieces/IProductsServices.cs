using Models;

namespace Services
{
    internal interface IProductsServices
    {
        Task<List<Product>> Get();
    }
}