using System.Text.Json.Serialization;

namespace GOCEBEUIWEB.DTOs.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum FlightRegion
{
    Domestic = 1,
    International = 2
}
