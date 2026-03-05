using System.Text.Json.Serialization;

namespace AirportWebApi.Models;

public enum Status {
	[JsonStringEnumMemberName("On Time")]
	ON_TIME,
	DELAYED,
	BOARDING,
	DEPARTED,
	CANCELLED
}