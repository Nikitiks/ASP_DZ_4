using ASP_DZ_4.Interface;
using ASP_DZ_4.Models;

namespace ASP_DZ_4.Repositories
{
    public class UserRepository : IUserRepository
    {
        List<User> users = new List<User>();
        private int Id = 0;
        public UserRepository()
        {
            
        }
        public UserRepository(List<User> users)
        {
            this.users = users;
            Id = users.Any() ? users.Max(u => u.Id) : 0;
        }
        public User Add(User user)
        {
            user.Id = ++Id;
            users.Add(user);

            return user;
        }

        public bool Delete(int Id)
        {
            var user = GetById(Id);

            if (user is null)
                return false;

            users.Remove(user);

            return true;
        }

        public IEnumerable<User> GetAll() => users;

        public User? GetById(int Id) => users.FirstOrDefault(u => u.Id == Id);

        public User? Update(User user)
        {
            var existing = users.FindIndex(u => u.Id == user.Id);
            if (existing == -1)
            {
                return null;
            }

            users[existing] = user;

            return user;
        }
    }
}
