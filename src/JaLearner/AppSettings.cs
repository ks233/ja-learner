namespace ja_learner
{
    internal class AppSettings
    {
        public int Port { get; set; }
        public string HttpProxy { get; set; }
        public record GPTSettings(
            string TranslateExtraPromptDir,
            string TranslatePrompt,
            string ExplainPrompt,
            List<GPTModel> Models
        );
        public GPTSettings GPT { get; set; }
    }

    public record GPTModel(
        string Alias,
        string ApiKey,
        string ApiUrl,
        string ModelName
    );
}
