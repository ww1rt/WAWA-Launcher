namespace WAWALauncher.Infrastructure
{
    public static class CommonConstants
    {
        public const string AssemblyVersionsUrl = "https://github.com/ww1rt/LAU/releases/download/latest/Assembly.json";
        public const string ProjectDefinitionUrl = @"https://github.com/ww1rt/LAU/releases/download/latest/Projects.json";

        public static string LauncherSpecialFilesPath => GetLocalAppDataPath();
        public static string LauncherDownloadsPath => Path.Combine(GetLocalAppDataPath(), "Downloads");
        public static string DownloadedAssemblyVersionsFilePath => Path.Combine(CommonConstants.LauncherSpecialFilesPath, CommonConstants.DownloadedAssemblyVersionsFilename);
        public static string GetDefaultMinecraftInstallationPath => DefaultMinecraftInstallationPath();
        public static string GetModsInstallationPath => Path.Combine(DefaultMinecraftInstallationPath(), Mods);
        public static string GetManifestsStoragePath => Path.Combine(LauncherSpecialFilesPath, "manifests");

        public const string AssemblyVersionsFilename = "assembly.json";
        public const string DownloadedAssemblyVersionsFilename = "downloaded_assembly.json";
        public const string Mods = "mods";


        public const string CorePackFile = "core.zip";
        public const string ModPackFile = "mods.zip";

        public const string ResourcesFile = "resources.zip";
        public const string ProjectDefinitionFileName = "project.json";

        //TODO: extract directory creation
        private static string GetLocalAppDataPath()
        {
            string baseFolder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appFolder = Path.Combine(baseFolder, "WAWALauncher");
            Directory.CreateDirectory(appFolder);

            return appFolder;
        }

        private static string DefaultMinecraftInstallationPath()
        {
            string baseFolder = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(baseFolder, ".wawa-minecraft");
        }
    }
}
