namespace WAWALauncher.Services.Models
{
    /// <summary>Пользовательские настройки запуска Minecraft.</summary>
    public sealed record LaunchOptions
    {
        /// <summary>Корневая папка уже установленной сборки.</summary>
        public string? InstancePath { get; init; }

        /// <summary>Идентификатор профиля из каталога versions; при null берётся из метаданных установки.</summary>
        public string? ProfileId { get; init; }

        /// <summary>Максимальный размер кучи JVM в гигабайтах.</summary>
        public int MaximumMemoryGb { get; init; } = global::WAWALauncher.Services.Services.LaunchDefaults.MaximumMemoryGb;

        /// <summary>Игровое имя локального offline-пользователя.</summary>
        public string PlayerName { get; init; } = global::WAWALauncher.Services.Services.LaunchDefaults.PlayerName;
    }
}
