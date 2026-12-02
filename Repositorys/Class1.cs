using Microsoft.EntityFrameworkCore;
using Models;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.Text.Json;



namespace Repositorys
{
    public class repository :Irepository
    {

        private storeDBContext DBContext;
        public repository(storeDBContext s)
        { 
            DBContext = s;
        }



        // GET: api/<UserController>

        //The assignment asks all functions to use async/await: return a Task. Is this leftover template method needed?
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

        //The assignment asks not to use async void: return Task<User> and await it in the controller
        public async  void Post(User user)
        {
            //int numberOfUsers = System.IO.File.ReadLines("E:\\יד\\API\\MyWebApi\\MyWebApi\\text.txt").Count();
            //user.Id = numberOfUsers + 1;
            //string userJson = JsonSerializer.Serialize(user);
            //System.IO.File.AppendAllText("E:\\יד\\API\\MyWebApi\\MyWebApi\\text.txt", userJson +
            //Environment.NewLine);
            //return user;
            User userToAdd = new User
            {
                FirstName= user.FirstName,
                LastName= user.LastName,
                Password= user.Password,
                Email= user.Email

            };
            var useradded = await DBContext.Users.AddAsync(userToAdd);
            //The assignment asks all functions to use async/await: use await DBContext.SaveChangesAsync()
            DBContext.SaveChanges();

            //return useradded;

        }

        public async Task< User> PostLogin(LoginUser loginUser)
        {
            //using (StreamReader reader = System.IO.File.OpenText("E:\\יד\\API\\MyWebApi\\MyWebApi\\text.txt"))
            //{
            //    string? currentUserInFile;
            //    while ((currentUserInFile = reader.ReadLine()) != null)
            //    {
            //        User user =
            //        JsonSerializer.Deserialize<User>(currentUserInFile);
            //        if (user.Email == loginUser.email && user.Password==
            //        loginUser.password)
            //            return user;
            //    }
            //    return new User();
            //}
            var user = await DBContext.Users.FirstOrDefaultAsync(u=>u.Email==loginUser.email&&u.Password==loginUser.password); 
           
            //What happens here when no user matches? user is null, so user.Email throws and login returns 500 instead of 204
            if(user.Email != null) {
                
                return user;
            }
            return null;
        }


        // PUT api/<UserController>/5

        public async Task<User> Put(int id, User user)
        {
            //string textToReplace = string.Empty;
            //using (StreamReader reader =
            //System.IO.File.OpenText("E:\\יד\\API\\MyWebApi\\MyWebApi\\text.txt"))
            //{
            //    string currentUserInFile;
            //    while ((currentUserInFile = reader.ReadLine()) != null)
            //    {
            //        User user1 =
            //        JsonSerializer.Deserialize<User>(currentUserInFile);
            //        if (user1.Id== id)
            //            textToReplace = currentUserInFile;
            //    }
            //}
            //if (textToReplace != string.Empty)
            //{
            //    string text = System.IO.File.ReadAllText("E:\\יד\\API\\MyWebApi\\MyWebApi\\text.txt");
            //    text = text.Replace(textToReplace,
            //    JsonSerializer.Serialize(user));
            //    System.IO.File.WriteAllText("E:\\יד\\API\\MyWebApi\\MyWebApi\\text.txt", text);
            //}
            var userToUpdate = await DBContext.Users.FindAsync(id);
            if (userToUpdate == null)
            {
                return null;
            }
            DBContext.Entry(userToUpdate).CurrentValues.SetValues(user);
            await DBContext.SaveChangesAsync();
            return userToUpdate;
        }

        // DELETE api/<UserController>/5

        public void Delete(int id)
        {
        }



    }
}
