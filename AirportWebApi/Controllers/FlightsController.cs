using System.Text;
using System.Text.Json;
using AirportWebApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using RabbitMQ.Client;

namespace AirportWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FlightsController : ControllerBase {
	private readonly FlightContext _flightContext;
	private readonly IChannel _channel;
	public FlightsController(FlightContext flightContext, IChannel channel) {
		_flightContext = flightContext;
		_channel = channel;
	}

	// For debugging purposes.
	[HttpGet]
	public async Task<IEnumerable<Flight>> GetFlights() {
		return await _flightContext.Flights.ToListAsync();
	}
	
	[HttpPost]
	public async Task<IActionResult> CreateFlight([FromBody] Flight flight) {
		await _flightContext.Flights.AddAsync(flight);
		await _flightContext.SaveChangesAsync();
		await PublishFlightsToExchange();
		return Ok();
	}

	// Method for publishing flights to the exchange. It works like this:
	// 1. Get all flights.
	// 2. Serialize flights to json.
	// 3. Get bytes from json that will work as body.
	// 4. Publish the body that consists of flights to the exchange,
		// so the flight information screens can see the new data.
	private async Task PublishFlightsToExchange() {
		var flights = await _flightContext.Flights.ToListAsync();
		string json = JsonSerializer.Serialize(flights);
		byte[] body = Encoding.UTF8.GetBytes(json);
		await _channel.BasicPublishAsync("flights", string.Empty, body);
	}
}