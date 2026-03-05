using System.Text.Json.Serialization;
using AirportWebApi.Data;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;

namespace AirportWebApi;

public class Program {
	public static async Task Main(string[] args) {
		var builder = WebApplication.CreateBuilder(args);

		// Adding services to the container.
		builder.Services.AddAuthorization();
		
		// Adding API Controller.
		builder.Services.AddControllers()
			.AddJsonOptions(options =>
				options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

		// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
		builder.Services.AddOpenApi();
		
		// Adding database context.
		builder.Services.AddDbContext<FlightContext>(options => 
			options.UseInMemoryDatabase("FlightsDb"));
		
		// Creating rabbitMQ factory, connection and channel.
		var factory = new ConnectionFactory{HostName = "localhost"};
		await using var connection = await factory.CreateConnectionAsync();
		await using var channel = await connection.CreateChannelAsync();
		
		// Declaring exchange for the incoming requests to the api.
		// A request will be handled in the API Controller, which will publish an update
		// to the flight info screens in a fanout - so a publisher/subscriber pattern. 
		await channel.ExchangeDeclareAsync("flights", ExchangeType.Fanout);
		
		// Dependency injecting the channel, so the API Controller can access the channel and
		// therefore publish updates to the exchange.
		builder.Services.AddSingleton(channel);
			
		// Build the app.
		var app = builder.Build();

		// Configure the HTTP request pipeline.
		if (app.Environment.IsDevelopment()) {
			app.MapOpenApi();
		}
		
		// Mapping API Controller.
		app.MapControllers();

		app.UseHttpsRedirection();

		app.UseAuthorization();
		
		await app.RunAsync();
	}
}