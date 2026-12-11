namespace WAWALauncher.Services.Services
{
    /// <summary>Значения пользовательских настроек и ограничений запуска.</summary>
    internal static class LaunchDefaults
    {
        public const int MaximumMemoryGb = 6;
        public const int MinimumMemoryGb = 2;
        public const int MaximumAllowedMemoryGb = 64;
        public const int InitialMemoryGb = 1;
        public const string PlayerName = "Player";
    }

    /// <summary>Форматы проверки идентификатора версии и offline-имени игрока.</summary>
    internal static class LaunchValidation
    {
        public const string ProfileIdPattern = @"^[a-zA-Z0-9_.-]+$";
        public const string PlayerNamePattern = @"^[a-zA-Z0-9_]{1,16}$";
    }

    /// <summary>Структура каталогов и файлов установленной Minecraft-сборки.</summary>
    internal static class MinecraftLayout
    {
        public const string VersionsDirectory = "versions";
        public const string LibrariesDirectory = "libraries";
        public const string NativesDirectory = "natives";
        public const string AssetsDirectory = "assets";
        public const string AssetIndexesDirectory = "indexes";
        public const string JsonExtension = ".json";
        public const string JarExtension = ".jar";
    }

    /// <summary>Значения переменных аргументов профиля для локального запуска.</summary>
    internal static class MinecraftLaunchVariables
    {
        public const string LauncherName = "WAWALauncher";
        public const string LauncherVersion = "1.0";
        public const string OfflineAccessToken = "0";
        public const string OfflineXuid = "0";
        public const string OfflineUserType = "offline";
        public const string OfflineUserProperties = "{}";
        public const string VersionType = "release";
        public const string OfflineUuidPrefix = "OfflinePlayer:";
        public const string ClientId = "00000000-0000-0000-0000-000000000000";
    }

    /// <summary>Параметры выбора JVM и применяемые к платформенным правилам значения.</summary>
    internal static class JavaRuntimeDefaults
    {
        public const int DefaultMajorVersion = 21;
        public const int RequiredBitness = 64;
        public const string WindowsOsName = "windows";
        public const string X64Architecture = "amd64";
        public const string X64ArchitectureAlias = "x86_64";
        public static readonly TimeSpan ProbeTimeout = TimeSpan.FromSeconds(15);

        public static readonly string[] RelativeExecutablePaths =
        {
            Path.Combine("runtime", "jre", "java-runtime-delta", "windows-x64", "java-runtime-delta", "bin", "java.exe"),
            Path.Combine("runtime", "jre", "x64", "bin", "java.exe"),
            Path.Combine("runtime", "jre", "bin", "java.exe")
        };
    }

    /// <summary>Настройки файлов диагностики запуска.</summary>
    internal static class LaunchDiagnostics
    {
        public const string DirectoryName = "logs";
        public const string FilePrefix = "minecraft-";
        public const string LogExtension = ".log";
        public const string ArgumentsExtension = ".args";
        public const string TimestampFormat = "yyyyMMdd-HHmmss-fff";
        public static readonly TimeSpan EarlyExitObservationPeriod = TimeSpan.FromSeconds(8);
    }
}
