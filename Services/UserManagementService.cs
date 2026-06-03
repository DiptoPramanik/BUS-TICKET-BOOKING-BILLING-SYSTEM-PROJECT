using BusTicketBooking.Models;
using BusTicketBooking.Repositories;

namespace BusTicketBooking.Services
{
    public class UserManagementService
    {
        private readonly IUserDataStore userDataStore;

        public UserManagementService(IUserDataStore userDataStore)
        {
            this.userDataStore = userDataStore;
        }

        public User CreateUser(string name, string mobile, string email)
        {
            User user = new User();

            user.Name = name;
            user.Mobile = mobile;
            user.Email = email;

            userDataStore.Add(user);

            return user;
        }

        public List<User> GetAllUsers()
        {
            return userDataStore.GetAll();
        }

        public User GetUserById(int id)
        {
            return userDataStore.GetById(id);
        }
    }
}
