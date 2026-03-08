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
	public async Task<IEnumerable<Flight>> GetFlightsAsync() {
		return await _flightContext.Flights.ToListAsync();
	}
	
	[HttpPost]
	public async Task<IActionResult> CreateFlightAsync([FromBody] Flight flight) {
		bool addedFlight = await _flightContext.AddFlightAsync(flight);
		if (addedFlight) {
			await PublishFlightsToExchangeAsync(flight.IsInternational);
		}
		return addedFlight 
			? Ok($"The flight with flight number {flight.FlightNumber} was created and added successfully to set.") 
			: Conflict($"A flight with the given flight number {flight.FlightNumber} already exists in the set.");
	}
	
	[HttpPut]
	[Route("{flightNumber}")]
	public async Task<IActionResult> UpdateFlightByFlightNumberAsync([FromRoute] string flightNumber, [FromBody] Flight updatedFlight) {
		try {
			Flight? oldFlight = await _flightContext.UpdateFlightAsync(flightNumber, updatedFlight);
			if (oldFlight is not null) {
				// Edge case if updated flight has changed from domestic --> international or vice versa
				// then give update to both topics for domestic and international flights.
				if (oldFlight.IsInternational != updatedFlight.IsInternational) {
					await PublishFlightsToExchangeAsync(updatedFlight.IsInternational);
					await PublishFlightsToExchangeAsync(!updatedFlight.IsInternational);
				}
				else {
					await PublishFlightsToExchangeAsync(updatedFlight.IsInternational);
				}
			}
			return oldFlight is not null
				? Ok($"The flight in the set with matching flight number {updatedFlight.FlightNumber} was updated.")
				: NotFound($"The flight with flight number {updatedFlight.FlightNumber} was not in set.");
		}
		catch (ArgumentException argumentException) {
			return BadRequest(argumentException.Message);
		}
	}
	
	[HttpDelete]
	[Route("{flightNumber}")]
	public async Task<IActionResult> DeleteFlightByFlightNumberAsync([FromRoute] string flightNumber) {
		Flight? deletedFlight = await _flightContext.DeleteFlightByFlightNumberAsync(flightNumber);
		if (deletedFlight is not null) {
			await PublishFlightsToExchangeAsync(deletedFlight.IsInternational);
		}
		return deletedFlight is not null 
			? Ok($"The flight with flight number {flightNumber} was deleted successfully.") 
			: NotFound($"Flight with flight number {flightNumber} was not found in the set.");
	}
	
	// Method for publishing flights depending on topic to the exchange. It works like this:
	// 1. Get all flights depending on topic, which is a property on Flight. More specifically, if it's
		// a domestic or international flight.
	// 2. Attach routing key depending on topic
	// 3. Serialize the chosen flights to json.
	// 4. Get bytes from json that will work as body.
	// 5. Publish the body that consists of the chosen flights to the exchange,
		// so the flight information screens with the specific topic can see the new data.
	private async Task PublishFlightsToExchangeAsync(bool isInternational) {
		List<Flight> flights;
		string routingKey;
		if (isInternational) {
			flights = await _flightContext.Flights.Where(flight => flight.IsInternational).ToListAsync();
			routingKey = "flights.international";
		}
		else {
			flights = await _flightContext.Flights.Where(flight => !flight.IsInternational).ToListAsync();
			routingKey = "flights.domestic";
		}
		string json = JsonSerializer.Serialize(flights);
		byte[] body = Encoding.UTF8.GetBytes(json);
		await _channel.BasicPublishAsync("flights", routingKey, body);
	}
}