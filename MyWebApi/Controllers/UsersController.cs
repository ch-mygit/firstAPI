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
        public async Task< ActionResult> Post([FromBody] User user)
        {
            //int numberOfUsers = System.IO.File.ReadLines(path).Count();
            //user.userId = numberOfUsers + 1;
            //string userJson = JsonSerializer.Serialize(user);
            //System.IO.File.AppendAllText(path, userJson +
            //Environment.NewLine);
            //return CreatedAtAction(nameof(Get), new { id = user.userId },
            //user);
            
            repository.Post(user);
            return Ok();
        }
        [HttpPost("login")]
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
            var res=repository.PostLogin(loginUser);
            if (res != null)
            {
                return Ok(res);
            }
            return NoContent();
        }


            // PUT api/<UserController>/5
            [HttpPut("{id}")]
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
            public void Delete(int id)
            {
            }
        
    }
}

