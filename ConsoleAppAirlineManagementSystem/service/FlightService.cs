using ConsoleAppAirlineManagementSystem.Model;
using ConsoleAppAirlineManagementSystem.Repository;
using System;
using System.Collections.Generic;

namespace ConsoleAppAirlineManagementSystem.Services
{
    public class FlightService : IFlightService
    {
        private readonly FlightRepository _repo = new FlightRepository();

        public List<FlightDetailsModel> GetAllFlights()
        {
            return _repo.GetAllFlights();
        }

        public FlightDetailsModel GetFlightById(int id)
        {
            return _repo.GetFlightById(id);
        }

        public bool AddFlight(int flightId, int depAirportId, DateTime depDate, TimeSpan depTime,
                              int arrAirportId, DateTime arrDate, TimeSpan arrTime)
        {
            return _repo.AddFlight(flightId, depAirportId, depDate, depTime, arrAirportId, arrDate, arrTime);
        }

        public bool UpdateFlight(int airlineFlightId, int flightId, int depAirportId, DateTime depDate, TimeSpan depTime,
                                 int arrAirportId, DateTime arrDate, TimeSpan arrTime)
        {
            return _repo.UpdateFlight(airlineFlightId, flightId, depAirportId, depDate, depTime, arrAirportId, arrDate, arrTime);
        }

        public bool DeleteFlight(int airlineFlightId)
        {
            return _repo.DeleteFlight(airlineFlightId);
        }
    }
}
