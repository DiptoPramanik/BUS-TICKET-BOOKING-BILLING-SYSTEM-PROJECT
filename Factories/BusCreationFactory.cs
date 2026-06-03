using BusTicketBooking.Models;
using BusTicketBooking.Enums;

namespace BusTicketBooking.Factories
{
    public static class BusCreationFactory
    {
        public static Bus CreateBus(BusType type, string coachNumber)
        {
            Bus bus;

            if (type == BusType.Business)
            {
                bus = new BusinessBus();
            }
            else if (type == BusType.Economy)
            {
                bus = new EconomyBus();
            }
            else
            {
                throw new ArgumentException("Invalid bus type");
            }

            bus.CoachNo = coachNumber;
            return bus;
        }
    }
}
