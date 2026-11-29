using Models;

namespace Servieces
{
    internal interface IProductsServices
    {
        Task<List<Product>> Get();
    }
}