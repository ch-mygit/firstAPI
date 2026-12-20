using Models;

namespace Services
{
    internal interface ICategoryServieces
    {
        Task<List<Category>> Get();
    }
}