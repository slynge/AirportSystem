using System.Text;
using System.Text.Json;
using Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace FlightInfoScreen;

class Program {
	public static async Task Main(string[] args) {
		// Creating rabbitMQ factory, connection and channel.
		var factory = new ConnectionFactory{HostName = "localhost"};
		await using var connection = await factory.CreateConnectionAsync();
		await using var channel = await connection.CreateChannelAsync();
		
		// Declaring queue for each flight info screen.
		// The queue will then be bound to the exchange for the flights that the API Controller
		// will publish to every time a new request is received by the API Controller.
		// The routing key is an argument that is picked through the terminal. It serves as a topic for the queue.
		var queue = await channel.QueueDeclareAsync();
		string queueName = queue.QueueName;
		await channel.QueueBindAsync(queueName, "flights", args[0]);

		// Declaring a consumer with the use of the channel.
		// This means there is now a channel between the consumer and the queue. 
		var consumer = new AsyncEventingBasicConsumer(channel);
		
		// We also specify an event handler, which will activate every time
		// a publishing is received by the queue and subsequently pulled by the consumer.
		// The event handler consists of:
		//	1. Get data from body.
		//  2. Get routing key which is the topic
		//  3. Convert data to json.
		//  4. Deserialize json to flights of the specific topic.
		//  5. Print flight board for the flights of the specific topic.
		consumer.ReceivedAsync += (model, ea) => {
			byte[] body = ea.Body.ToArray();
			string topic = ea.RoutingKey.Split(".")[1];
			string json = Encoding.UTF8.GetString(body);
			var flights = JsonSerializer.Deserialize<List<Flight>>(json);
			PrintFlightBoard(flights, topic);
			return Task.CompletedTask;
		};
		
		// Establishing bond between consumer and queue.
		// This way each time a publishing is received by the queue,
		// the consumer will automatically pull it from the queue
		// and send an acknowledgement if successful
		await channel.BasicConsumeAsync(queueName, true, consumer);
		Console.ReadLine();
	}

	// Tak til claude code for at lave denne print funktion.
	private static void PrintFlightBoard(List<Flight>? flights, string topic) {
		if (flights is null) {
			Console.WriteLine("Fejl i data.");
			return;
		}
		string border = "╔══════════╦════════════════════╦══════════════════════╦════════╦══════════════╗";
		string header = "║ FLIGHT   ║ DESTINATION        ║ DEPARTURE            ║ GATE   ║ STATUS       ║";
		string sep    = "╠══════════╬════════════════════╬══════════════════════╬════════╬══════════════╣";
		string bottom = "╚══════════╩════════════════════╩══════════════════════╩════════╩══════════════╝";

		Console.ForegroundColor = ConsoleColor.Yellow;
		Console.WriteLine($"\n {topic.ToUpper()} FLIGHTS");
		Console.ResetColor();

		Console.WriteLine(border);
		Console.ForegroundColor = ConsoleColor.Cyan;
		Console.WriteLine(header);
		Console.ResetColor();
		Console.WriteLine(sep);

		foreach (var f in flights) {
			string flight      = f.FlightNumber.PadRight(8);
			string? destination  = f.Destination?.PadRight(18);
			string? departure    = f.DepartureTime?.ToString("dd MMM yyyy  HH:mm").PadRight(20);
			string? gate         = f.Gate?.PadRight(6);
			string? status       = f.Status?.ToString().PadRight(12);

			ConsoleColor statusColor = f.Status switch {
				Status.ON_TIME   => ConsoleColor.Green,
				Status.BOARDING  => ConsoleColor.Yellow,
				Status.DELAYED   => ConsoleColor.Red,
				Status.CANCELLED => ConsoleColor.DarkRed,
				Status.DEPARTED  => ConsoleColor.DarkGray,
				_                => ConsoleColor.White
			};

			Console.Write($"║ {flight} ║ {destination} ║ {departure} ║ {gate} ║ ");
			Console.ForegroundColor = statusColor;
			Console.Write(status);
			Console.ResetColor();
			Console.WriteLine(" ║");
		}

		Console.WriteLine(bottom);
	}
}