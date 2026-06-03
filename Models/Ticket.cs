namespace BusTicketBooking.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ScheduleId { get; set; }
        public string SeatNumber { get; set; }
        public DateTime BookingDate { get; set; }
    }
}
