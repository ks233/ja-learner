using Tomlyn;

namespace ja_learner
{
    internal static class Program
    {
        public static AppSettings Settings;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
#if DEBUG
            string toml = File.ReadAllText("appsettings_local.toml");
#else
            string toml = File.ReadAllText("appsettings.toml");
#endif

            Settings = TomlSerializer.Deserialize<AppSettings>(toml);
            Application.Run(new MainForm());
        }
    }
}