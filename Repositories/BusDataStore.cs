using BusTicketBooking.Models;

namespace BusTicketBooking.Repositories
{
    public class BusDataStore : IBusDataStore
    {
        private List<Bus> buses = new List<Bus>();
        private int nextId = 1;

        public void Add(Bus bus)
        {
            bus.Id = nextId;
            nextId = nextId + 1;

            buses.Add(bus);
        }

        public List<Bus> GetAll()
        {
            return buses;
        }

        public Bus GetById(int id)
        {
            foreach (Bus bus in buses)
            {
                if (bus.Id == id)
                {
                    return bus;
                }
            }

            return null;
        }
    }
}
