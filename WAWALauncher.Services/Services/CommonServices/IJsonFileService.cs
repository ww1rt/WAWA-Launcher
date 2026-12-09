namespace WAWALauncher.Services.Services.CommonServices
{
    public interface IJsonFileService
    {
        Task<T?> ReadAsync<T>(string filepath, CancellationToken ct = default);
        Task WriteAsync<T>(string filePath, T data, CancellationToken ct = default);
    }
}