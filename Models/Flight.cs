using AirportWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Models;
[PrimaryKey("FlightNumber")]
public class Flight {
	public required string FlightNumber { get; init; }
	public string Destination { get; set; }
	public DateTime DepartureTime { get; set; }
	public string Gate { get; set; }
	public Status Status { get; set; }

	public Flight(string flightNumber, string destination, DateTime departureTime, string gate, Status status) {
		FlightNumber = flightNumber;
		Destination = destination;
		DepartureTime = departureTime;
		Gate = gate;
		Status = status;
	}
}
