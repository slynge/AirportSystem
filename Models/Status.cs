using System.Text.Json.Serialization;

namespace Models;

public enum Status {
	[JsonStringEnumMemberName("On Time")]
	ON_TIME,
	DELAYED,
	BOARDING,
	DEPARTED,
	CANCELLED
}