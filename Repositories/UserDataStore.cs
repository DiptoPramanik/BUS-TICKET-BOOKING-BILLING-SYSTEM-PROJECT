using BusTicketBooking.Models;

namespace BusTicketBooking.Repositories
{
    public class UserDataStore : IUserDataStore
    {
        private List<User> users = new List<User>();
        private int nextId = 1;

        public void Add(User user)
        {
            user.Id = nextId;
            nextId = nextId + 1;

            users.Add(user);
        }

        public List<User> GetAll()
        {
            return users;
        }

        public User GetById(int id)
        {
            foreach (User user in users)
            {
                if (user.Id == id)
                {
                    return user;
                }
            }

            return null;
        }
    }
}
