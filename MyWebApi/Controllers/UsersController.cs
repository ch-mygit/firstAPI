using Microsoft.AspNetCore.Mvc;
using  Models;
using Servieces;
using System.Text.Json;
using Repositorys;
using AutoMapper;

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        Irepository repository;

        public UsersController(Irepository repository)
        {
            this.repository = repository;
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
        //Why isn't the password strength checked here? The assignment asks to call the password service and return BadRequest when the score is too low
        public async Task< ActionResult> Post([FromBody] User user)
        {
            //int numberOfUsers = System.IO.File.ReadLines(path).Count();
            //user.userId = numberOfUsers + 1;
            //string userJson = JsonSerializer.Serialize(user);
            //System.IO.File.AppendAllText(path, userJson +
            //Environment.NewLine);
            //return CreatedAtAction(nameof(Get), new { id = user.userId },
            //user);
            
            //Why isn't this call awaited? Post returns void in the repository, so the user may not be saved before Ok() is returned
            repository.Post(user);
            return Ok();
        }
        [HttpPost("login")]
        //The assignment asks to write a log message with ILogger when a user logs in: receive ILogger<UsersController> in the constructor and call it here
        //The assignment asks all functions to use async/await: return Task<ActionResult<User>> and await the repository call
        public ActionResult<User> PostLogin([FromBody] LoginUser loginUser)
        {
            //using (StreamReader reader = System.IO.File.OpenText(path))
            //{
            //    string? currentUserInFile;
            //    while ((currentUserInFile = reader.ReadLine()) != null)
            //    {
            //        User user =
            //        JsonSerializer.Deserialize<User>(currentUserInFile);
            //        if (user.email == loginUser.email && user.password ==
            //        loginUser.password)
            //            return user;
            //    }
            //    return NoContent();
            //}
            //PostLogin in the repository returns a Task: it must be awaited, otherwise res is never null and the result is not the user
            var res=repository.PostLogin(loginUser);
            if (res != null)
            {
                return Ok(res);
            }
            return NoContent();
        }


            // PUT api/<UserController>/5
            [HttpPut("{id}")]
            //The assignment asks PUT to return Ok(): change void to IActionResult and return Ok() at the end
            //Why isn't it implemented? It should call the repository Put with this id (and check the password strength) and return Ok()
            public void Put(int id, [FromBody] User user)
            {
                //string textToReplace = string.Empty;
                //using (StreamReader reader =
                //System.IO.File.OpenText(path))
                //{
                //    string currentUserInFile;
                //    while ((currentUserInFile = reader.ReadLine()) != null)
                //    {
                //        User user1 =
                //        JsonSerializer.Deserialize<User>(currentUserInFile);
                //        if (user1.userId == id)
                //            textToReplace = currentUserInFile;
                //    }
                //}
                //if (textToReplace != string.Empty)
                //{
                //    string text = System.IO.File.ReadAllText(path);
                //    text = text.Replace(textToReplace,
                //    JsonSerializer.Serialize(user));
                //    System.IO.File.WriteAllText(path, text);
                //}
            }

            // DELETE api/<UserController>/5
            [HttpDelete("{id}")]
            //The assignment asks all functions to use async/await: return Task<IActionResult> or Task
            public void Delete(int id)
            {
            }
        
    }
}

