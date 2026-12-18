using System.Text;

namespace ja_learner.GUI
{
    public partial class ExplainPanel : UserControl
    {
        public ExplainPanel()
        {
            InitializeComponent();
#if DEBUG
            webView.Source = new Uri("http://localhost:5173/md"); // dev
#else
            webView.Source = new Uri($"http://localhost:{HttpServer.Port}/md"); // build
#endif
            if (Program.Settings.GPT.Models == null || Program.Settings.GPT.Models.Count == 0)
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
            webView.SendMessage("md.set", string.Empty); // 清空
            _ = GptCaller.Chat(Program.Settings.GPT.Models[0], Program.Settings.GPT.ExplainPrompt, textBoxSentence.Text, s => webView.SendMessage("md.append", s));
        }
    }
}
