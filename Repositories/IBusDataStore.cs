using BusTicketBooking.Models;

namespace BusTicketBooking.Repositories
{
    public interface IBusDataStore
    {
        void Add(Bus bus);
        List<Bus> GetAll();
        Bus GetById(int id);
    }
}
