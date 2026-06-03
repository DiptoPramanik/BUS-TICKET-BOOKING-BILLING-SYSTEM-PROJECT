using BusTicketBooking.Models;
using BusTicketBooking.Enums;

namespace BusTicketBooking.Helpers
{
    public static class SeatLayoutRenderer
    {
        public static void DisplayLayout(Bus bus, Func<string, SeatStatus> getSeatStatus)
        {
            Console.WriteLine("Seat Layout (X=booked, H=held, [ ]=available):");
            Console.WriteLine();

            if (bus is BusinessBus)
            {
                for (int row = 1; row <= 9; row++)
                {
                    string seatA = GetSeatDisplay(row + "A", getSeatStatus);
                    string seatB = GetSeatDisplay(row + "B", getSeatStatus);
                    string seatC = GetSeatDisplay(row + "C", getSeatStatus);
                    Console.WriteLine("  Row " + row + ":    " + seatA + "  |  " + seatB + " " + seatC);
                }
            }
            else if (bus is EconomyBus)
            {
                for (int row = 1; row <= 9; row++)
                {
                    string seatA = GetSeatDisplay(row + "A", getSeatStatus);
                    string seatB = GetSeatDisplay(row + "B", getSeatStatus);
                    string seatC = GetSeatDisplay(row + "C", getSeatStatus);
                    string seatD = GetSeatDisplay(row + "D", getSeatStatus);
                    Console.WriteLine("  Row " + row + ":    " + seatA + " " + seatB + "  |  " + seatC + " " + seatD);
                }
            }
        }

        private static string GetSeatDisplay(string seatNumber, Func<string, SeatStatus> getSeatStatus)
        {
            SeatStatus status = getSeatStatus(seatNumber);

            if (status == SeatStatus.Confirmed)
            {
                return "[X:" + seatNumber + "]";
            }

            if (status == SeatStatus.Held)
            {
                return "[H:" + seatNumber + "]";
            }

            return "[ :" + seatNumber + "]";
        }
    }
}
