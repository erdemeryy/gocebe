using GOCEBEUIWEB.DTOs.Reservations;

namespace GOCEBEUIWEB.ViewModels.Flights;

public class ManageBookingViewModel
{
    public ReservationDto? Reservation { get; set; }
    public string PNR { get; set; } = string.Empty;
}
