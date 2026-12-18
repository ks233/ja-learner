namespace ja_learner
{
    internal class AppSettings
    {
        public int Port { get; set; }
        public string HttpProxy { get; set; }
        public record GPTSettings(
            string TranslatePrompt,
            string ExplainModel,
            string ExplainPrompt,
            List<GPTModel> Models
        );
        public GPTSettings GPT { get; set; }
        public record Extension(string Name, string Command);
        public List<Extension> Extensions { get; set; }
        public record KatakanaSettings(bool UseAI, string ModelAlias, string Prompt);
        public KatakanaSettings Katakana { get; set; }
    }

    public record GPTModel(
        string Alias,
        string ApiKey,
        string ApiUrl,
        string ModelName
    );

    public class CallExtensionMessage
    {
        public string extName { get; set; }
        public string word { get; set; }
        public string explain { get; set; }
        public string sentence { get; set; }
    }
}
