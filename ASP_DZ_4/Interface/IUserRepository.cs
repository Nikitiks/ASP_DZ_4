using ASP_DZ_4.Models;

namespace ASP_DZ_4.Interface
{
    public interface IUserRepository
    {
        IEnumerable<User> GetAll();
        User? GetById(int Id);
        User Add(User user);
        User? Update( User user);
        bool Delete(int Id);
    }
}
