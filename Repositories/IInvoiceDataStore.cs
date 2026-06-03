using BusTicketBooking.Models;

namespace BusTicketBooking.Repositories
{
    public interface IInvoiceDataStore
    {
        void Add(Invoice invoice);
        List<Invoice> GetAll();
        Invoice GetById(int id);
        List<Invoice> GetByUserId(int userId);
        Invoice GetByTicketId(int ticketId);
    }
}
