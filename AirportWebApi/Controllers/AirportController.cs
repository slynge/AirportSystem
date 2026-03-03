using Microsoft.AspNetCore.Mvc;

namespace AirportWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AirportController : ControllerBase {
	
	public IActionResult Index() {
		return null;
	}
}