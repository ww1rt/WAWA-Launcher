using WAWALauncher.Services.Models;

namespace WAWALauncher.Services.Services.ExtractorService
{
    public interface IExtractorService
    {
        Task Extract(UpdatePlan updatePlan);
    }
}