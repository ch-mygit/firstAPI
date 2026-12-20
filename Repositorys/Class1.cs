using Microsoft.EntityFrameworkCore;
using Models;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.Text.Json;



namespace Repositories
{
    public class repository :Irepository
    {

        private storeDBContext DBContext;
        public repository(storeDBContext s)
        { 
            DBContext = s;
        }



        // GET: api/<UserController>

        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<UserController>/5

        public async Task<User> GetById(int id)
        {
            //    using (StreamReader reader = System.IO.File.OpenText("E:\\יד\\API\\MyWebApi\\MyWebApi\\text.txt"))
            //    {
            //        string? currentUserInFile;
            //        while ((currentUserInFile = reader.ReadLine()) != null)
            //        {
            //            User user =
            //           JsonSerializer.Deserialize<User>(currentUserInFile);
            //            if (user.userId == id)
            //                return user;
            //        }
            //    }
            //    return null;
            
            var user=await DBContext.Users.FindAsync(id);
            if (user == null)
            {
                return null;
            }
            return user;
        }
        
        // POST api/<UserController>

        public async  Task<User> Post(User user)
        {
            var useradded = await DBContext.Users.AddAsync(user);
            DBContext.SaveChanges();
            if (useradded != null)
            {
                return user;
            }
            return null;
            

        }
        public async Task<User> PostLogin(LoginUser loginUser)
        {
           
            var user = await DBContext.Users.FirstOrDefaultAsync(u=>u.Email==loginUser.email&&u.Password==loginUser.password); 
           
            if(user != null) {
                
                return user;
            }
            return null;
        }


        // PUT api/<UserController>/5

        public async Task<User> Put(int id, User user)
        {
            
            var userToUpdate = await DBContext.Users.FindAsync(id);
            if (userToUpdate == null)
            {
                return null;
            }
            user.Id = id;
            DBContext.Users.Entry(userToUpdate).CurrentValues.SetValues(user);
            await DBContext.SaveChangesAsync();
            return userToUpdate;
        }

        // DELETE api/<UserController>/5

        public void Delete(int id)
        {
        }



    }
}
