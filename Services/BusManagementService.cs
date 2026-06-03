using BusTicketBooking.Models;
using BusTicketBooking.Repositories;
using BusTicketBooking.Factories;
using BusTicketBooking.Enums;

namespace BusTicketBooking.Services
{
    public class BusManagementService
    {
        private readonly IBusDataStore busDataStore;

        public BusManagementService(IBusDataStore busDataStore)
        {
            this.busDataStore = busDataStore;
        }

        public Bus CreateBus(BusType type, string coachNo)
        {
            Bus bus = BusCreationFactory.CreateBus(type, coachNo);

            busDataStore.Add(bus);

            return bus;
        }

        public List<Bus> GetAllBuses()
        {
            return busDataStore.GetAll();
        }

        public Bus GetBusById(int id)
        {
            return busDataStore.GetById(id);
        }
    }
}
