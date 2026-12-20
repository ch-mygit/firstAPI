using Models;

namespace Services
{
    internal interface IOrderServieces
    {
        Task<Order> Post(Order order);
    }
}