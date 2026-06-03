using BusTicketBooking.Models;

namespace BusTicketBooking.Repositories
{
    public class ScheduleDataStore : IScheduleDataStore
    {
        private List<Schedule> schedules = new List<Schedule>();
        private int nextId = 1;

        public void Add(Schedule schedule)
        {
            schedule.Id = nextId;
            nextId = nextId + 1;

            schedules.Add(schedule);
        }

        public List<Schedule> GetAll()
        {
            return schedules;
        }

        public Schedule GetById(int id)
        {
            foreach (Schedule schedule in schedules)
            {
                if (schedule.Id == id)
                {
                    return schedule;
                }
            }

            return null;
        }
    }
}
