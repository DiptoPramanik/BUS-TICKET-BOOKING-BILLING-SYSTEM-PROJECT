using BusTicketBooking.Models;
using BusTicketBooking.Repositories;
using BusTicketBooking.Enums;

namespace BusTicketBooking.Services
{
    public class TicketBookingService
    {
        private readonly ITicketDataStore ticketDataStore;
        private readonly IInvoiceDataStore invoiceDataStore;
        private readonly IScheduleDataStore scheduleDataStore;
        private readonly IBusDataStore busDataStore;
        private readonly IUserDataStore userDataStore;

        public TicketBookingService(
            ITicketDataStore ticketDataStore,
            IInvoiceDataStore invoiceDataStore,
            IScheduleDataStore scheduleDataStore,
            IBusDataStore busDataStore,
            IUserDataStore userDataStore)
        {
            this.ticketDataStore = ticketDataStore;
            this.invoiceDataStore = invoiceDataStore;
            this.scheduleDataStore = scheduleDataStore;
            this.busDataStore = busDataStore;
            this.userDataStore = userDataStore;
        }

        public Ticket BookTicket(int userId, int scheduleId, string seatNumber, out Invoice invoice)
        {
            Schedule schedule = scheduleDataStore.GetById(scheduleId);

            Ticket ticket = new Ticket();
            ticket.UserId = userId;
            ticket.ScheduleId = scheduleId;
            ticket.SeatNumber = seatNumber;
            ticket.BookingDate = DateTime.Now;

            ticketDataStore.Add(ticket);

            invoice = new Invoice();
            invoice.TicketId = ticket.Id;
            invoice.UserId = userId;
            invoice.Amount = schedule.Fare;
            invoice.Date = DateTime.Now;
            invoice.IsPaid = false;

            invoiceDataStore.Add(invoice);

            return ticket;
        }

        public SeatStatus GetSeatStatus(int scheduleId, string seatNumber)
        {
            Ticket ticket = ticketDataStore.GetByScheduleAndSeat(scheduleId, seatNumber);

            if (ticket == null)
            {
                return SeatStatus.Available;
            }

            Invoice invoice = invoiceDataStore.GetByTicketId(ticket.Id);

            if (invoice != null && invoice.IsPaid)
            {
                return SeatStatus.Confirmed;
            }

            TimeSpan timeSinceBooking = DateTime.Now - ticket.BookingDate;

            if (timeSinceBooking.TotalMinutes > 5)
            {
                return SeatStatus.Available;
            }

            return SeatStatus.Held;
        }

        public bool PayInvoice(int invoiceId)
        {
            Invoice invoice = invoiceDataStore.GetById(invoiceId);

            if (invoice == null)
            {
                return false;
            }

            if (invoice.IsPaid)
            {
                return false;
            }

            invoice.IsPaid = true;

            return true;
        }

        public Invoice GetInvoiceById(int id)
        {
            return invoiceDataStore.GetById(id);
        }

        public List<Invoice> GetInvoicesByUserId(int userId)
        {
            return invoiceDataStore.GetByUserId(userId);
        }

        public List<Ticket> GetPaidTicketsByUserId(int userId)
        {
            List<Ticket> allTickets = ticketDataStore.GetByUserId(userId);
            List<Ticket> paidTickets = new List<Ticket>();

            foreach (Ticket ticket in allTickets)
            {
                Invoice ticketInvoice = invoiceDataStore.GetByTicketId(ticket.Id);

                if (ticketInvoice != null && ticketInvoice.IsPaid)
                {
                    paidTickets.Add(ticket);
                }
            }

            return paidTickets;
        }

        public Ticket GetTicketById(int id)
        {
            return ticketDataStore.GetById(id);
        }

        public List<Ticket> GetTicketsByUserId(int userId)
        {
            return ticketDataStore.GetByUserId(userId);
        }
    }
}
