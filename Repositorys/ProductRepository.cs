using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositorys
{
    public class ProductRepository : IProductRepository
    {
        private storeDBContext DBContext;
        public ProductRepository(storeDBContext context)
        {
            DBContext = context;
        }
        public async Task<List<Product>> Get()
        {
            //var products = await DBContext.Products.Include(c => c.Category).ToListAsync();
            var products = await DBContext.Products.ToListAsync();
            return products;

        }

    }
}
