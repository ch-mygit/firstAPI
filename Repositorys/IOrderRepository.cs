using Models;

namespace Repositorys
{
    public interface IOrderRepository
    {
        Task<Order> Post(Order order);
        Task<List<OrderItem>> PostOrderItems(List<OrderItem> orders);
    }
}