using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Servieces
{
    internal class CategoryServieces : ICategoryServieces
    {
        ICategoryServieces services;

        public CategoryServieces(ICategoryServieces services)
        {
            this.services = services;
        }

        public async Task<List<Category>> Get()
        {
            return await services.Get();

        }
    }
}
