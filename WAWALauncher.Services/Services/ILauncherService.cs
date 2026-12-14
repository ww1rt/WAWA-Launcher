namespace WAWALauncher.Services.Services
{
    public interface ILauncherService
    {
        Task LaunchGame();
        Task Initialize();
    }
}
