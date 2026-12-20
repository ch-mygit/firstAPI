using Microsoft.AspNetCore.Mvc;
using Zxcvbn;
using Services;
using Models;

using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class passwordsController : ControllerBase
    {
        IServiecePassword servieces;
        public passwordsController(IServiecePassword servieces)
        {
            this.servieces = servieces;
        }
        // GET: api/<passwordsController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<passwordsController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<passwordsController>
        [HttpPost]
        public ActionResult<int> Post([FromBody] string value)
        {
            int v = servieces.Post(value);
           if(v>=3)
            {
                return Ok(v);
            }
            return BadRequest();
            
        }

        // PUT api/<passwordsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<passwordsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
