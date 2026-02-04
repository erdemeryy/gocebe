using GOCEBEUIWEB.DTOs.Common;
using GOCEBEUIWEB.DTOs.Reservations;
using GOCEBEUIWEB.Services.GocebeApi;

namespace GOCEBEUIWEB.Services.Reservations;

public class ReservationService : IReservationService
{
    private readonly IGocebeApiClient _api;

    public ReservationService(IGocebeApiClient api)
    {
        _api = api;
    }

    public async Task<(bool Success, string Message, Guid? ReservationId)> CreateAsync(CreateReservationDto dto, CancellationToken ct = default)
    {
        var res = await _api.PostAsync<string>("api/Reservations", dto, ct);
        if (res == null)
            return (false, "Rezervasyon olusturulamadi.", null);
        if (!res.Success)
            return (false, res.Message ?? "Rezervasyon olusturulamadi.", null);
        Guid? id = null;
        if (!string.IsNullOrEmpty(res.Data) && Guid.TryParse(res.Data, out var g))
            id = g;
        return (true, res.Message ?? "Rezervasyon olusturuldu.", id);
    }

    public async Task<(bool Success, string Message, ReservationDto? Reservation)> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var res = await _api.GetAsync<ReservationDto>($"api/Reservations/{id}", ct);
        if (res == null)
            return (false, "Rezervasyon bulunamadi.", null);
        if (!res.Success)
            return (false, res.Message ?? "", null);
        return (true, res.Message ?? "", res.Data);
    }

    public async Task<(bool Success, string Message, ReservationDto? Reservation)> GetByPNRAsync(string pnr, CancellationToken ct = default)
    {
        var res = await _api.GetAsync<ReservationDto>($"api/Reservations/pnr/{pnr}", ct);
        if (res == null)
            return (false, "Rezervasyon bulunamadi.", null);
        if (!res.Success)
            return (false, res.Message ?? "Rezervasyon bulunamadi.", null);
        return (true, res.Message ?? "", res.Data);
    }

    public async Task<(bool Success, string Message, List<ReservationDto> Reservations)> GetMyReservationsAsync(CancellationToken ct = default)
    {
        var res = await _api.GetAsync<List<ReservationDto>>("api/Reservations", ct);
        if (res == null)
            return (false, "Rezervasyonlar alinamadi.", new List<ReservationDto>());
        if (!res.Success)
            return (false, res.Message ?? "", new List<ReservationDto>());
        var list = res.Data?.ToList() ?? new List<ReservationDto>();
        return (true, res.Message ?? "", list);
    }

    public async Task<(bool Success, string Message, PagedResultDto<ReservationDto>? Paged)> GetMyReservationsPagedAsync(int pageNumber = 1, int pageSize = 10, CancellationToken ct = default)
    {
        var path = $"api/account/reservations?PageNumber={pageNumber}&PageSize={pageSize}";
        var res = await _api.GetAsync<PagedResultDto<ReservationDto>>(path, ct);
        if (res == null)
            return (false, "Rezervasyonlar alinamadi.", null);
        if (!res.Success)
            return (false, res.Message ?? "", null);
        return (true, res.Message ?? "", res.Data);
    }

    public async Task<(bool Success, string Message)> CancelAsync(Guid id, CancellationToken ct = default)
    {
        var res = await _api.PostNoBodyAsync<object>($"api/Reservations/{id}/cancel", ct);
        if (res == null)
            return (false, "Iptal islemi yapilamadi.");
        return res.Success ? (true, res.Message ?? "Rezervasyon iptal edildi.") : (false, res.Message ?? "Iptal basarisiz.");
    }
}
