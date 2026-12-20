using Microsoft.AspNetCore.Mvc;
using  Models;
using Services;
using System.Text.Json;
using Repositories;
using AutoMapper;

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        Irepository repository;
        ILogger<UsersController> _logger;

        public UsersController(Irepository repository, ILogger<UsersController> logger)
        {
            this.repository = repository;
            _logger = logger;
        }
        // GET: api/<UserController>
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        //// GET api/<UserController>/5
        //[HttpGet("{id}")]
        //public string Get(int id)
        //{
        //    return "value";
        //}

        // POST api/<UserController>
        [HttpPost]
        public async Task< ActionResult<User>> Post([FromBody] User user)
        {
          
            var res =await repository.Post(user);
            if (res != null)
            {
                _logger.LogInformation("Registered user {UserId}", user.Id);
                 return Created($"api/Users/{res.Id}", res);
            }
            return BadRequest();
        }
        [HttpPost("login")]
        public async Task<ActionResult<User>> PostLogin([FromBody] LoginUser loginUser)
        {
            
            var res=await repository.PostLogin(loginUser);
            if (res != null)
            {
                _logger.LogInformation("User with details:id={res.id},Email={Email},FirstName={FirstName},LastName={LastName} logged in", res.Id, res.Email, res.FirstName, res.LastName);
                return Ok(res);
            }
            else
            {
                _logger.LogWarning("Failed login attempt for email {Email}", loginUser.email);
                return NoContent();
            }
        }


            // PUT api/<UserController>/5
            [HttpPut("{id}")]
            public async Task<ActionResult<User>> Put(int id, User user)
            {
                var res = await repository.Put(id, user);
            if (res != null)
            {
                _logger.LogInformation("Updated user {UserId}", id);
                return Ok(res);
            }
            else
            {
                _logger.LogInformation("Failed Updated user {UserId}", id);
                return NotFound();
            }
            }

            // DELETE api/<UserController>/5
            [HttpDelete("{id}")]
            public void Delete(int id)
            {
            }
        
    }
}

