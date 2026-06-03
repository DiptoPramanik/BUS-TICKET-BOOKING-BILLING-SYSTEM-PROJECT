using BusTicketBooking.Models;

namespace BusTicketBooking.Repositories
{
    public interface IUserDataStore
    {
        void Add(User user);
        List<User> GetAll();
        User GetById(int id);
    }
}
