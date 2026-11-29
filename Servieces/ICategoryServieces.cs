using Models;

namespace Servieces
{
    internal interface ICategoryServieces
    {
        Task<List<Category>> Get();
    }
}