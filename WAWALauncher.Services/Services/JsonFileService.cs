using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace WAWALauncher.Services.Services
{
    public class JsonFileService : IJsonFileService
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        public async Task<T?> ReadAsync<T>(string filepath, CancellationToken ct = default)
        {
            if (!File.Exists(filepath))
            {
                //file not found
                //TODO: add logging
                return default;
            }

            try
            {
                await using var stream = new FileStream(filepath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.Asynchronous);
                return await JsonSerializer.DeserializeAsync<T>(stream, _jsonOptions, ct);
            }
            catch (JsonException ex)
            {
                //JSON parsing failed.
                //TODO: add logging
                return default;
            }
            catch (IOException ex)
            {
                //I/O failed
                //TODO: add logging
                return default;
            }
        }

        public async Task WriteAsync<T>(string filePath, T data, CancellationToken ct = default)
        {

            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            await using var stream = new FileStream(
                filePath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                4096,
                FileOptions.Asynchronous);

            await JsonSerializer.SerializeAsync(stream, data, _jsonOptions, ct);
        }
    }
}
