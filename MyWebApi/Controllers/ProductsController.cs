using Microsoft.AspNetCore.Mvc;
using Models;
using Repositorys;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private IProductRepository repository;

        public ProductsController(IProductRepository repository)
        {
            this.repository = repository;
        }
        // GET: api/<ProductsController>
        [HttpGet]
        public async Task<(List<Product> Items, int TotalCount)> Get(int position, int skip, string? desc, [FromQuery] int?[] categoryIds, int? minPrice, int? maxPrice)
        {
             
            var c=await repository.Get( position,  skip,  desc,categoryIds,minPrice, maxPrice);
            return c;
            
        }

        //// GET api/<ProductsController>/5
        //[HttpGet("{id}")]
        //public string Get(int id)
        //{
        //    return "value";
        //}

        //// POST api/<ProductsController>
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        //// PUT api/<ProductsController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE api/<ProductsController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
