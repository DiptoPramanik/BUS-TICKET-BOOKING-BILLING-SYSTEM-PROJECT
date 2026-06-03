using BusTicketBooking.Models;
using BusTicketBooking.Repositories;

namespace BusTicketBooking.Services
{
    public class ScheduleManagementService
    {
        private readonly IScheduleDataStore scheduleDataStore;
        private readonly IBusDataStore busDataStore;

        public ScheduleManagementService(IScheduleDataStore scheduleDataStore, IBusDataStore busDataStore)
        {
            this.scheduleDataStore = scheduleDataStore;
            this.busDataStore = busDataStore;
        }

        public Schedule CreateSchedule(int busId, string from, string to, DateTime departureTime, decimal fare)
        {
            Schedule schedule = new Schedule();

            schedule.BusId = busId;
            schedule.From = from;
            schedule.To = to;
            schedule.DepartureTime = departureTime;
            schedule.Fare = fare;

            scheduleDataStore.Add(schedule);

            return schedule;
        }

        public List<Schedule> GetAllSchedules()
        {
            return scheduleDataStore.GetAll();
        }

        public Schedule GetScheduleById(int id)
        {
            return scheduleDataStore.GetById(id);
        }

        public Bus GetBusForSchedule(int scheduleId)
        {
            Schedule schedule = scheduleDataStore.GetById(scheduleId);

            if (schedule == null)
            {
                return null;
            }

            Bus bus = busDataStore.GetById(schedule.BusId);

            return bus;
        }
    }
}
