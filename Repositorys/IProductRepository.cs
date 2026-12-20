using Models;

namespace Repositories
{
    public interface IProductRepository
    {
        public  Task<(List<Product> Items, int TotalCount)> Get(int position, int skip, string? desc, int?[] categoryIds, int? minPrice, int? maxPrice);
    }
}