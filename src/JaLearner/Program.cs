using Tomlyn;

namespace ja_learner
{
    internal static class Program
    {
        public static AppSettings settings;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            string toml = File.ReadAllText("appsettings.toml");
            settings = TomlSerializer.Deserialize<AppSettings>(toml);
            Application.Run(new MainForm());
        }
    }
}