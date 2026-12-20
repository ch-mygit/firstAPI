using Models;

namespace Services
{
    public interface IServieces
    {
        void Delete(int id);
        IEnumerable<string> Get();
        //Model.User Get(int id);
        User Post(User user);
        User PostLogin(LoginUser loginUser);
        void Put(int id, User user);
    }
}