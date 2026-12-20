using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Serilog;
using WAWALauncher.Infrastructure;

namespace WAWALauncher.Services.Services
{
    /// <summary>Формирует параметры из JSON профиля установленной сборки и запускает игру.</summary>
    public sealed class LauncherService
    {
        private const string DefaultPlayerName = "Player";
        private const string OfflinePlayerPrefix = "OfflinePlayer:";
        private const string LauncherName = "WAWALauncher";
        private const string LauncherVersion = "1.0";
        private const string OfflineAccessToken = "0";
        private const string OfflineUserType = "offline";
        private const string OfflineUserProperties = "{}";
        private const string DefaultVersionType = "release";
        private static readonly Regex InvalidPathCharacters = new("[<>:\"/\\\\|?*]", RegexOptions.Compiled);

        public Task LaunchGame()
        {
            string gamePath = GetGamePath();
            string installationPath = CommonConstants.GetDefaultMinecraftInstallationPath;
            string profilePath = Path.ChangeExtension(gamePath, ".json");

            using JsonDocument profile = JsonDocument.Parse(File.ReadAllText(profilePath));
            JsonElement root = profile.RootElement;
            string javaPath = GetJavaPath(root);

            string profileId = Path.GetFileNameWithoutExtension(gamePath);
            string versionName = GetString(root, "id") ?? profileId;
            string mainClass = GetString(root, "mainClass")
                ?? throw new InvalidDataException($"В профиле не указан главный класс: {profilePath}");
            string assetsIndex = root.TryGetProperty("assetIndex", out JsonElement assetIndexElement)
                ? GetString(assetIndexElement, "id") ?? GetString(root, "assets") ?? string.Empty
                : GetString(root, "assets") ?? string.Empty;

            string librariesPath = Path.Combine(installationPath, "libraries");
            string nativesPath = Path.Combine(Path.GetDirectoryName(gamePath)!, "natives");
            string assetsPath = Path.Combine(installationPath, "assets");
            string playerName = GetPlayerName();

            var variables = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["natives_directory"] = nativesPath,
                ["launcher_name"] = LauncherName,
                ["launcher_version"] = LauncherVersion,
                ["classpath"] = BuildClassPath(root, librariesPath, gamePath),
                ["classpath_separator"] = Path.PathSeparator.ToString(),
                ["library_directory"] = librariesPath,
                ["version_name"] = versionName,
                ["game_directory"] = installationPath,
                ["assets_root"] = assetsPath,
                ["assets_index_name"] = assetsIndex,
                ["auth_player_name"] = playerName,
                ["auth_uuid"] = GetOfflineUuid(playerName),
                ["auth_access_token"] = OfflineAccessToken,
                ["clientid"] = Guid.Empty.ToString(),
                ["auth_xuid"] = "0",
                ["user_type"] = OfflineUserType,
                ["user_properties"] = OfflineUserProperties,
                ["version_type"] = GetString(root, "type") ?? DefaultVersionType,
            };

            if (root.TryGetProperty("logging", out JsonElement logging) &&
                logging.TryGetProperty("client", out JsonElement clientLogging) &&
                GetString(clientLogging, "file", "id") is string logConfigId)
            {
                string logConfigPath = Path.Combine(assetsPath, "log_configs", logConfigId);
                if (File.Exists(logConfigPath))
                    variables["path"] = logConfigPath;
            }

            var startInfo = new ProcessStartInfo
            {
                FileName = javaPath,
                WorkingDirectory = installationPath,
                UseShellExecute = false
            };

            AddJvmArguments(startInfo, root, variables);
            AddGameArguments(startInfo, root, variables, mainClass);

            foreach (var item in startInfo.ArgumentList  )
            {
                Log.Debug($"{item}");
            }
            
            if (Process.Start(startInfo) is null)
                throw new InvalidOperationException("Не удалось запустить игру.");

            return Task.CompletedTask;
        }

        private static void AddJvmArguments(ProcessStartInfo startInfo, JsonElement profile, Dictionary<string, string> variables)
        {
            if (profile.TryGetProperty("arguments", out JsonElement arguments) &&
                arguments.TryGetProperty("jvm", out JsonElement jvmArguments) &&
                jvmArguments.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement argument in jvmArguments.EnumerateArray())
                {
                    if (IsAllowedByRules(argument, variables) && argument.TryGetProperty("value", out JsonElement value))
                        AddArgumentValue(startInfo, value, variables);
                }
            }
            else
            {
                startInfo.ArgumentList.Add("-Djava.library.path=" + variables["natives_directory"]);
                startInfo.ArgumentList.Add("-cp");
                startInfo.ArgumentList.Add(variables["classpath"]);
            }

            if (!startInfo.ArgumentList.Any(argument => argument == "-cp" || argument == "-classpath"))
            {
                startInfo.ArgumentList.Add("-cp");
                startInfo.ArgumentList.Add(variables["classpath"]);
            }

            if (profile.TryGetProperty("logging", out JsonElement logging) &&
                logging.TryGetProperty("client", out JsonElement clientLogging) &&
                clientLogging.TryGetProperty("argument", out JsonElement loggingArgument))
            {
                string argument = ReplaceVariables(loggingArgument.GetString() ?? string.Empty, variables);
                if (!string.IsNullOrWhiteSpace(argument) && !argument.Contains("${", StringComparison.Ordinal))
                    startInfo.ArgumentList.Add(argument);
            }
        }

        private static void AddGameArguments(
            ProcessStartInfo startInfo,
            JsonElement profile,
            Dictionary<string, string> variables,
            string mainClass)
        {
            startInfo.ArgumentList.Add(mainClass);

            if (profile.TryGetProperty("arguments", out JsonElement arguments) &&
                arguments.TryGetProperty("game", out JsonElement gameArguments) &&
                gameArguments.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement argument in gameArguments.EnumerateArray())
                {
                    if (IsAllowedByRules(argument, variables) && argument.TryGetProperty("value", out JsonElement value))
                        AddArgumentValue(startInfo, value, variables);
                }

                return;
            }

            if (profile.TryGetProperty("minecraftArguments", out JsonElement legacyArguments))
            {
                foreach (string argument in (legacyArguments.GetString() ?? string.Empty)
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    startInfo.ArgumentList.Add(ReplaceVariables(argument, variables));
                }
            }
        }

        private static string BuildClassPath(JsonElement profile, string librariesPath, string gamePath)
        {
            var classPath = new List<string>();
            if (profile.TryGetProperty("libraries", out JsonElement libraries) && libraries.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement library in libraries.EnumerateArray())
                {
                    if (!IsAllowedByRules(library, new Dictionary<string, string>()) ||
                        library.TryGetProperty("natives", out _))
                        continue;

                    string? artifactPath = GetString(library, "downloads", "artifact", "path");
                    if (artifactPath is null && GetString(library, "name") is string coordinates)
                        artifactPath = GetMavenPath(coordinates);

                    if (artifactPath is not null)
                    {
                        string path = Path.Combine(librariesPath, artifactPath.Replace('/', Path.DirectorySeparatorChar));
                        if (File.Exists(path))
                            classPath.Add(path);
                    }
                }
            }

            classPath.Add(gamePath);
            return string.Join(Path.PathSeparator, classPath.Distinct(StringComparer.OrdinalIgnoreCase));
        }

        private static string? GetMavenPath(string coordinates)
        {
            string[] parts = coordinates.Split(':');
            if (parts.Length < 3)
                return null;

            string groupPath = parts[0].Replace('.', '/');
            string artifact = parts[1];
            string version = parts[2];
            string classifier = parts.Length > 3 ? "-" + parts[3] : string.Empty;
            return $"{groupPath}/{artifact}/{version}/{artifact}-{version}{classifier}.jar";
        }

        private static bool IsAllowedByRules(JsonElement element, IReadOnlyDictionary<string, string> variables)
        {
            if (!element.TryGetProperty("rules", out JsonElement rules) || rules.ValueKind != JsonValueKind.Array)
                return true;

            bool allowed = false;
            foreach (JsonElement rule in rules.EnumerateArray())
            {
                if (!RuleMatches(rule, variables))
                    continue;

                allowed = GetString(rule, "action") == "allow";
            }

            return allowed;
        }

        private static bool RuleMatches(JsonElement rule, IReadOnlyDictionary<string, string> variables)
        {
            if (rule.TryGetProperty("os", out JsonElement os))
            {
                string currentOs = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "windows" :
                    RuntimeInformation.IsOSPlatform(OSPlatform.OSX) ? "osx" : "linux";
                string? ruleOs = GetString(os, "name");
                if (ruleOs is not null && ruleOs != currentOs)
                    return false;

                string? arch = GetString(os, "arch");
                string currentArch = RuntimeInformation.ProcessArchitecture switch
                {
                    Architecture.X64 => "x86_64",
                    Architecture.Arm64 => "aarch64",
                    Architecture.X86 => "x86",
                    _ => RuntimeInformation.ProcessArchitecture.ToString().ToLowerInvariant()
                };
                if (arch is not null && !Regex.IsMatch(currentArch, arch))
                    return false;
            }

            if (rule.TryGetProperty("features", out JsonElement features))
            {
                foreach (JsonProperty feature in features.EnumerateObject())
                {
                    if (!variables.TryGetValue(feature.Name, out string? value) ||
                        !bool.TryParse(value, out bool actual) ||
                        feature.Value.GetBoolean() != actual)
                        return false;
                }
            }

            return true;
        }

        private static void AddArgumentValue(ProcessStartInfo startInfo, JsonElement value, Dictionary<string, string> variables)
        {
            if (value.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement item in value.EnumerateArray())
                    AddArgumentValue(startInfo, item, variables);
            }
            else if (value.ValueKind == JsonValueKind.String)
            {
                startInfo.ArgumentList.Add(ReplaceVariables(value.GetString() ?? string.Empty, variables));
            }
        }

        private static string ReplaceVariables(string argument, IReadOnlyDictionary<string, string> variables)
        {
            return Regex.Replace(argument, @"\$\{([^}]+)\}", match =>
                variables.TryGetValue(match.Groups[1].Value, out string? value) ? value : match.Value);
        }

        private static string GetPlayerName()
        {
            string candidate = Environment.UserName;
            candidate = InvalidPathCharacters.Replace(candidate, "_");
            candidate = new string(candidate.Where(character => char.IsAsciiLetterOrDigit(character) || character == '_').Take(16).ToArray());
            return string.IsNullOrWhiteSpace(candidate) ? DefaultPlayerName : candidate;
        }

        private static string GetOfflineUuid(string playerName)
        {
            byte[] hash = MD5.HashData(Encoding.UTF8.GetBytes(OfflinePlayerPrefix + playerName));
            hash[6] = (byte)((hash[6] & 0x0f) | 0x30);
            hash[8] = (byte)((hash[8] & 0x3f) | 0x80);
            string hex = Convert.ToHexString(hash).ToLowerInvariant();
            return $"{hex[..8]}-{hex[8..12]}-{hex[12..16]}-{hex[16..20]}-{hex[20..]}";
        }

        private static string? GetString(JsonElement element, params string[] propertyNames)
        {
            foreach (string propertyName in propertyNames)
            {
                if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty(propertyName, out element))
                    return null;
            }

            return element.ValueKind == JsonValueKind.String ? element.GetString() : null;
        }

        private static string GetJavaPath(JsonElement profile)
        {
            string runtimeComponent = GetString(profile, "javaVersion", "component")
                ?? throw new InvalidDataException("В профиле не указан компонент Java runtime.");
            string operatingSystem = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "windows" :
                RuntimeInformation.IsOSPlatform(OSPlatform.OSX) ? "mac-os" : "linux";
            string architecture = RuntimeInformation.ProcessArchitecture switch
            {
                Architecture.X64 => "x64",
                Architecture.Arm64 => "arm64",
                Architecture.X86 => "x86",
                _ => throw new PlatformNotSupportedException(
                    $"Архитектура {RuntimeInformation.ProcessArchitecture} не поддерживается Minecraft runtime.")
            };
            string runtimePlatform = $"{operatingSystem}-{architecture}";
            string executableName = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "java.exe" : "java";
            string javaPath = Path.Combine(
                CommonConstants.GetDefaultMinecraftInstallationPath,
                "runtime", "jre", runtimeComponent, runtimePlatform, runtimeComponent, "bin", executableName);

            if (!File.Exists(javaPath))
                throw new FileNotFoundException($"Не найден исполняемый файл Java: {javaPath}", javaPath);

            return javaPath;
        }

        private static string GetGamePath()
        {
            string metadataPath = CommonConstants.DownloadedAssemblyVersionsFilePath;
            if (!File.Exists(metadataPath))
                throw new FileNotFoundException($"Не найдены метаданные установленной сборки: {metadataPath}", metadataPath);

            using JsonDocument metadata = JsonDocument.Parse(File.ReadAllText(metadataPath));
            string profileId = GetString(metadata.RootElement, "ProfileId")
                ?? throw new InvalidDataException($"В метаданных сборки не указан ProfileId: {metadataPath}");
            if (profileId is "." or ".." || Path.GetFileName(profileId) != profileId)
                throw new InvalidDataException($"Некорректный ProfileId в метаданных сборки: {profileId}");
            string gamePath = Path.Combine(CommonConstants.GetDefaultMinecraftInstallationPath,
                "versions", profileId, $"{profileId}.jar");

            if (!File.Exists(gamePath))
                throw new FileNotFoundException($"Не найден файл игры: {gamePath}", gamePath);

            string profilePath = Path.ChangeExtension(gamePath, ".json");
            if (!File.Exists(profilePath))
                throw new FileNotFoundException($"Не найден JSON профиль игры: {profilePath}", profilePath);

            return gamePath;
        }
    }
}
