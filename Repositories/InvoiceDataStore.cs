using BusTicketBooking.Models;

namespace BusTicketBooking.Repositories
{
    public class InvoiceDataStore : IInvoiceDataStore
    {
        private List<Invoice> invoices = new List<Invoice>();
        private int nextId = 1;

        public void Add(Invoice invoice)
        {
            invoice.Id = nextId;
            nextId = nextId + 1;

            invoices.Add(invoice);
        }

        public List<Invoice> GetAll()
        {
            return invoices;
        }

        public Invoice GetById(int id)
        {
            foreach (Invoice invoice in invoices)
            {
                if (invoice.Id == id)
                {
                    return invoice;
                }
            }

            return null;
        }

        public List<Invoice> GetByUserId(int userId)
        {
            List<Invoice> userInvoices = new List<Invoice>();

            foreach (Invoice invoice in invoices)
            {
                if (invoice.UserId == userId)
                {
                    userInvoices.Add(invoice);
                }
            }

            return userInvoices;
        }

        public Invoice GetByTicketId(int ticketId)
        {
            foreach (Invoice invoice in invoices)
            {
                if (invoice.TicketId == ticketId)
                {
                    return invoice;
                }
            }

            return null;
        }
    }
}
