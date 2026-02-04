using GOCEBEUIWEB.DTOs.Passengers;
using GOCEBEUIWEB.Services.GocebeApi;

namespace GOCEBEUIWEB.Services.Passengers;

public class PassengerService : IPassengerService
{
    private readonly IGocebeApiClient _api;

    public PassengerService(IGocebeApiClient api)
    {
        _api = api;
    }

    public async Task<(bool Success, string Message, Guid? PassengerId)> CreateAsync(CreatePassengerDto dto, CancellationToken ct = default)
    {
        var res = await _api.PostAsync<string>("api/Passengers", dto, ct);
        if (res == null)
            return (false, "Yolcu olusturulamadi.", null);
        if (!res.Success)
            return (false, res.Message ?? "Yolcu olusturulamadi.", null);
        
        Guid? id = null;
        if (!string.IsNullOrEmpty(res.Data) && Guid.TryParse(res.Data, out var g))
            id = g;
        
        return (true, res.Message ?? "Yolcu olusturuldu.", id);
    }

    public async Task<(bool Success, string Message, PassengerDto? Passenger)> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var res = await _api.GetAsync<PassengerDto>($"api/Passengers/{id}", ct);
        if (res == null)
            return (false, "Yolcu bulunamadi.", null);
        if (!res.Success)
            return (false, res.Message ?? "", null);
        return (true, res.Message ?? "", res.Data);
    }
}
