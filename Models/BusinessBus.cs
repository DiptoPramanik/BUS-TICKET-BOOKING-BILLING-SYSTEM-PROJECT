using BusTicketBooking.Enums;

namespace BusTicketBooking.Models
{
    public class BusinessBus : Bus
    {
        public BusinessBus()
        {
            Type = BusType.Business;
        }

        public override int Capacity
        {
            get
            {
                return 27;
            }
        }

        public override bool IsValidSeat(string seatNumber)
        {
            if (string.IsNullOrEmpty(seatNumber))
            {
                return false;
            }

            if (seatNumber.Length != 2)
            {
                return false;
            }

            char rowChar = seatNumber[0];
            char colChar = seatNumber[1];

            if (rowChar < '1' || rowChar > '9')
            {
                return false;
            }

            if (colChar == 'A' || colChar == 'B' || colChar == 'C')
            {
                return true;
            }

            return false;
        }
    }
}
