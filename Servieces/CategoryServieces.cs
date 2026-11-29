using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Servieces
{
    internal class CategoryServieces : ICategoryServieces
    {
        ICategoryServieces repo;

        public CategoryServieces(ICategoryServieces repo)
        {
            this.repo = repo;
        }

        public async Task<List<Category>> Get()
        {
            return await repo.Get();

        }
    }
}
