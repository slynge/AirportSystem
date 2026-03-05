using Models;
using Microsoft.EntityFrameworkCore;

namespace AirportWebApi.Data;

public class FlightContext : DbContext {
	public FlightContext(DbContextOptions options) : base(options) {
	}
	public DbSet<Flight> Flights { get; set; }
}