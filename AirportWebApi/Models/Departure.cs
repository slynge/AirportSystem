namespace AirportWebApi.Models;

public class Departure {
	public string FlightNumber { get; set; }
	public string Destination { get; set; }
	public DateTime DepartureTime { get; set; }
	public string Gate { get; set; }
	public Status Status { get; set; }
}

public enum Status {
	ON_TIME,
	DELAYED,
	BOARDING,
	DEPARTED,
	CANCELLED
}