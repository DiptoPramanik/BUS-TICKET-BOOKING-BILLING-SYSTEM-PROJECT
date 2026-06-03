namespace BusTicketBooking.Models
{
    public class Schedule
    {
        public int Id { get; set; }
        public int BusId { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public DateTime DepartureTime { get; set; }
        public decimal Fare { get; set; }
    }
}
