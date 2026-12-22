using MVC_App.ViewModels.AnalyticalModels;

namespace MVC_App.Services.Interfaces
{
    public interface IAnalyticalService
    {
        Task<AnalyticalViewModel> GetAnalyticalDataAsync(CancellationToken ct = default);
    }
}
