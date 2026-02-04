using GOCEBEUIWEB.DTOs.Airports;
using GOCEBEUIWEB.Services.GocebeApi;

namespace GOCEBEUIWEB.Services.Airports;

public class AirportService : IAirportService
{
    private readonly IGocebeApiClient _api;

    public AirportService(IGocebeApiClient api)
    {
        _api = api;
    }

    public async Task<(bool Success, string Message, List<AirportDto> Airports)> SearchAsync(string query, int limit = 20, CancellationToken ct = default)
    {
        var path = $"api/Airports/search?query={Uri.EscapeDataString(query)}&limit={limit}";
        // Search endpoint IEnumerable donduruyor
        var res = await _api.GetAsync<List<AirportDto>>(path, ct);
        if (res == null || res.Data == null)
            return (false, "Havalimani bulunamadi.", new List<AirportDto>());
        return (res.Success, res.Message ?? "", res.Data);
    }
}
