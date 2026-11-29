using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Servieces
{
    internal class OrderServieces : IOrderServieces
    {
        IOrderServieces services;

        public OrderServieces(IOrderServieces servieces)
        {
            this.services = servieces;
        }
        public async Task<Order> Post(Order order)
        {

            return await services.Post(order) ;

        }

    }
}
