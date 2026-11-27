namespace WAWALauncher.Infrastructure
{
    public static class CommonConstants
    {
        public const string AssemblyVersionsUrl = "https://github.com/ww1rt/LAU/releases/download/latest/Assembly.json";

        public static string LauncherSpecialFilesPath { get =>  GetAppDataPath(); }
        public static string LauncherDownloadsPath { get => Path.Combine(GetAppDataPath(), ""); }
        public static string DownloadedAssemblyVersionsFilePath { get => Path.Combine(CommonConstants.LauncherSpecialFilesPath, CommonConstants.DownloadedAssemblyVersionsFilename); }
        public const string AssemblyVersionsFilename = "assembly.json";
        public const string DownloadedAssemblyVersionsFilename = "downloaded_assembly.json";

        public const string CorePackFile = "core.zip";
        public const string ModPackFile = "mods.zip";

        public const string ConfigsPackFile = "config.zip";

        private static string GetAppDataPath()
        {
            string baseFolder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appFolder = Path.Combine(baseFolder, "WAWALauncher");
            Directory.CreateDirectory(appFolder);

            return appFolder;
        }
    }
}
