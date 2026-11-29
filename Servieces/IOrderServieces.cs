using Models;

namespace Servieces
{
    internal interface IOrderServieces
    {
        Task<Order> Post(Order order);
    }
}