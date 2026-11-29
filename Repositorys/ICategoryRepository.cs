using Models;

namespace Repositorys
{
    public interface ICategoryRepository
    {
        Task<List<Category>> Get();
    }
}