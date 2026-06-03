using BusTicketBooking.Models;

namespace BusTicketBooking.Repositories
{
    public interface IScheduleDataStore
    {
        void Add(Schedule schedule);
        List<Schedule> GetAll();
        Schedule GetById(int id);
    }
}
