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

        private async void buttonExplain_Click(object sender, EventArgs e)
        {
            buttonExplain.Enabled = false;
            buttonExplain.Text = "生成中...";
            webView.SendMessage("md.set", string.Empty); // 清空
            GPTModel model = Program.Settings.GPT.Models.Find(m => m.Alias == Program.Settings.GPT.ExplainModel);
            if (model == null)
            {
                MessageBox.Show("没有找到模型！");
            }
            else
            {
                await GptCaller.Chat(model, Program.Settings.GPT.ExplainPrompt, textBoxSentence.Text, s => webView.SendMessage("md.append", s));
            }
            buttonExplain.Enabled = true;
            buttonExplain.Text = "分析";
        }
    }
}
