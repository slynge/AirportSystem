using Microsoft.EntityFrameworkCore;

namespace Models;
[PrimaryKey("FlightNumber")]
public class Flight {
	public string FlightNumber { get; init; }
	public string? Destination { get; set; }
	public DateTime? DepartureTime { get; set; }
	public string? Gate { get; set; }
	public bool IsInternational { get; set; }
	public Status? Status { get; set; }

	public Flight() {
	}

	public Flight(string flightNumber, string? destination, DateTime? departureTime, string? gate, bool isInternational, Status? status) {
		FlightNumber = flightNumber;
		Destination = destination;
		DepartureTime = departureTime;
		Gate = gate;
		Status = status;
		IsInternational = isInternational;
	}
	
	// Copy constructor
	public Flight(Flight flight) : this(flight.FlightNumber, flight.Destination, flight.DepartureTime, flight.Gate, flight.IsInternational, flight.Status) {
	}

	protected bool Equals(Flight other) {
		return FlightNumber.Equals(other.FlightNumber);
	}

	public override bool Equals(object? obj) {
		if (obj is null) return false;
		if (ReferenceEquals(this, obj)) return true;
		if (obj.GetType() != GetType()) return false;
		return Equals((Flight)obj);
	}

	public override int GetHashCode() {
		return FlightNumber.GetHashCode();
	}
}
