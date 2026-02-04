using Microsoft.AspNetCore.Mvc;
using GOCEBEUIWEB.Services.Tours;
using GOCEBEUIWEB.DTOs.Tours;

namespace GOCEBEUIWEB.ViewComponents; 

public class LatestFlightsViewComponent : ViewComponent
{
    private readonly ITourService _tourService;

    public LatestFlightsViewComponent(ITourService tourService)
    {
        _tourService = tourService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        // Get latest tours to display as featured deals
        var (success, message, tours) = await _tourService.GetAllAsync(HttpContext.RequestAborted);

        var model = success ? tours.Take(6).ToList() : new List<TourDto>();
        return View(model);
    }
}