namespace ja_learner.GUI
{
    public partial class ExplainPanel : UserControl
    {
        private GptCaller model;
        public ExplainPanel()
        {
            InitializeComponent();
#if DEBUG
            webView.Source = new Uri("http://localhost:5173/md"); // dev
#else
            webView.Source = new Uri($"http://localhost:{HttpServer.Port}/md"); // build
#endif
            if (Program.settings.GPT.Models == null || Program.settings.GPT.Models.Count == 0)
            {
                buttonExplain.Enabled = false;
            }
        }

        public void UpdateText(string text)
        {
            textBoxSentence.Text = text;
        }

        private void buttonExplain_Click(object sender, EventArgs e)
        { 
            var markdownContent = "";
            webView.SendMessage("md.set", string.Empty); // 清空
            _ = GptCaller.Chat(Program.settings.GPT.Models[0], Program.settings.GPT.ExplainPrompt, textBoxSentence.Text, res =>
            {
                markdownContent += res;
                webView.SendMessage("md.append", res); // 增量
            });
        }
    }
}
