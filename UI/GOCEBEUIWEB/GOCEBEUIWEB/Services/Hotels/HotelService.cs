using GOCEBEUIWEB.DTOs.Hotels;
using GOCEBEUIWEB.DTOs.Common;
using GOCEBEUIWEB.Services.GocebeApi;

namespace GOCEBEUIWEB.Services.Hotels;

public class HotelService : IHotelService
{
    private readonly IGocebeApiClient _api;

    public HotelService(IGocebeApiClient api)
    {
        _api = api;
    }

    public async Task<(bool Success, string Message, HotelDto? Hotel)> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var res = await _api.GetAsync<HotelDto>($"api/Hotels/{id}", ct);
        if (res == null)
            return (false, "Otel bulunamadi.", null);
        return (res.Success, res.Message ?? "", res.Data);
    }

    public async Task<(bool Success, string Message, List<HotelDto> Hotels)> GetAllAsync(CancellationToken ct = default)
    {
        // API PagedResult donduruyor, tum kayitlari almak icin buyuk bir PageSize kullaniyoruz
        var res = await _api.GetAsync<PagedResultDto<HotelDto>>("api/Hotels?PageNumber=1&PageSize=1000", ct);
        if (res == null || res.Data == null)
            return (false, "Oteller yuklenemedi.", new List<HotelDto>());
        var list = res.Data.Items?.ToList() ?? new List<HotelDto>();
        return (res.Success, res.Message ?? "", list);
    }

    public async Task<(bool Success, string Message, PagedResultDto<HotelDto>? Paged)> GetAllPagedAsync(int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var path = $"api/Hotels?PageNumber={pageNumber}&PageSize={pageSize}";
        var res = await _api.GetAsync<PagedResultDto<HotelDto>>(path, ct);
        if (res == null)
            return (false, "Oteller yuklenemedi.", null);
        return (res.Success, res.Message ?? "", res.Data);
    }

    public async Task<(bool Success, string Message, List<HotelDto> Hotels)> SearchAsync(string? city, int? minStarRating, decimal? maxPricePerNight, CancellationToken ct = default)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(city)) query.Add($"city={Uri.EscapeDataString(city)}");
        if (minStarRating.HasValue) query.Add($"minStarRating={minStarRating}");
        if (maxPricePerNight.HasValue) query.Add($"maxPricePerNight={maxPricePerNight}");

        var path = "api/Hotels/search?" + string.Join("&", query);
        // Search endpoint IEnumerable donduruyor, PagedResult degil
        var res = await _api.GetAsync<List<HotelDto>>(path, ct);
        if (res == null || res.Data == null)
            return (false, "Arama yapilamadi.", new List<HotelDto>());
        return (res.Success, res.Message ?? "", res.Data);
    }

    public async Task<(bool Success, string Message)> CreateAsync(CreateHotelDto dto, CancellationToken ct = default)
    {
        var res = await _api.PostAsync<object>("api/Hotels", dto, ct);
        if (res == null) return (false, "Sunucu yanit vermedi.");
        return (res.Success, res.Message ?? "");
    }

    public async Task<(bool Success, string Message)> UpdateAsync(Guid id, CreateHotelDto dto, CancellationToken ct = default)
    {
        var res = await _api.PutAsync<object>($"api/Hotels/{id}", dto, ct);
        if (res == null) return (false, "Sunucu yanit vermedi.");
        return (res.Success, res.Message ?? "");
    }

    public async Task<(bool Success, string Message)> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var res = await _api.DeleteAsync<object>($"api/Hotels/{id}", ct);
        if (res == null) return (false, "Sunucu yanit vermedi.");
        return (res.Success, res.Message ?? "");
    }
}
