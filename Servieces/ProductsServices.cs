using Microsoft.EntityFrameworkCore;
using Models;
using Repositorys;
using System;
using System.Collections.Generic;
using System.Text;

namespace Servieces
{
    internal class ProductsServices : IProductsServices
    {
        IProductsServices repo;

        public ProductsServices(IProductsServices repo)
        {
            this.repo = repo;
        }
        public async Task<List<Product>> Get()
        {

            return await repo.Get();

        }
    }
}
