using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories
{
    public class ProductRepository : IProductRepository
    {
        private storeDBContext DBContext;
        public ProductRepository(storeDBContext context)
        {
            DBContext = context;
        }
        public async Task<(List<Product> Items, int TotalCount)> Get(int position, int skip, string? desc ,int?[] categoryIds,int? minPrice,int? maxPrice)
        {
            ////var products = await DBContext.Products.Include(c => c.Category).ToListAsync();
            //var products = await DBContext.Products.ToListAsync();
            //return products;

            var query = DBContext.Products.Where(product =>
            (desc == null ? (true) : (product.Description.Contains(desc)))
            && ((minPrice == null) ? (true) : (product.Price >= minPrice))
            && ((maxPrice == null) ? (true) : (product.Price <= maxPrice))
            && ((categoryIds.Length == 0) ? (true) : (categoryIds.Contains(product.CategoryId))))
            .OrderBy(product => product.Price);
            Console.WriteLine(query.ToQueryString());
            List<Product> products = await query.Skip((position - 1) * skip)
            .Take(skip).Include(product => product.Category).ToListAsync();
            var total = await query.CountAsync();
            return(products, total);

            

        }

    }
}
