using Models;

namespace Servieces
{
    public interface IServieces
    {
        void Delete(int id);
        IEnumerable<string> Get();
        //Model.User Get(int id);
        Model.User Post(Model.User user);
        Model.User PostLogin(Model.LoginUser loginUser);
        void Put(int id, Model.User user);
    }
}