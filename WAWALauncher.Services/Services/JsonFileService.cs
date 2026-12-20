using Serilog;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace WAWALauncher.Services.Services
{
    /// <summary>
    /// Represents the service which works with the JSON files.
    /// </summary>
    public class JsonFileService : IJsonFileService
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        /// <summary>
        /// Reads the JSON file into the model by given file path.
        /// </summary>
        /// <typeparam name="T">Type of the model.</typeparam>
        /// <param name="filepath">File path.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Object of type <typeparamref name="T"/> created from given JSON file.</returns>
        public async Task<T?> ReadAsync<T>(string filepath, CancellationToken ct = default)
        {
            if (!File.Exists(filepath))
            {
                //file not found
                //TODO: add logging

                Log.Warning($"JSON file not found: {filepath}");
                return default;
            }

            try
            {
                await using var stream = new FileStream(filepath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.Asynchronous);
                return await JsonSerializer.DeserializeAsync<T>(stream, _jsonOptions, ct);
            }
            catch (JsonException ex)
            {
                Log.Error($"Failed to parse JSON: {ex.StackTrace}");
                //JSON parsing failed.
                //TODO: add logging
                return default;
            }
            catch (IOException ex)
            {
                Log.Error($"I/O error while reading JSON:{ex.StackTrace}");
                //I/O failed
                //TODO: add logging
                return default;
            }
        }

        /// <summary>
        /// Writes the given model to the JSON file at given file path.
        /// </summary>
        /// <typeparam name="T">Type of model.</typeparam>
        /// <param name="filePath">File path.</param>
        /// <param name="data">Data which should be written in to the file.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <remarks>It automatically creates the destination directory.</remarks>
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
            Log.Debug("JSON file written");
        }
    }
}
