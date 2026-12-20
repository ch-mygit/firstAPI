using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private storeDBContext DBContext;
        public CategoryRepository(storeDBContext context)
        {
            DBContext = context;
        }
        public async Task<List<Category>> Get()
        {
            var Category = await DBContext.Categories.Include(c =>c.Products ).ToListAsync();
            return Category;

        }
    }
}
