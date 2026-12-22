using AutoMapper;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Models;
using Repositories;
using Zxcvbn;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private IProductRepository repository;
        IMapper mapper1;

        public ProductsController(IProductRepository repository,IMapper mapper)
        {
            this.repository = repository;
            this.mapper1 = mapper;
        }
        // GET: api/<ProductsController>
        [HttpGet]
        public async Task<ActionResult<ProductPageResponseDTO>> Get(int position, int skip, string? desc, [FromQuery] int?[] categoryIds, int? minPrice, int? maxPrice)
        {
             
            var c=await repository.Get( position,  skip,  desc,categoryIds,minPrice, maxPrice);

            List<ProductsDTO> products = mapper1.Map<List<ProductsDTO>>(c.Items);
            return Ok(new ProductPageResponseDTO(products, c.TotalCount));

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
