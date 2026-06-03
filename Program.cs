using BusTicketBooking.Models;
using BusTicketBooking.Services;
using BusTicketBooking.Repositories;
using BusTicketBooking.Helpers;
using BusTicketBooking.Enums;

namespace BusTicketBooking
{
    class Program
    {
        static void Main(string[] args)
        {
            UserDataStore userDataStore = new UserDataStore();
            BusDataStore busDataStore = new BusDataStore();
            ScheduleDataStore scheduleDataStore = new ScheduleDataStore();
            TicketDataStore ticketDataStore = new TicketDataStore();
            InvoiceDataStore invoiceDataStore = new InvoiceDataStore();

            UserManagementService userManagementService = new UserManagementService(userDataStore);
            BusManagementService busManagementService = new BusManagementService(busDataStore);
            ScheduleManagementService scheduleManagementService = new ScheduleManagementService(scheduleDataStore, busDataStore);

            TicketBookingService ticketBookingService = new TicketBookingService(
                ticketDataStore, invoiceDataStore,
                scheduleDataStore, busDataStore,
                userDataStore);

            while (true)
            {
                Console.WriteLine("\n--- Bus Ticket Booking System ---\n");
                Console.WriteLine("1. Create User");
                Console.WriteLine("2. Show Users");
                Console.WriteLine("3. Create Bus");
                Console.WriteLine("4. Show Buses");
                Console.WriteLine("5. Create Schedule");
                Console.WriteLine("6. Show Schedules");
                Console.WriteLine("7. Show Schedule Details");
                Console.WriteLine("8. Book Ticket");
                Console.WriteLine("9. Show Invoices of a User");
                Console.WriteLine("10. Pay Invoice");
                Console.WriteLine("11. Show Tickets of a User");
                Console.WriteLine("12. Exit");
                Console.Write("\nEnter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": CreateUser(userManagementService); break;
                    case "2": ShowUsers(userManagementService); break;
                    case "3": CreateBus(busManagementService); break;
                    case "4": ShowBuses(busManagementService); break;
                    case "5": CreateSchedule(scheduleManagementService, busManagementService); break;
                    case "6": ShowSchedules(scheduleManagementService, busManagementService); break;
                    case "7": ShowScheduleDetails(scheduleManagementService, busManagementService, ticketBookingService); break;
                    case "8": BookTicket(userManagementService, scheduleManagementService, busManagementService, ticketBookingService); break;
                    case "9": ShowUserInvoices(userManagementService, ticketBookingService); break;
                    case "10": PayInvoice(ticketBookingService); break;
                    case "11": ShowUserTickets(userManagementService, scheduleManagementService, busManagementService, ticketBookingService); break;
                    case "12": return;
                    default: Console.WriteLine("Invalid choice. Please try again."); break;
                }
            }
        }

        static void CreateUser(UserManagementService userManagementService)
        {
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("\nName cannot be empty.");
                return;
            }

            Console.Write("Enter Mobile: ");
            string mobile = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(mobile))
            {
                Console.WriteLine("\nMobile cannot be empty.");
                return;
            }

            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("\nEmail cannot be empty.");
                return;
            }

            User newUser = userManagementService.CreateUser(name, mobile, email);

            Console.WriteLine("\nUser created successfully! User ID: " + newUser.Id);
        }

        static void ShowUsers(UserManagementService userManagementService)
        {
            List<User> users = userManagementService.GetAllUsers();

            if (users.Count == 0)
            {
                Console.WriteLine("\nNo users found.");
                return;
            }

            Console.WriteLine("\n--- Users ---");

            foreach (User currentUser in users)
            {
                Console.WriteLine("ID: " + currentUser.Id
                    + " | Name: " + currentUser.Name
                    + " | Mobile: " + currentUser.Mobile
                    + " | Email: " + currentUser.Email);
            }
        }

        static void CreateBus(BusManagementService busManagementService)
        {
            Console.WriteLine("Select Bus Type:");
            Console.WriteLine("1. Business");
            Console.WriteLine("2. Economy");
            Console.Write("Enter choice: ");

            string selectedOption = Console.ReadLine();

            BusType busType;

            if (selectedOption == "1")
            {
                busType = BusType.Business;
            }
            else if (selectedOption == "2")
            {
                busType = BusType.Economy;
            }
            else
            {
                Console.WriteLine("\nInvalid bus type.");
                return;
            }

            Console.Write("Enter Coach Number: ");
            string coachNumber = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(coachNumber))
            {
                Console.WriteLine("\nCoach number cannot be empty.");
                return;
            }

            Bus createdBus = busManagementService.CreateBus(busType, coachNumber);

            Console.WriteLine("\nBus Created Successfully! Bus ID: " + createdBus.Id);
        }

        static void ShowBuses(BusManagementService busManagementService)
        {
            List<Bus> buses = busManagementService.GetAllBuses();

            if (buses.Count == 0)
            {
                Console.WriteLine("\nNo buses found.");
                return;
            }

            Console.WriteLine("\n--- Buses ---");

            foreach (Bus bus in buses)
            {
                Console.WriteLine("ID: " + bus.Id
                    + " | Coach No: " + bus.CoachNo
                    + " | Type: " + bus.Type
                    + " | Capacity: " + bus.Capacity);
            }
        }

        static void CreateSchedule(ScheduleManagementService scheduleManagementService, BusManagementService busManagementService)
        {
            List<Bus> allBuses = busManagementService.GetAllBuses();

            if (allBuses.Count == 0)
            {
                Console.WriteLine("\nNo buses found. Please create a bus first.");
                return;
            }

            Console.WriteLine("\nAvailable Buses:");

            foreach (Bus availableBus in allBuses)
            {
                Console.WriteLine("ID: " + availableBus.Id
                    + " | Coach No: " + availableBus.CoachNo
                    + " | Type: " + availableBus.Type);
            }

            Console.Write("\nEnter Bus ID: ");
            bool busIdResult = int.TryParse(Console.ReadLine(), out int busId);

            if (busIdResult == false)
            {
                Console.WriteLine("\nInvalid Bus ID.");
                return;
            }

            Bus foundBus = busManagementService.GetBusById(busId);

            if (foundBus == null)
            {
                Console.WriteLine("\nInvalid Bus ID.");
                return;
            }

            Console.Write("Enter Departure City: ");
            string departureCity = Console.ReadLine();

            Console.Write("Enter Arrival City: ");
            string arrivalCity = Console.ReadLine();

            Console.Write("Enter Departure Date (yyyy-MM-dd): ");
            bool dateResult = DateTime.TryParse(Console.ReadLine(), out DateTime departureDate);

            if (dateResult == false)
            {
                Console.WriteLine("\nInvalid date format.");
                return;
            }

            Console.Write("Enter Departure Time (HH:mm): ");
            bool timeResult = TimeSpan.TryParse(Console.ReadLine(), out TimeSpan departureTime);

            if (timeResult == false)
            {
                Console.WriteLine("\nInvalid time format.");
                return;
            }

            departureDate = departureDate.Date + departureTime;

            if (departureDate <= DateTime.Now)
            {
                Console.WriteLine("\nDeparture date and time must be in the future.");
                return;
            }

            Console.Write("Enter Fare (Taka): ");
            string fareInput = Console.ReadLine();

            bool fareResult = decimal.TryParse(fareInput, out decimal fare);

            if (fareResult == false || fare <= 0)
            {
                Console.WriteLine("\nInvalid fare. Must be a positive amount.");
                return;
            }

            Schedule newSchedule = scheduleManagementService.CreateSchedule(
                busId, departureCity, arrivalCity, departureDate, fare);

            Console.WriteLine("\nSchedule created successfully! Schedule ID: " + newSchedule.Id);
        }

        static void ShowSchedules(ScheduleManagementService scheduleManagementService, BusManagementService busManagementService)
        {
            List<Schedule> schedules = scheduleManagementService.GetAllSchedules();

            if (schedules.Count == 0)
            {
                Console.WriteLine("\nNo schedules found.");
                return;
            }

            Console.WriteLine("\n--- Schedules ---");

            foreach (Schedule existingSchedule in schedules)
            {
                Bus scheduleBus = busManagementService.GetBusById(existingSchedule.BusId);

                string busInfo;

                if (scheduleBus != null)
                {
                    busInfo = "Coach: " + scheduleBus.CoachNo + " (" + scheduleBus.Type + ")";
                }
                else
                {
                    busInfo = "Unknown Bus";
                }

                Console.WriteLine("ID: " + existingSchedule.Id
                    + " | " + busInfo
                    + " | " + existingSchedule.From + " -> " + existingSchedule.To
                    + " | " + existingSchedule.DepartureTime.ToString("yyyy-MM-dd HH:mm")
                    + " | Fare: " + existingSchedule.Fare + " Taka");
            }
        }

        static void ShowScheduleDetails(
            ScheduleManagementService scheduleManagementService,
            BusManagementService busManagementService,
            TicketBookingService ticketBookingService)
        {
            Console.Write("Enter Schedule ID: ");
            bool idResult = int.TryParse(Console.ReadLine(), out int scheduleId);

            if (idResult == false)
            {
                Console.WriteLine("\nInvalid Schedule ID.");
                return;
            }

            Schedule schedule = scheduleManagementService.GetScheduleById(scheduleId);

            if (schedule == null)
            {
                Console.WriteLine("\nInvalid Schedule ID.");
                return;
            }

            Bus bus = busManagementService.GetBusById(schedule.BusId);

            if (bus == null)
            {
                Console.WriteLine("\nBus not found for this schedule.");
                return;
            }

            Console.WriteLine("\n--- Schedule Details ---\n");
            Console.WriteLine("Bus ID: " + bus.Id
                + " | Coach No: " + bus.CoachNo
                + " | Type: " + bus.Type);
            Console.WriteLine("From: " + schedule.From);
            Console.WriteLine("To: " + schedule.To);
            Console.WriteLine();
            Console.WriteLine("Departure Time: " + schedule.DepartureTime.ToString("HH:mm"));
            Console.WriteLine("Fare: " + schedule.Fare + " Taka");
            Console.WriteLine();
            Console.WriteLine("Total Seats: " + bus.Capacity);
            Console.WriteLine();

            SeatLayoutRenderer.DisplayLayout(bus, seat => ticketBookingService.GetSeatStatus(scheduleId, seat));

            Console.WriteLine();
        }

        static void BookTicket(
            UserManagementService userManagementService,
            ScheduleManagementService scheduleManagementService,
            BusManagementService busManagementService,
            TicketBookingService ticketBookingService)
        {
            List<Schedule> schedules = scheduleManagementService.GetAllSchedules();

            if (schedules.Count == 0)
            {
                Console.WriteLine("\nNo schedules found.");
                return;
            }

            Console.WriteLine("\nAvailable Schedules:");

            foreach (Schedule availableSchedule in schedules)
            {
                Bus scheduleBus = busManagementService.GetBusById(availableSchedule.BusId);

                string busInfo = "N/A";

                if (scheduleBus != null)
                {
                    busInfo = scheduleBus.CoachNo;
                }

                Console.WriteLine("ID: " + availableSchedule.Id
                    + " | " + availableSchedule.From + " -> " + availableSchedule.To
                    + " | " + availableSchedule.DepartureTime.ToString("yyyy-MM-dd HH:mm")
                    + " | Fare: " + availableSchedule.Fare + " Taka"
                    + " | Bus: " + busInfo);
            }

            Console.Write("\nEnter User ID: ");
            bool userIdResult = int.TryParse(Console.ReadLine(), out int userId);

            if (userIdResult == false)
            {
                Console.WriteLine("\nInvalid User ID.");
                return;
            }

            User customer = userManagementService.GetUserById(userId);

            if (customer == null)
            {
                Console.WriteLine("\nInvalid User ID.");
                return;
            }

            Console.Write("Enter Schedule ID: ");
            bool scheduleIdResult = int.TryParse(Console.ReadLine(), out int scheduleId);

            if (scheduleIdResult == false)
            {
                Console.WriteLine("\nInvalid Schedule ID.");
                return;
            }

            Schedule schedule = scheduleManagementService.GetScheduleById(scheduleId);

            if (schedule == null)
            {
                Console.WriteLine("\nInvalid Schedule ID.");
                return;
            }

            if (schedule.DepartureTime <= DateTime.Now)
            {
                Console.WriteLine("\nCannot book tickets for a past schedule.");
                return;
            }

            Bus selectedBus = busManagementService.GetBusById(schedule.BusId);

            if (selectedBus == null)
            {
                Console.WriteLine("\nBus not found.");
                return;
            }

            SeatLayoutRenderer.DisplayLayout(selectedBus, seat => ticketBookingService.GetSeatStatus(scheduleId, seat));

            Console.WriteLine();

            Console.Write("Enter Seat Number (e.g., 1A): ");
            string enteredSeat = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(enteredSeat))
            {
                Console.WriteLine("\nInvalid Seat Number.");
                return;
            }

            string seatNumber = enteredSeat.ToUpper();

            if (selectedBus.IsValidSeat(seatNumber) == false)
            {
                Console.WriteLine("\nInvalid Seat Number.");
                return;
            }

            SeatStatus seatStatus = ticketBookingService.GetSeatStatus(scheduleId, seatNumber);

            if (seatStatus == SeatStatus.Confirmed)
            {
                Console.WriteLine("\nSeat " + seatNumber + " is already booked.");
                Console.WriteLine("Please choose another seat.");
                return;
            }

            if (seatStatus == SeatStatus.Held)
            {
                Console.WriteLine("\nSeat " + seatNumber + " is currently on hold.");
                Console.WriteLine("Please wait 5 minutes and try again.");
                return;
            }

            Invoice generatedInvoice = null;

            Ticket ticket = ticketBookingService.BookTicket(userId, scheduleId, seatNumber, out generatedInvoice);

            Console.WriteLine("\nTicket Booked Successfully!\n");
            Console.WriteLine("Ticket ID: " + ticket.Id + " | Seat: " + ticket.SeatNumber);
            Console.WriteLine("Invoice ID: " + generatedInvoice.Id + " | Amount: " + generatedInvoice.Amount);
        }

        static void ShowUserInvoices(UserManagementService userManagementService, TicketBookingService ticketBookingService)
        {
            Console.Write("Enter User ID: ");
            bool idResult = int.TryParse(Console.ReadLine(), out int userId);

            if (idResult == false)
            {
                Console.WriteLine("\nInvalid User ID.");
                return;
            }

            User existingUser = userManagementService.GetUserById(userId);

            if (existingUser == null)
            {
                Console.WriteLine("\nInvalid User ID.");
                return;
            }

            List<Invoice> invoices = ticketBookingService.GetInvoicesByUserId(userId);

            if (invoices.Count == 0)
            {
                Console.WriteLine("\nNo invoices found.");
                return;
            }

            Console.WriteLine("\n--- Invoices for " + existingUser.Name + " ---");

            foreach (Invoice currentInvoice in invoices)
            {
                string paidStatus;

                if (currentInvoice.IsPaid)
                {
                    paidStatus = "Yes";
                }
                else
                {
                    paidStatus = "No";
                }

                Console.WriteLine("Invoice ID: " + currentInvoice.Id
                    + " | Ticket ID: " + currentInvoice.TicketId
                    + " | Amount: " + currentInvoice.Amount
                    + " | Date: " + currentInvoice.Date.ToString("yyyy-MM-dd")
                    + " | Paid: " + paidStatus);
            }
        }

        static void PayInvoice(TicketBookingService ticketBookingService)
        {
            Console.Write("Enter Invoice ID: ");
            bool idResult = int.TryParse(Console.ReadLine(), out int invoiceId);

            if (idResult == false)
            {
                Console.WriteLine("\nInvalid Invoice ID.");
                return;
            }

            Invoice targetInvoice = ticketBookingService.GetInvoiceById(invoiceId);

            if (targetInvoice == null)
            {
                Console.WriteLine("\nInvalid Invoice ID.");
                return;
            }

            if (targetInvoice.IsPaid)
            {
                Console.WriteLine("\nInvoice is already paid.");
                return;
            }

            ticketBookingService.PayInvoice(invoiceId);

            Console.WriteLine("\nInvoice ID: " + targetInvoice.Id
                + " | Ticket ID: " + targetInvoice.TicketId
                + " | Amount: " + targetInvoice.Amount
                + " | Date: " + targetInvoice.Date.ToString("yyyy-MM-dd")
                + " | Paid: Yes");
        }

        static void ShowUserTickets(
            UserManagementService userManagementService,
            ScheduleManagementService scheduleManagementService,
            BusManagementService busManagementService,
            TicketBookingService ticketBookingService)
        {
            Console.Write("Enter User ID: ");
            bool idResult = int.TryParse(Console.ReadLine(), out int userId);

            if (idResult == false)
            {
                Console.WriteLine("\nInvalid User ID.");
                return;
            }

            User existingUser = userManagementService.GetUserById(userId);

            if (existingUser == null)
            {
                Console.WriteLine("\nInvalid User ID.");
                return;
            }

            List<Ticket> tickets = ticketBookingService.GetPaidTicketsByUserId(userId);

            if (tickets.Count == 0)
            {
                Console.WriteLine("\nNo paid tickets found for this user.");
                return;
            }

            Console.WriteLine("\n--- Tickets for " + existingUser.Name + " ---");

            foreach (Ticket userTicket in tickets)
            {
                Schedule ticketSchedule = scheduleManagementService.GetScheduleById(userTicket.ScheduleId);

                Bus ticketBus = null;

                if (ticketSchedule != null)
                {
                    ticketBus = busManagementService.GetBusById(ticketSchedule.BusId);
                }

                string coachNumber;

                if (ticketBus != null)
                {
                    coachNumber = ticketBus.CoachNo;
                }
                else
                {
                    coachNumber = "N/A";
                }

                string journeyDate;

                if (ticketSchedule != null)
                {
                    journeyDate = ticketSchedule.DepartureTime.ToString("yyyy-MM-dd");
                }
                else
                {
                    journeyDate = "N/A";
                }

                Console.WriteLine("Ticket ID: " + userTicket.Id
                    + " | Coach No: " + coachNumber
                    + " | Journey Date: " + journeyDate
                    + " | Seat: " + userTicket.SeatNumber);
            }
        }
    }
}
