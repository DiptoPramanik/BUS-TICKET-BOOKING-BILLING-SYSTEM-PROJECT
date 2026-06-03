using BusTicketBooking.Enums;

namespace BusTicketBooking.Models
{
    public class EconomyBus : Bus
    {
        public EconomyBus()
        {
            Type = BusType.Economy;
        }

        public override int Capacity
        {
            get
            {
                return 36;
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

            if (colChar == 'A' || colChar == 'B' || colChar == 'C' || colChar == 'D')
            {
                return true;
            }

            return false;
        }
    }
}
