using AirportWebApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace AirportWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AirportController : ControllerBase {
	
	// TIP: Brug en statisk liste til at gemme data i hukommelsen, indtil I får en database på.
	private static List<Departure> _departures = new List<Departure>();

	[HttpGet]
	public IActionResult GetAll() {
		return Ok(_departures);
	}

	[HttpPost]
	public IActionResult CreateDeparture([FromBody] Departure departure) {
		// Her kan I tilføje jeres RabbitMQ logik senere for at sende beskeden ud.
		// Pædagogisk tip: Tjek altid for null-værdier for at undgå fejl.
		if (departure == null) return BadRequest("Flyafgang må ikke være tom.");
		
		_departures.Add(departure);
		
		// Returner en status 201 (Created) sammen med den oprettede ressource.
		return CreatedAtAction(nameof(GetAll), departure);
	}
}