using ConsoleAppAirlineManagementSystem.Model;
using System;
using System.Collections.Generic;

namespace ConsoleAppAirlineManagementSystem.Services
{
    public interface IFlightService
    {
        List<FlightDetailsModel> GetAllFlights();
        FlightDetailsModel GetFlightById(int id);
        bool AddFlight(int flightId, int depAirportId, DateTime depDate, TimeSpan depTime,
                       int arrAirportId, DateTime arrDate, TimeSpan arrTime);
        bool UpdateFlight(int airlineFlightId, int flightId, int depAirportId, DateTime depDate, TimeSpan depTime,
                          int arrAirportId, DateTime arrDate, TimeSpan arrTime);
        bool DeleteFlight(int airlineFlightId);
    }
}
