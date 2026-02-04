using GOCEBEUIWEB.ViewModels.Admin;

namespace GOCEBEUIWEB.Services.Settings;

public interface ISiteSettingsService
{
    Task<SettingsViewModel> GetAsync(CancellationToken ct = default);
    Task SaveAsync(SettingsViewModel model, CancellationToken ct = default);
}
