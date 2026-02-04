using GOCEBEUIWEB.DTOs.Admin;
using GOCEBEUIWEB.DTOs.Common;
using GOCEBEUIWEB.DTOs.Flights;
using GOCEBEUIWEB.DTOs.Reservations;
using GOCEBEUIWEB.DTOs.Airports;
using GOCEBEUIWEB.Services.GocebeApi;

namespace GOCEBEUIWEB.Services.Admin;

public class AdminService : IAdminService
{
    private readonly IGocebeApiClient _api;

    public AdminService(IGocebeApiClient api)
    {
        _api = api;
    }

    // Statistics
    public async Task<(bool Success, string Message, DashboardStatisticsDto? Data)> GetDashboardStatisticsAsync(CancellationToken ct = default)
    {
        var res = await _api.GetAsync<DashboardStatisticsDto>("api/admin/statistics/dashboard", ct);
        if (res == null)
            return (false, "İstatistikler alınamadı.", null);
        if (!res.Success)
            return (false, res.Message ?? "", null);
        return (true, res.Message ?? "", res.Data);
    }

    public async Task<(bool Success, string Message, RevenueStatisticsDto? Data)> GetRevenueStatisticsAsync(DateTime? startDate, DateTime? endDate, CancellationToken ct = default)
    {
        var qs = "";
        if (startDate.HasValue) qs += "&startDate=" + startDate.Value.ToString("O");
        if (endDate.HasValue) qs += "&endDate=" + endDate.Value.ToString("O");
        var res = await _api.GetAsync<RevenueStatisticsDto>("api/admin/statistics/revenue" + (string.IsNullOrEmpty(qs) ? "" : "?" + qs.TrimStart('&')), ct);
        if (res == null)
            return (false, "Gelir istatistikleri alınamadı.", null);
        if (!res.Success)
            return (false, res.Message ?? "", null);
        return (true, res.Message ?? "", res.Data);
    }

    public async Task<(bool Success, string Message, ReservationStatisticsDto? Data)> GetReservationStatisticsAsync(CancellationToken ct = default)
    {
        var res = await _api.GetAsync<ReservationStatisticsDto>("api/admin/statistics/reservations", ct);
        if (res == null)
            return (false, "Rezervasyon istatistikleri alınamadı.", null);
        if (!res.Success)
            return (false, res.Message ?? "", null);
        return (true, res.Message ?? "", res.Data);
    }

    // Users
    public async Task<(bool Success, string Message, PagedResultDto<UserDto>? Data)> GetUsersPagedAsync(int pageNumber = 1, int pageSize = 10, CancellationToken ct = default)
    {
        var path = $"api/admin/users?PageNumber={pageNumber}&PageSize={pageSize}";
        var res = await _api.GetAsync<PagedResultDto<UserDto>>(path, ct);
        if (res == null)
            return (false, "Kullanıcılar alınamadı.", null);
        if (!res.Success)
            return (false, res.Message ?? "", null);
        return (true, res.Message ?? "", res.Data);
    }

    public async Task<(bool Success, string Message, UserDto? Data)> GetUserByIdAsync(string id, CancellationToken ct = default)
    {
        var res = await _api.GetAsync<UserDto>($"api/admin/users/{id}", ct);
        if (res == null)
            return (false, "Kullanıcı bulunamadı.", null);
        if (!res.Success)
            return (false, res.Message ?? "", null);
        return (true, res.Message ?? "", res.Data);
    }

    public async Task<(bool Success, string Message)> UpdateUserAsync(string id, UpdateUserDto dto, CancellationToken ct = default)
    {
        var res = await _api.PutAsync<UserDto>($"api/admin/users/{id}", dto, ct);
        if (res == null)
            return (false, "Kullanıcı güncellenemedi.");
        return res.Success ? (true, res.Message ?? "Kullanıcı güncellendi.") : (false, res.Message ?? "Güncelleme başarısız.");
    }

    public async Task<(bool Success, string Message)> DeleteUserAsync(string id, CancellationToken ct = default)
    {
        var res = await _api.DeleteAsync<UserDto>($"api/admin/users/{id}", ct);
        if (res == null)
            return (false, "Kullanıcı silinemedi.");
        return res.Success ? (true, res.Message ?? "Kullanıcı silindi.") : (false, res.Message ?? "Silme başarısız.");
    }

    public async Task<(bool Success, string Message)> LockUserAsync(string id, DateTime? lockoutEnd, CancellationToken ct = default)
    {
        var body = new { LockoutEnd = lockoutEnd };
        var res = await _api.PostAsync<UserDto>($"api/admin/users/{id}/lock", body, ct);
        if (res == null)
            return (false, "Kullanıcı kilitlenemedi.");
        return res.Success ? (true, res.Message ?? "Kullanıcı kilitlendi.") : (false, res.Message ?? "Kilitleme başarısız.");
    }

    public async Task<(bool Success, string Message)> UnlockUserAsync(string id, CancellationToken ct = default)
    {
        var res = await _api.PostAsync<UserDto>($"api/admin/users/{id}/unlock", null, ct);
        if (res == null)
            return (false, "Kullanıcı kilidi açılamadı.");
        return res.Success ? (true, res.Message ?? "Kullanıcı kilidi açıldı.") : (false, res.Message ?? "Kilit açma başarısız.");
    }

    // Flights
    public async Task<(bool Success, string Message, List<FlightDto> Data)> GetAllFlightsAsync(CancellationToken ct = default)
    {
        var res = await _api.GetAsync<List<FlightDto>>("api/admin/flights", ct);
        if (res == null)
            return (false, "Uçuşlar alınamadı.", new List<FlightDto>());
        if (!res.Success)
            return (false, res.Message ?? "", new List<FlightDto>());
        return (true, res.Message ?? "", res.Data ?? new List<FlightDto>());
    }

    public async Task<(bool Success, string Message, FlightDto? Data)> GetFlightByIdAsync(Guid id, CancellationToken ct = default)
    {
        var res = await _api.GetAsync<FlightDto>($"api/admin/flights/{id}", ct);
        if (res == null)
            return (false, "Uçuş bulunamadı.", null);
        if (!res.Success)
            return (false, res.Message ?? "", null);
        return (true, res.Message ?? "", res.Data);
    }

    public async Task<(bool Success, string Message)> CreateFlightAsync(CreateFlightDto dto, CancellationToken ct = default)
    {
        var res = await _api.PostAsync<FlightDto>("api/flights", dto, ct);
        if (res == null)
            return (false, "Uçuş oluşturulamadı.");
        return res.Success ? (true, res.Message ?? "Uçuş oluşturuldu.") : (false, res.Message ?? "Oluşturma başarısız.");
    }

    public async Task<(bool Success, string Message)> UpdateFlightAsync(Guid id, UpdateFlightDto dto, CancellationToken ct = default)
    {
        var res = await _api.PutAsync<FlightDto>($"api/admin/flights/{id}", dto, ct);
        if (res == null)
            return (false, "Uçuş güncellenemedi.");
        return res.Success ? (true, res.Message ?? "Uçuş güncellendi.") : (false, res.Message ?? "Güncelleme başarısız.");
    }

    public async Task<(bool Success, string Message)> DeleteFlightAsync(Guid id, CancellationToken ct = default)
    {
        var res = await _api.DeleteAsync<FlightDto>($"api/admin/flights/{id}", ct);
        if (res == null)
            return (false, "Uçuş silinemedi.");
        return res.Success ? (true, res.Message ?? "Uçuş silindi.") : (false, res.Message ?? "Silme başarısız.");
    }

    public async Task<(bool Success, string Message, List<AirportDto> Data)> GetAllAirportsAsync(CancellationToken ct = default)
    {
        var res = await _api.GetAsync<IEnumerable<AirportDto>>("api/airports", ct);
        if (res == null)
            return (false, "Havalimanları alınamadı.", new List<AirportDto>());
        if (!res.Success)
            return (false, res.Message ?? "", new List<AirportDto>());
        return (true, res.Message ?? "", res.Data?.ToList() ?? new List<AirportDto>());
    }

    public async Task<(bool Success, string Message, AirportDto? Data)> GetAirportByIdAsync(Guid id, CancellationToken ct = default)
    {
        var res = await _api.GetAsync<AirportDto>($"api/airports/{id}", ct);
        if (res == null)
            return (false, "Havalimanı bulunamadı.", null);
        if (!res.Success)
            return (false, res.Message ?? "", null);
        return (true, res.Message ?? "", res.Data);
    }

    public async Task<(bool Success, string Message)> CreateAirportAsync(CreateAirportDto dto, CancellationToken ct = default)
    {
        var res = await _api.PostAsync<AirportDto>("api/airports", dto, ct);
        if (res == null)
            return (false, "Havalimanı eklenemedi.");
        return res.Success ? (true, res.Message ?? "Havalimanı eklendi.") : (false, res.Message ?? "Ekleme başarısız.");
    }

    public async Task<(bool Success, string Message)> UpdateAirportAsync(Guid id, UpdateAirportDto dto, CancellationToken ct = default)
    {
        var res = await _api.PutAsync<AirportDto>($"api/airports/{id}", dto, ct);
        if (res == null)
            return (false, "Havalimanı güncellenemedi.");
        return res.Success ? (true, res.Message ?? "Havalimanı güncellendi.") : (false, res.Message ?? "Güncelleme başarısız.");
    }

    public async Task<(bool Success, string Message)> DeleteAirportAsync(Guid id, CancellationToken ct = default)
    {
        var res = await _api.DeleteAsync<AirportDto>($"api/airports/{id}", ct);
        if (res == null)
            return (false, "Havalimanı silinemedi.");
        return res.Success ? (true, res.Message ?? "Havalimanı silindi.") : (false, res.Message ?? "Silme başarısız.");
    }

    // Reservations
    public async Task<(bool Success, string Message, List<ReservationDto> Data)> GetAllReservationsAsync(string? status, CancellationToken ct = default)
    {
        var path = string.IsNullOrEmpty(status) ? "api/admin/reservations" : $"api/admin/reservations?status={status}";
        var res = await _api.GetAsync<List<ReservationDto>>(path, ct);
        if (res == null)
            return (false, "Rezervasyonlar alınamadı.", new List<ReservationDto>());
        if (!res.Success)
            return (false, res.Message ?? "", new List<ReservationDto>());
        return (true, res.Message ?? "", res.Data ?? new List<ReservationDto>());
    }

    public async Task<(bool Success, string Message, ReservationDto? Data)> GetReservationByIdAsync(Guid id, CancellationToken ct = default)
    {
        var res = await _api.GetAsync<ReservationDto>($"api/admin/reservations/{id}", ct);
        if (res == null)
            return (false, "Rezervasyon bulunamadı.", null);
        if (!res.Success)
            return (false, res.Message ?? "", null);
        return (true, res.Message ?? "", res.Data);
    }

    public async Task<(bool Success, string Message)> CancelReservationAsync(Guid id, CancellationToken ct = default)
    {
        var res = await _api.PostAsync<ReservationDto>($"api/admin/reservations/{id}/cancel", null, ct);
        if (res == null)
            return (false, "Rezervasyon iptal edilemedi.");
        return res.Success ? (true, res.Message ?? "Rezervasyon iptal edildi.") : (false, res.Message ?? "İptal başarısız.");
    }

    public async Task<(bool Success, string Message)> RefundReservationAsync(Guid id, CancellationToken ct = default)
    {
        // Cancel reservation first (which may trigger refund logic in the backend)
        var cancelRes = await CancelReservationAsync(id, ct);
        if (!cancelRes.Success)
            return cancelRes;
        
        // In a real implementation, this would call a payment gateway refund API
        // For now, we just mark it as refunded via cancellation
        return (true, "İade işlemi başlatıldı. Ödeme sağlayıcı ile entegrasyon sonrası otomatik işlenecek.");
    }
}
