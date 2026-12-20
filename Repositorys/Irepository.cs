using Models;

namespace Repositories
{
    public interface Irepository
    {
        void Delete(int id);
        IEnumerable<string> Get();
         Task<User> GetById(int id);
        Task<User> Post(User user);
        Task <User> PostLogin(LoginUser loginUser);
        Task<User> Put(int id, User user);
    }
}