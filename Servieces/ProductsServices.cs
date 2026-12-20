using Microsoft.EntityFrameworkCore;
using Models;
using Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    internal class ProductsServices : IProductsServices
    {
        IProductsServices services;

        public ProductsServices(IProductsServices services)
        {
            this.services = services;
        }
        public async Task<List<Product>> Get()
        {

            return await services.Get();

        }
    }
}
