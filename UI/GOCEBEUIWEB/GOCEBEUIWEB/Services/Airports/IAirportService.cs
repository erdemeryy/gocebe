using GOCEBEUIWEB.DTOs.Airports;

namespace GOCEBEUIWEB.Services.Airports;

public interface IAirportService
{
    Task<(bool Success, string Message, List<AirportDto> Airports)> SearchAsync(string query, int limit = 20, CancellationToken ct = default);
}
