using BusTicketBooking.Models;

namespace BusTicketBooking.Repositories
{
    public class TicketDataStore : ITicketDataStore
    {
        private List<Ticket> tickets = new List<Ticket>();
        private int nextId = 1;

        public void Add(Ticket ticket)
        {
            ticket.Id = nextId;
            nextId = nextId + 1;

            tickets.Add(ticket);
        }

        public List<Ticket> GetAll()
        {
            return tickets;
        }

        public Ticket GetById(int id)
        {
            for (int i = 0; i < tickets.Count; i++)
            {
                Ticket currentTicket = tickets[i];

                if (currentTicket.Id == id)
                {
                    return currentTicket;
                }
            }

            return null;
        }

        public List<Ticket> GetByUserId(int userId)
        {
            List<Ticket> userTickets = new List<Ticket>();

            foreach (Ticket ticket in tickets)
            {
                if (ticket.UserId == userId)
                {
                    userTickets.Add(ticket);
                }
            }

            return userTickets;
        }

        public List<Ticket> GetByScheduleId(int scheduleId)
        {
            List<Ticket> scheduleTickets = new List<Ticket>();

            foreach (Ticket ticket in tickets)
            {
                if (ticket.ScheduleId == scheduleId)
                {
                    scheduleTickets.Add(ticket);
                }
            }

            return scheduleTickets;
        }

        public Ticket GetByScheduleAndSeat(int scheduleId, string seatNumber)
        {
            foreach (Ticket ticket in tickets)
            {
                if (ticket.ScheduleId == scheduleId && ticket.SeatNumber == seatNumber)
                {
                    return ticket;
                }
            }

            return null;
        }
    }
}
