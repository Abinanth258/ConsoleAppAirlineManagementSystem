using ConsoleAppAirlineManagementSystem.Model;
using ConsoleAppAirlineManagementSystem.Services;
using System;
using System.Collections.Generic;


namespace ConsoleAppAirlineManagementSystem
{
    public class Program
    {
        #region Main method login
        static void Main()
        {
            var adminService = new AdminService();
            var flightService = new FlightService();

            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("        Admin Login        ");
            Console.ResetColor();

            AdminModel admin = null;

            // Login loop
            while (admin == null)
            {
                Console.Write("Username: ");
                string username = Console.ReadLine();

                Console.Write("Password: ");
                string password = Console.ReadLine();

                admin = adminService.Login(username, password);

                if (admin == null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid Username or Password. Try Again!\n");
                    Console.ResetColor();
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nLogin Successful! Welcome " + admin.Username);
            Console.ResetColor();

            // ===== Admin Menu =====
            while (true)
            {
                Console.WriteLine("\n                Admin Menu             ");
                Console.WriteLine("1. All Flights List");
                Console.WriteLine("2. Search Flight");
                Console.WriteLine("3. Add Flight");
                Console.WriteLine("4. Update Flight");
                Console.WriteLine("5. Delete Flight");
                Console.WriteLine("0. Exit");
                Console.Write("Select Option:(0-5) ");

                int choice = ReadInt();

                switch (choice)
                {
                    case 1: ListFlights(flightService); break;
                    case 2: SearchFlight(flightService); break;
                    case 3: AddFlight(flightService); break;
                    case 4: UpdateFlight(flightService); break;
                    case 5: DeleteFlight(flightService); break;

                    case 0:
                        Console.WriteLine("Thank You!");
                        Console.ReadKey();
                        return;
                }
            }
        }
        #endregion

        #region login validaiiton

        static int ReadInt()
        {
            int value;
            while (!int.TryParse(Console.ReadLine(), out value))
                Console.Write("Invalid input! Enter a number: ");
            return value;
        }

        static DateTime ReadDate()
        {
            DateTime date;
            while (!DateTime.TryParse(Console.ReadLine(), out date))
                Console.Write("Invalid date! Enter again (yyyy-mm-dd): ");
            return date;
        }
       
        static TimeSpan ReadTime()
        {
            TimeSpan time;
            while (!TimeSpan.TryParse(Console.ReadLine(), out time))
                Console.Write("Invalid time! Enter again (HH:mm): ");
            return time;
        }
        #endregion
        #region List Flights 
        static void ListFlights(FlightService service)
        {
            var flights = service.GetAllFlights();

            if (flights.Count == 0)
            {
                Console.WriteLine("\nNo Flight Data Available.");
                return;
            }

            Console.WriteLine("\nID | FlightNo | Departure Airport           | Dep Date    | Dep Time | Arrival Airport");
            Console.WriteLine("------------------------------------------------------------------------------------------");

            foreach (var f in flights)
            {
                Console.WriteLine(
                    $"{f.AirlineFlightId,-3}| {f.FlightNumber,-9}| {f.DepartureAirport,-27}| {f.DepartureDate:dd-MM-yyyy} | {f.DepartureTime:hh\\:mm}   | {f.ArrivalAirport}"
                );
            }

            Console.WriteLine("------------------------------------------------------------------------------------------");
        }
        #endregion

        #region Search flights
        static void SearchFlight(FlightService service)
        {
            Console.WriteLine("\nSearch Flight By:");
            Console.WriteLine("1. AirlineFlightId");
            Console.WriteLine("2. Departure Time (HH:mm)");
            Console.Write("Choose option: ");

            int option = ReadInt();

            // ---- Search by ID ----
            if (option == 1)
            {
                Console.Write("Enter AirlineFlightId: ");
                int id = ReadInt();

                var flight = service.GetFlightById(id);

                if (flight == null)
                {
                    Console.WriteLine("Flight Not Found");
                    return;
                }

                PrintSingleFlight(flight);
            }

            // ---- Search by Departure Time ----
            else if (option == 2)
            {
                Console.Write("Enter Departure Time (HH:mm): ");
                TimeSpan time = ReadTime();

                var flights = service.GetAllFlights();
                var result = flights.FindAll(f => f.DepartureTime == time);

                if (result.Count == 0)
                {
                    Console.WriteLine("No Flights Found at that time.");
                    return;
                }

                Console.WriteLine("\nFlights Found:");
                foreach (var f in result)
                {
                    PrintSingleFlight(f);
                }
            }
            else
            {
                Console.WriteLine("Invalid Option");
            }
        }
        
        static void PrintSingleFlight(FlightDetailsModel f)
        {
            Console.WriteLine("\n---------------------------------------------");
            Console.WriteLine($"Flight Number   : {f.FlightNumber}");
            Console.WriteLine($"Departure       : {f.DepartureAirport}");
            Console.WriteLine($"Departure Date  : {f.DepartureDate:dd-MM-yyyy}");
            Console.WriteLine($"Departure Time  : {f.DepartureTime:hh\\:mm}");
            Console.WriteLine($"Arrival         : {f.ArrivalAirport}");
            Console.WriteLine($"Arrival Date    : {f.ArrivalDate:dd-MM-yyyy}");
            Console.WriteLine($"Arrival Time    : {f.ArrivalTime:hh\\:mm}");
            Console.WriteLine("---------------------------------------------");
        }
#endregion


        #region' Add Flight
        static void AddFlight(FlightService service)
        {
            Console.Write("FlightId: ");
            int fid = ReadInt();

            Console.Write("DepartureAirportId: ");
            int depA = ReadInt();

            Console.Write("DepartureDate (yyyy-mm-dd): ");
            DateTime depD = ReadDate();

            Console.Write("DepartureTime (HH:mm): ");
            TimeSpan depT = ReadTime();

            Console.Write("ArrivalAirportId: ");
            int arrA = ReadInt();

            Console.Write("ArrivalDate (yyyy-mm-dd): ");
            DateTime arrD = ReadDate();

            Console.Write("ArrivalTime (HH:mm): ");
            TimeSpan arrT = ReadTime();

            bool result = service.AddFlight(fid, depA, depD, depT, arrA, arrD, arrT);

            Console.WriteLine(result ? "Flight Added Successfully!" : "Flight Add Failed!");
        }
        #endregion

        #region Update Flights
        static void UpdateFlight(FlightService service)
        {
            Console.Write("AirlineFlightId to Update: ");
            int uid = ReadInt();

            Console.Write("New FlightId: ");
            int fid = ReadInt();

            Console.Write("New DepartureAirportId: ");
            int depA = ReadInt();

            Console.Write("New DepartureDate: ");
            DateTime depD = ReadDate();

            Console.Write("New DepartureTime: ");
            TimeSpan depT = ReadTime();

            Console.Write("New ArrivalAirportId: ");
            int arrA = ReadInt();

            Console.Write("New ArrivalDate: ");
            DateTime arrD = ReadDate();

            Console.Write("New ArrivalTime: ");
            TimeSpan arrT = ReadTime();

            bool result = service.UpdateFlight(uid, fid, depA, depD, depT, arrA, arrD, arrT);

            Console.WriteLine(result ? "Flight Updated Successfully!" : "Flight Update Failed!");
        }
        #endregion

        #region Delete Flight
        static void DeleteFlight(FlightService service)
        {
            Console.Write("AirlineFlightId to Delete: ");
            int did = ReadInt();

            bool result = service.DeleteFlight(did);

            Console.WriteLine(result ? "Flight Deleted Successfully!" : "Delete Failed!");
        }
        #endregion
    }
}
