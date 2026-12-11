using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using WAWALauncher.Infrastructure;
using WAWALauncher.Services.Models;

namespace WAWALauncher.Services.Services
{
    /// <summary>
    /// Собирает параметры запуска по JSON установленного профиля и запускает Java.
    /// </summary>
    public sealed class LauncherService : ILauncherService
    {
        private static readonly SemaphoreSlim LaunchLock = new(1, 1);
        private static Process? _game;
        private static Task? _logTask;
        private readonly IJsonFileService _jsonFileService;

        public LauncherService(IJsonFileService jsonFileService)
        {
            _jsonFileService = jsonFileService;
        }

        /// <summary>Подготавливает сборку, запускает Java и проверяет раннее завершение процесса.</summary>
        /// <param name="options">Типизированные настройки запуска.</param>
        /// <remarks>Завершение метода не подтверждает загрузку главного меню игры.</remarks>
        public async Task LaunchGame(LaunchOptions options)
        {
            await LaunchLock.WaitAsync();
            try
            {
                await ResetPreviousLaunchAsync();
                ValidatePlatform();

                LaunchParameters parameters = ParseParameters(options);
                parameters = await ResolveInstallationParametersAsync(parameters);
                ValidateParameters(parameters);
                InstallationPaths paths = CreateInstallationPaths(parameters);
                JsonElement profile = await LoadProfileAsync(paths.ProfileJson);
                string mainClass = ValidateProfile(profile);
                int requiredJavaVersion = GetRequiredJavaVersion(profile);
                string java = await FindJavaAsync(parameters.InstancePath, requiredJavaVersion);
                string assetIndex = ValidateInstallation(profile, paths);

                string classpath = BuildClasspath(profile, paths.Libraries);
                Dictionary<string, string> variables = CreateVariables(parameters, paths, assetIndex, classpath);
                List<string> arguments = BuildArguments(profile, mainClass, parameters.MemoryGb, variables);
                var (logPath, argsPath) = await WriteLaunchFilesAsync(java, parameters, arguments);

                _game = StartGame(java, parameters.InstancePath, argsPath);
                _logTask = CaptureOutput(_game, logPath, argsPath);
                await CheckEarlyExitAsync(_game, _logTask, logPath);
            }
            finally
            {
                LaunchLock.Release();
            }
        }

        /// <summary>Разобранные параметры запуска; проверяются перед обращением к файлам сборки.</summary>
        private sealed record LaunchParameters(
            string InstancePath, string ProfileId, int MemoryGb, string Nickname);

        /// <summary>Пути к файлам и каталогам одной выбранной установки.</summary>
        private sealed record InstallationPaths(string ProfileJson, string Libraries, string Natives, string Assets);

        private static async Task ResetPreviousLaunchAsync()
        {
            if (_game is { HasExited: false })
                throw new InvalidOperationException("Minecraft уже запущен этим лаунчером.");
            if (_logTask != null) await _logTask;
            _game?.Dispose();
            _game = null;
            _logTask = null;
        }

        private static void ValidatePlatform()
        {
            if (!OperatingSystem.IsWindows())
                throw new PlatformNotSupportedException("Эта сборка настроена для Windows x64.");
        }

        /// <summary>Нормализует типизированные настройки и подставляет значения по умолчанию.</summary>
        private static LaunchParameters ParseParameters(LaunchOptions? options)
        {
            options ??= new LaunchOptions();
            return new LaunchParameters(
                Path.GetFullPath(string.IsNullOrWhiteSpace(options.InstancePath)
                    ? CommonConstants.GetDefaultMinecraftInstallationPath : options.InstancePath),
                options.ProfileId?.Trim() ?? string.Empty,
                options.MaximumMemoryGb,
                string.IsNullOrWhiteSpace(options.PlayerName) ? LaunchDefaults.PlayerName : options.PlayerName.Trim());
        }

        /// <summary>
        /// Берёт профиль из метаданных установленной сборки, если вызывающая сторона его не указала.
        /// Эти метаданные записываются менеджером ресурсов после успешной установки.
        /// </summary>
        private async Task<LaunchParameters> ResolveInstallationParametersAsync(LaunchParameters parameters)
        {
            if (!string.IsNullOrEmpty(parameters.ProfileId))
                return parameters;

            AssemblyModel? installedAssembly = await _jsonFileService.ReadAsync<AssemblyModel>(
                CommonConstants.DownloadedAssemblyVersionsFilePath);
            if (string.IsNullOrWhiteSpace(installedAssembly?.ProfileId))
            {
                throw new InvalidOperationException(
                    "Не удалось определить профиль установленной сборки. Сначала проверьте/установите игру через обновление.");
            }

            return parameters with { ProfileId = installedAssembly.ProfileId.Trim() };
        }

        private static void ValidateParameters(LaunchParameters parameters)
        {
            if (!Regex.IsMatch(parameters.ProfileId, LaunchValidation.ProfileIdPattern) || parameters.ProfileId is "." or "..")
                throw new ArgumentException("Некорректный ProfileId.");
            if (!Regex.IsMatch(parameters.Nickname, LaunchValidation.PlayerNamePattern))
                throw new ArgumentException("Ник: от 1 до 16 латинских букв, цифр или знаков _.");
            if (parameters.MemoryGb < LaunchDefaults.MinimumMemoryGb || parameters.MemoryGb > LaunchDefaults.MaximumAllowedMemoryGb)
                throw new ArgumentException($"Объём памяти должен быть от {LaunchDefaults.MinimumMemoryGb} до {LaunchDefaults.MaximumAllowedMemoryGb} ГБ.");
        }

        private static InstallationPaths CreateInstallationPaths(LaunchParameters parameters)
        {
            string versionFolder = Path.Combine(parameters.InstancePath, MinecraftLayout.VersionsDirectory, parameters.ProfileId);
            return new InstallationPaths(
                Path.Combine(versionFolder, parameters.ProfileId + MinecraftLayout.JsonExtension),
                Path.Combine(parameters.InstancePath, MinecraftLayout.LibrariesDirectory),
                Path.Combine(versionFolder, MinecraftLayout.NativesDirectory),
                Path.Combine(parameters.InstancePath, MinecraftLayout.AssetsDirectory));
        }

        private static async Task<JsonElement> LoadProfileAsync(string jsonPath)
        {
            RequireFile(jsonPath);
            using var json = JsonDocument.Parse(await File.ReadAllTextAsync(jsonPath));
            // Копия остаётся доступной после освобождения JsonDocument.
            return json.RootElement.Clone();
        }

        private static string ValidateProfile(JsonElement profile)
        {
            if (profile.TryGetProperty("inheritsFrom", out _))
                throw new InvalidDataException("Профиль содержит inheritsFrom. Сначала объедините его с родительским профилем при установке.");
            if (!profile.TryGetProperty("arguments", out _) && !profile.TryGetProperty("minecraftArguments", out _))
                throw new InvalidDataException("В профиле нет JVM/game arguments или minecraftArguments.");
            string mainClass = profile.GetProperty("mainClass").GetString()
                ?? throw new InvalidDataException("В профиле отсутствует mainClass.");
            return mainClass;
        }

        private static string ValidateInstallation(JsonElement profile, InstallationPaths paths)
        {
            if (!Directory.Exists(paths.Natives))
                throw new DirectoryNotFoundException("Не найдены распакованные natives: " + paths.Natives);
            string assetIndex = profile.GetProperty("assetIndex").GetProperty("id").GetString()
                ?? throw new InvalidDataException("Отсутствует assetIndex.id.");
            RequireFile(Path.Combine(paths.Assets, MinecraftLayout.AssetIndexesDirectory, assetIndex + MinecraftLayout.JsonExtension));
            return assetIndex;
        }

        private static string BuildClasspath(JsonElement profile, string librariesDirectory)
        {
            var classpath = new List<string>();
            foreach (JsonElement library in profile.GetProperty("libraries").EnumerateArray())
            {
                if (!Allowed(library)) continue;
                // NeoForge сам загружает игровые client/universal/extra JAR.
                // Их нельзя добавлять в bootstrap classpath вместе с ванильным JAR.
                if (library.TryGetProperty("downloadOnly", out var downloadOnly) && downloadOnly.GetBoolean())
                    continue;
                string path = LibraryPath(librariesDirectory, library);
                RequireFile(path);
                classpath.Add(path);
            }
            if (profile.TryGetProperty("downloads", out JsonElement downloads) &&
                downloads.TryGetProperty("client", out JsonElement client))
            {
                string profileId = profile.GetProperty("id").GetString()
                    ?? throw new InvalidDataException("В профиле отсутствует id.");
                string clientJar = Path.Combine(Path.GetDirectoryName(librariesDirectory)!,
                    MinecraftLayout.VersionsDirectory, profileId, profileId + MinecraftLayout.JarExtension);
                RequireFile(clientJar);
                classpath.Add(clientJar);
            }
            return string.Join(Path.PathSeparator, classpath.Distinct());
        }

        private static Dictionary<string, string> CreateVariables(
            LaunchParameters parameters, InstallationPaths paths, string assetIndex, string classpath) => new()
        {
            ["classpath"] = classpath,
            ["classpath_separator"] = Path.PathSeparator.ToString(),
            ["library_directory"] = paths.Libraries,
            ["natives_directory"] = paths.Natives,
            ["launcher_name"] = MinecraftLaunchVariables.LauncherName,
            ["launcher_version"] = MinecraftLaunchVariables.LauncherVersion,
            ["version_name"] = parameters.ProfileId,
            ["game_directory"] = parameters.InstancePath,
            ["assets_root"] = paths.Assets,
            ["assets_index_name"] = assetIndex,
            ["auth_player_name"] = parameters.Nickname,
            ["auth_uuid"] = OfflineUuid(parameters.Nickname),
            ["auth_access_token"] = MinecraftLaunchVariables.OfflineAccessToken,
            ["clientid"] = MinecraftLaunchVariables.ClientId,
            ["auth_xuid"] = MinecraftLaunchVariables.OfflineXuid,
            ["user_type"] = MinecraftLaunchVariables.OfflineUserType,
            ["user_properties"] = MinecraftLaunchVariables.OfflineUserProperties,
            ["version_type"] = MinecraftLaunchVariables.VersionType
        };

        /// <summary>Читает JVM- и игровые аргументы из JSON и подставляет параметры выбранной сборки.</summary>
        private static List<string> BuildArguments(
            JsonElement profile, string mainClass, int memoryGb, Dictionary<string, string> variables)
        {
            var arguments = new List<string>();
            JsonElement launchArguments = default;
            if (profile.TryGetProperty("arguments", out launchArguments) &&
                launchArguments.TryGetProperty("jvm", out JsonElement jvmArguments))
                AppendArguments(jvmArguments, arguments, variables);
            if (!arguments.Any(argument => argument.StartsWith("-Xms", StringComparison.OrdinalIgnoreCase)))
                arguments.Add($"-Xms{LaunchDefaults.InitialMemoryGb}G");
            if (!arguments.Any(argument => argument.StartsWith("-Xmx", StringComparison.OrdinalIgnoreCase)))
                arguments.Add($"-Xmx{memoryGb}G");
            if (!arguments.Contains("-cp") && !arguments.Contains("-classpath"))
            {
                arguments.Add("-cp");
                arguments.Add(variables["classpath"]);
            }
            arguments.Add(mainClass);
            if (launchArguments.ValueKind == JsonValueKind.Object && launchArguments.TryGetProperty("game", out JsonElement gameArguments))
                AppendArguments(gameArguments, arguments, variables);
            else if (profile.TryGetProperty("minecraftArguments", out JsonElement legacyArguments))
                AppendLegacyArguments(legacyArguments.GetString() ?? string.Empty, arguments, variables);
            else
                throw new InvalidDataException("В профиле отсутствуют arguments.game и minecraftArguments.");
            return arguments;
        }

        private static void AppendLegacyArguments(string template, List<string> target, Dictionary<string, string> variables)
        {
            foreach (Match match in Regex.Matches(template, "\\\"(?<quoted>[^\\\"]*)\\\"|(?<plain>[^\\s]+)"))
            {
                string argument = match.Groups["quoted"].Success
                    ? match.Groups["quoted"].Value : match.Groups["plain"].Value;
                target.Add(ExpandArgument(argument, variables));
            }
        }

        private static int GetRequiredJavaVersion(JsonElement profile)
        {
            if (profile.TryGetProperty("javaVersion", out JsonElement javaVersion) &&
                javaVersion.TryGetProperty("majorVersion", out JsonElement majorVersion) &&
                majorVersion.TryGetInt32(out int parsedVersion) && parsedVersion > 0)
                return parsedVersion;
            return JavaRuntimeDefaults.DefaultMajorVersion;
        }

        private static string? FindOnPath(string executableName)
        {
            string? path = Environment.GetEnvironmentVariable("PATH");
            if (string.IsNullOrWhiteSpace(path)) return null;
            foreach (string directory in path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
            {
                string candidate = Path.Combine(directory.Trim('"'), executableName);
                if (File.Exists(candidate)) return candidate;
            }
            return null;
        }

        /// <summary>Создаёт лог запуска и временный @argfile для обхода ограничения длины командной строки.</summary>
        private static async Task<(string LogPath, string ArgumentsPath)> WriteLaunchFilesAsync(
            string java, LaunchParameters parameters, IEnumerable<string> arguments)
        {
            string logDirectory = Path.Combine(AppContext.BaseDirectory, LaunchDiagnostics.DirectoryName);
            Directory.CreateDirectory(logDirectory);
            string fileName = LaunchDiagnostics.FilePrefix + DateTime.Now.ToString(LaunchDiagnostics.TimestampFormat);
            string logPath = Path.Combine(logDirectory, fileName + LaunchDiagnostics.LogExtension);
            string argsPath = Path.Combine(logDirectory, fileName + LaunchDiagnostics.ArgumentsExtension);
            await File.WriteAllLinesAsync(argsPath, arguments.Select(QuoteJavaArgument), new UTF8Encoding(false));
            await File.WriteAllTextAsync(logPath,
                $"Java: {java}{Environment.NewLine}Game directory: {parameters.InstancePath}{Environment.NewLine}" +
                $"Profile: {parameters.ProfileId}; RAM: {parameters.MemoryGb} GB; nickname: {parameters.Nickname}{Environment.NewLine}");
            return (logPath, argsPath);
        }

        private static ProcessStartInfo CreateJavaStartInfo(string java) => new(java)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        private static Process StartGame(string java, string folder, string argsPath)
        {
            ProcessStartInfo startInfo = CreateJavaStartInfo(java);
            startInfo.WorkingDirectory = folder;
            startInfo.ArgumentList.Add("@" + argsPath);
            try
            {
                return Process.Start(startInfo) ?? throw new InvalidOperationException("Java не запущена.");
            }
            catch
            {
                File.Delete(argsPath);
                throw;
            }
        }

        private static async Task CheckEarlyExitAsync(Process game, Task logTask, string logPath)
        {
            Task exit = game.WaitForExitAsync();
            if (await Task.WhenAny(exit, Task.Delay(LaunchDiagnostics.EarlyExitObservationPeriod)) == exit)
            {
                await logTask;
                throw new InvalidOperationException($"Minecraft завершился (код {game.ExitCode}). Лог: {logPath}");
            }
        }

        private static string LibraryPath(string directory, JsonElement library)
        {
            if (library.TryGetProperty("downloads", out var downloads) &&
                downloads.TryGetProperty("artifact", out var artifact) &&
                artifact.TryGetProperty("path", out var path))
                return Path.Combine(directory, path.GetString()!.Replace('/', Path.DirectorySeparatorChar));

            string coordinate = library.GetProperty("name").GetString()!;
            string[] parts = coordinate.Split(':');
            if (parts.Length is < 3 or > 4)
                throw new InvalidDataException("Неизвестный формат библиотеки: " + coordinate);
            // Maven-координаты имеют формат group:artifact:version[:classifier].
            string group = parts[0];
            string artifactName = parts[1];
            string version = parts[2];
            string classifierSuffix = parts.Length == 4 ? "-" + parts[3] : string.Empty;
            string filename = artifactName + "-" + version + classifierSuffix + MinecraftLayout.JarExtension;
            return Path.Combine(directory, group.Replace('.', Path.DirectorySeparatorChar), artifactName, version, filename);
        }

        private static bool Allowed(JsonElement element)
        {
            if (!element.TryGetProperty("rules", out var rules)) return true;
            bool allowed = false;
            foreach (JsonElement rule in rules.EnumerateArray())
            {
                if (!MatchesRule(rule)) continue;
                allowed = rule.GetProperty("action").GetString() == "allow";
            }
            return allowed;
        }

        private static bool MatchesRule(JsonElement rule)
        {
            if (rule.TryGetProperty("os", out var os))
            {
                if (os.TryGetProperty("name", out var name) && name.GetString() != JavaRuntimeDefaults.WindowsOsName) return false;
                if (os.TryGetProperty("arch", out var arch) &&
                    arch.GetString() != JavaRuntimeDefaults.X64Architecture && arch.GetString() != JavaRuntimeDefaults.X64ArchitectureAlias) return false;
                if (os.TryGetProperty("version", out var version) &&
                    !Regex.IsMatch(Environment.OSVersion.Version.ToString(), version.GetString()!)) return false;
            }
            // Для обычного запуска demo/quickPlay/customResolution выключены.
            // Feature flags are disabled unless the launcher explicitly supplies a value.
            return !rule.TryGetProperty("features", out var features) ||
                features.EnumerateObject().All(feature => !feature.Value.GetBoolean());
        }

        private static void AppendArguments(JsonElement array, List<string> target, Dictionary<string, string> variables)
        {
            foreach (JsonElement item in array.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.Object && !Allowed(item)) continue;
                JsonElement value = item.ValueKind == JsonValueKind.String ? item : item.GetProperty("value");
                if (value.ValueKind == JsonValueKind.Array)
                {
                    foreach (JsonElement part in value.EnumerateArray())
                        target.Add(ExpandArgument(part.GetString()!, variables));
                }
                else target.Add(ExpandArgument(value.GetString()!, variables));
            }
        }

        /// <summary>Подставляет значения переменных вида ${name} из JSON-профиля.</summary>
        private static string ExpandArgument(string argument, Dictionary<string, string> variables) =>
            Regex.Replace(argument, @"\$\{(?<name>[^}]+)\}", match =>
                variables.TryGetValue(match.Groups["name"].Value, out string? value) ? value :
                throw new InvalidDataException("Неизвестный параметр JSON: " + match.Value));

        private static async Task<string> FindJavaAsync(string folder, int requiredJavaVersion)
        {
            IEnumerable<string> candidates = JavaRuntimeDefaults.RelativeExecutablePaths.Select(path => Path.Combine(folder, path));
            foreach (string candidate in candidates.Where(File.Exists))
            {
                if (await IsCompatibleJavaAsync(candidate, requiredJavaVersion)) return candidate;
            }
            string? javaOnPath = FindOnPath("java.exe");
            if (javaOnPath != null && await IsCompatibleJavaAsync(javaOnPath, requiredJavaVersion)) return javaOnPath;
            throw new FileNotFoundException($"Не найдена рабочая Java {requiredJavaVersion} x{JavaRuntimeDefaults.RequiredBitness} в runtime сборки или PATH.");
        }

        private static async Task<bool> IsCompatibleJavaAsync(string java, int requiredJavaVersion)
        {
            ProcessStartInfo info = CreateJavaStartInfo(java);
            info.ArgumentList.Add("-XshowSettings:properties");
            info.ArgumentList.Add("-version");
            using var process = Process.Start(info) ?? throw new InvalidOperationException("Не удалось проверить Java.");
            Task<string> stderr = process.StandardError.ReadToEndAsync();
            Task<string> stdout = process.StandardOutput.ReadToEndAsync();
            using var timeout = new CancellationTokenSource(JavaRuntimeDefaults.ProbeTimeout);
            try
            {
                await process.WaitForExitAsync(timeout.Token);
            }
            catch (OperationCanceledException)
            {
                process.Kill(true);
                await process.WaitForExitAsync();
                throw new TimeoutException("Java не ответила на проверку версии.");
            }
            string output = await stderr + await stdout;
            return process.ExitCode == 0 &&
                Regex.IsMatch(output, $@"java.specification.version\s*=\s*{requiredJavaVersion}\s") &&
                Regex.IsMatch(output, $@"sun.arch.data.model\s*=\s*{JavaRuntimeDefaults.RequiredBitness}\s");
        }

        /// <summary>Вычисляет UUID v3 (MD5) с вариантом RFC 4122 по алгоритму offline-профилей Minecraft.</summary>
        private static string OfflineUuid(string nickname)
        {
            byte[] hash = MD5.HashData(Encoding.UTF8.GetBytes(MinecraftLaunchVariables.OfflineUuidPrefix + nickname));
            // RFC 4122: старшие 4 бита байта 6 — версия 3, старшие 2 бита байта 8 — вариант 10.
            hash[6] = (byte)((hash[6] & 0x0f) | 0x30);
            hash[8] = (byte)((hash[8] & 0x3f) | 0x80);
            string hex = Convert.ToHexString(hash).ToLowerInvariant();
            return $"{hex[..8]}-{hex[8..12]}-{hex[12..16]}-{hex[16..20]}-{hex[20..32]}";
        }

        private static string QuoteJavaArgument(string argument) =>
            "\"" + argument.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "\\r").Replace("\n", "\\n") + "\"";

        private static void RequireFile(string path)
        {
            if (!File.Exists(path)) throw new FileNotFoundException("Отсутствует файл сборки: " + path, path);
        }

        private static async Task CaptureOutput(Process game, string path, string argsPath)
        {
            using var writer = new StreamWriter(path, append: true) { AutoFlush = true };
            using var gate = new SemaphoreSlim(1, 1);
            try
            {
                await Task.WhenAll(
                    PumpOutputAsync(game.StandardOutput, writer, gate, string.Empty),
                    PumpOutputAsync(game.StandardError, writer, gate, "[stderr] "));
                await game.WaitForExitAsync();
                await writer.WriteLineAsync("Exit code: " + game.ExitCode);
            }
            finally
            {
                File.Delete(argsPath);
            }
        }

        private static async Task PumpOutputAsync(StreamReader reader, StreamWriter writer, SemaphoreSlim gate, string prefix)
        {
            while (await reader.ReadLineAsync() is { } line)
            {
                await gate.WaitAsync();
                try { await writer.WriteLineAsync(prefix + line); }
                finally { gate.Release(); }
            }
        }
    }
}
