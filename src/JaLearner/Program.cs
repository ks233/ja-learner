using Tomlyn;

namespace ja_learner
{
    internal static class Program
    {
        public static AppSettings Settings;

        private static string tomlPath;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            tomlPath = File.Exists("appsettings_local.toml") ? "appsettings_local.toml" : "appsettings.toml";
            UpdateAppSettings();

            FileSystemWatcher watcher = new FileSystemWatcher();

            //watcher.Path = Application.StartupPath;
            //watcher.Filter = tomlPath;

            //watcher.NotifyFilter = NotifyFilters.LastWrite;
            //watcher.Changed += OnConfigChanged;
            //watcher.EnableRaisingEvents = true;

            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
        private static void OnConfigChanged(object sender, FileSystemEventArgs e)
        {
            UpdateAppSettings();
        }
        private static void UpdateAppSettings()
        {
            string toml = File.ReadAllText(tomlPath);
            Settings = TomlSerializer.Deserialize<AppSettings>(toml);
        }

    }
}