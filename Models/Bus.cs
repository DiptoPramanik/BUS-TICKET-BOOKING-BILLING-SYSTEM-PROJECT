using BusTicketBooking.Enums;

namespace BusTicketBooking.Models
{
    public abstract class Bus
    {
        public int Id { get; set; }
        public string CoachNo { get; set; }
        public BusType Type { get; set; }
        public abstract int Capacity { get; }
        public abstract bool IsValidSeat(string seatNumber);
    }
}
