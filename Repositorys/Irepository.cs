using Models;

namespace Repositorys
{
    public interface Irepository
    {
        void Delete(int id);
        IEnumerable<string> Get();
         Task<User> GetById(int id);
         void Post(User user);
        Task <User> PostLogin(LoginUser loginUser);
        Task<User> Put(int id, User user);
    }
}