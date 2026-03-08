using Models;
using Microsoft.EntityFrameworkCore;

namespace AirportWebApi.Data;

public class FlightContext : DbContext {
	public FlightContext(DbContextOptions options) : base(options) {
	}
	public DbSet<Flight> Flights { get; set; }
	
	public async Task<bool> AddFlightAsync(Flight flight) {
		if (await Flights.ContainsAsync(flight)) {
			return false;
		}
		await Flights.AddAsync(flight);
		await SaveChangesAsync();
		return true;

	}
	
	public async Task<Flight?> UpdateFlightAsync(string flightNumber, Flight flight) {
		if (!flightNumber.Equals(flight.FlightNumber)) {
			throw new ArgumentException("Flight number in URL does not match the flight object.");
		}
		
		Flight? updatedFlight = await Flights.FindAsync(flightNumber);
		Flight? oldFlight = null;

		if (updatedFlight is not null) {
			oldFlight = new Flight(updatedFlight);
			updatedFlight.Destination = flight.Destination ?? updatedFlight.Destination;
			updatedFlight.DepartureTime = flight.DepartureTime ?? updatedFlight.DepartureTime;
			updatedFlight.Gate = flight.Gate ?? updatedFlight.Gate;
			updatedFlight.IsInternational = flight.IsInternational;
			updatedFlight.Status = flight.Status ?? updatedFlight.Status;
			await SaveChangesAsync();
		}

		return oldFlight;
	}

	public async Task<Flight?> DeleteFlightByFlightNumberAsync(string flightNumber) {
		Flight? foundFlight = await Flights.FindAsync(flightNumber);
		if (foundFlight is not null) {
			Flights.Remove(foundFlight);
			await SaveChangesAsync();
		}

		return foundFlight;
	}
	
}