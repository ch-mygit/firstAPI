using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private storeDBContext DBContext;
        public OrderRepository(storeDBContext context)
        {
            DBContext = context;
        }
        public async Task<Order> Post(Order order)
        {
            await DBContext.Orders.AddAsync(order);
            await DBContext.SaveChangesAsync();
            return order;

        }
        public async Task<List<OrderItem>> PostOrderItems(List<OrderItem> orders)
        {
      
            foreach (OrderItem order in orders)
            {
                await DBContext.OrderItems.AddAsync(order);
                    
                
            }
            await DBContext.SaveChangesAsync();
            return orders;

        }

    }
}
