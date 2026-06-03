using BusTicketBooking.Models;

namespace BusTicketBooking.Repositories
{
    public interface ITicketDataStore
    {
        void Add(Ticket ticket);
        List<Ticket> GetAll();
        Ticket GetById(int id);
        List<Ticket> GetByUserId(int userId);
        List<Ticket> GetByScheduleId(int scheduleId);
        Ticket GetByScheduleAndSeat(int scheduleId, string seatNumber);
    }
}
