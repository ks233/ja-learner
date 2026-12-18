using Microsoft.Web.WebView2.Core;
using System.Diagnostics;
using Microsoft.VisualBasic;
using System.Text.Json;

namespace ja_learner
{
    public partial class MainForm : Form
    {
        DictForm dictForm;

        Size defaultMinSize;

        TextAnalyzer textAnalyzer = new TextAnalyzer();

        ClipboardMonitor clipboardMonitor;
        private string sentence = "";
        private bool immersiveMode = false;
        private bool ImmersiveMode
        {
            get { return immersiveMode; }
            set
            {
                if (value)
                {
                    webView.Parent = this;
                    tabControl.Hide();
                    panel1.Hide();
                    FormBorderStyle = FormBorderStyle.None;
                    MinimumSize = new Size(0, 0);
                }
                else
                {
                    webView.Parent = tabControl.TabPages[0];
                    tabControl.Show();
                    panel1.Show();
                    FormBorderStyle = FormBorderStyle.Sizable;
                    MinimumSize = defaultMinSize;
                }
                immersiveMode = value;
            }
        }
        private string Sentence
        {
            get { return sentence; }
            set
            {
                sentence = value;
                dictForm.UpdateTranslationPanelText(sentence);
                UpdateMecabResult(textAnalyzer.Analyze(sentence));
                if (checkBoxAutoTranslate.Checked) TranslateSentence();
            }
        }

        public MainForm()
        {
            InitializeComponent();

            clipboardMonitor = new ClipboardMonitor();
            clipboardMonitor.ClipboardChanged += ClipboardMonitor_ClipboardChanged;
        }

        private void ClipboardMonitor_ClipboardChanged(object? sender, EventArgs e)
        {
            UpdateSentenceFromClipboard();
        }

        private void UpdateSentenceFromClipboard()
        {
            try
            {
                if (ClipboardMode && Clipboard.ContainsText())
                {
                    Sentence = Clipboard.GetText(TextDataFormat.UnicodeText).Trim().Replace("　", "");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private async Task InitializeWebView()
        {
            await webView.EnsureCoreWebView2Async(null);
            webView.CoreWebView2.Settings.IsStatusBarEnabled = false;
            webView.CoreWebView2.Profile.PreferredColorScheme = CoreWebView2PreferredColorScheme.Light;
            // 处理打开新窗口（用默认浏览器打开）
            webView.CoreWebView2.NewWindowRequested += CoreWebView2_NewWindowRequested;
            // 接收js消息（查词典）
            webView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            checkBoxClipboardMode.Enabled = false;
            // 初始化 webview
            await InitializeWebView();
#if DEBUG
            webView.Source = new Uri("http://localhost:5173/"); // dev
            Text += " - Debug -";
            buttonDebug.Show();
#else
            // 初始化 HTTP 服务器
            HttpServer.StartServer();
            webView.Source = new Uri($"http://localhost:{HttpServer.Port}/"); // build
            Text += $" - {HttpServer.Port} -";
#endif

            // 初始化 DictForm
            dictForm = new DictForm(this);
            await dictForm.Initialize();

            checkBoxClipboardMode.Enabled = true;
            UpdateExtraPromptCombobox();

            // 初始化 MainForm
            if (Program.Settings.HttpProxy != string.Empty)
            {
                checkBoxUseProxy.Enabled = true;
                checkBoxUseProxy.Text = $"HTTP代理：{Program.Settings.HttpProxy}";
            }
            comboBoxTranslator.SelectedIndex = 0;
            defaultMinSize = MinimumSize;

            foreach (var model in Program.Settings.GPT.Models)
            {
                comboBoxTranslator.Items.Add(model.Alias);
            }
        }

        private void CoreWebView2_NewWindowRequested(object sender, CoreWebView2NewWindowRequestedEventArgs e)
        {
            e.Handled = true; // 防止WebView2打开新窗口

            // 使用默认浏览器打开链接
            Process.Start(new ProcessStartInfo(e.Uri) { UseShellExecute = true });
        }
        private async void CoreWebView2_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            string message = e.TryGetWebMessageAsString();
            if (message == "INIT")
            {
                webView.SendMessage("katakana.setUseAI", Program.Settings.Katakana.UseAI ? "true" : "false");
                return;
            }
            // 来自webview的特殊按键事件处理
            if (message == "DBLCLICK")
            {
                ImmersiveMode = !ImmersiveMode;
                return;
            }
            if (message == "MOUSEDOWN")
            {
                // if (ImmersiveMode)
                {
                    Drag();
                }
                return;
            }
            if (message.StartsWith("[CMD]"))
            {
                var extensions = Program.Settings.Extensions;
                if (extensions != null && extensions.Count > 0)
                {
                    var word = message.Substring(5).Trim();
                    var cmd = extensions[0].Command;
                    _ = CommandRunner.RunBatch(cmd, word, sentence, string.Empty);
                }
                return;
            }
            if (message.StartsWith("[KATAKANA_GPT]"))
            {
                if (!Program.Settings.Katakana.UseAI) return;
                var word = message.Substring("[KATAKANA_GPT]".Length).Trim();
                Debug.WriteLine($"处理片假名：{word}");
                try
                {
                    var modelAlias = Program.Settings.Katakana.ModelAlias;
                    var prompt = $"{Program.Settings.Katakana.Prompt}";
                    var model = Program.Settings.GPT.Models.First(m => m.Alias == modelAlias);

                    var res = await Task.Run(() =>
                        GptCaller.Chat(model, prompt, $"完整句子：{Sentence}\n单词：{word}")
                    );
                    webView.SendMessage("katakana.updateWord", new string[] { word, res });
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                }
                return;
            }

            dictForm.SearchText(message);
            dictForm.ShowAndFocus();
            Focus();
        }

        private void UpdateMecabResult(List<TextAnalyzerResult> analyzerResults)
        {
            webView.SendMessage("updateData", analyzerResults.Select(r => new
            {
                surface = r.Surface,
                pos = r.Pos,
                basic = r.Basic,
                reading = r.Reading
            }));
        }

        private void AppendTranslationText(string text)
        {
            webView.SendMessage("appendTranslationText", text);
        }
        private void ClearTranslationText()
        {
            webView.SendMessage("clearTranslationText", 0);
        }


        private void MainForm_SizeChanged(object sender, EventArgs e)
        {
            if (timerWindowAttach.Enabled)
            {
                heightAfter = Height;
                if (dictForm.Visible)
                {
                    dictForm.Width = Right - WindowAttacher.TargetWindowRect.Right;
                }
            }
        }


        private Point locationBefore; // 记录普通模式下窗口的位置
        private Size sizeBefore; // 记录普通模式下窗口的大小
        private int heightAfter = 200; // 附着模式时，窗体通常会比较矮

        private void checkBoxWindowAttach_CheckedChanged(object sender, EventArgs e)
        {
            WindowAttacher.TargetHwnd = IntPtr.Parse(textBoxHwnd.Text);

            if (checkBoxWindowAttach.Checked)
            {
                // 记录普通状态的窗口位置，切换到吸附状态下的窗口位置
                sizeBefore = Size;
                locationBefore = Location;
                Height = heightAfter;
                timerWindowAttach.Enabled = true;
            }
            else
            {
                timerWindowAttach.Enabled = false;
                heightAfter = Height;
                Size = sizeBefore;
                Location = locationBefore;
            }
        }

        private void timerWindowAttach_Tick(object sender, EventArgs e)
        {
            try
            {
                WindowAttacher.AttachWindows(this, dictForm);
            }
            catch
            {
                WindowAttach = false;
            }
        }

        private bool windowAttach = false;

        private bool WindowAttach
        {
            get
            {
                return windowAttach;
            }
            set
            {
                windowAttach = value;
                checkBoxWindowAttach.Checked = windowAttach;
                timerWindowAttach.Enabled = windowAttach;
            }
        }

        private void checkBoxClipboardMode_CheckedChanged(object sender, EventArgs e)
        {
            ClipboardMode = checkBoxClipboardMode.Checked;
            if (ClipboardMode)
            {
                Sentence = Clipboard.GetText(TextDataFormat.UnicodeText).Trim().Replace("　", "");
            }
        }

        private bool ClipboardMode
        {
            get
            {
                return checkBoxClipboardMode.Checked;
            }
            set
            {
                checkBoxClipboardMode.Checked = value;
                btnInputText.Enabled = !value;
                if (value)
                {
                    clipboardMonitor.Start();
                }
                else
                {
                    clipboardMonitor.Stop();
                }
            }
        }

        private void btnInputText_Click(object sender, EventArgs e)
        {
            Sentence = Interaction.InputBox("手动输入", "输入句子", "", 0, 0);
        }

        private void timerSelectWindow_Tick(object sender, EventArgs e)
        {
            IntPtr hwnd = WindowAttacher.GetHwndByCursorPoint();
            textBoxHwnd.Text = hwnd.ToString();

            // 判断鼠标是否按下
            bool mouseDown = WindowAttacher.MouseDown(MouseButtons.Left);

            if (mouseDown)
            {
                timerSelectWindow.Enabled = false;
            }
        }

        private void btnSelectWindow_Click(object sender, EventArgs e)
        {
            WindowAttach = false;
            timerSelectWindow.Enabled = true;
        }

        private void checkBoxDark_CheckedChanged(object sender, EventArgs e)
        {
            webView.CoreWebView2.Profile.PreferredColorScheme = checkBoxDark.Checked ? CoreWebView2PreferredColorScheme.Dark : CoreWebView2PreferredColorScheme.Light;
        }

        private void buttonShowDictForm_Click(object sender, EventArgs e)
        {
            if (!dictForm.Visible)
            {
                dictForm.ShowAndFocus();
            }
            else
            {
                dictForm.Hide();
            }
        }


        private void textBoxHwnd_TextChanged(object sender, EventArgs e)
        {
            try
            {
                IntPtr hwnd = IntPtr.Parse(textBoxHwnd.Text);
                string windowTitle = WindowAttacher.GetWindowTitle(hwnd);
                checkBoxWindowAttach.Text = $"与【{windowTitle}】对齐";
                // 判断窗口句柄是不是自己的
                if (hwnd == Handle || hwnd == dictForm.Handle)
                {
                    checkBoxWindowAttach.Enabled = false;
                    return;
                }
                checkBoxWindowAttach.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void TranslateSentence()
        {
            if (comboBoxTranslator.SelectedIndex == 0)
            {
                // 谷歌翻译
                webView.SendMessage("runGoogleTransV2", sentence.Replace("\r\n", ""));
            }
            else if (comboBoxTranslator.SelectedIndex == 1)
            {
                // 谷歌翻译备用接口
                webView.SendMessage("runGoogleTrans", sentence.Replace("\r\n", ""));
            }
            else
            {
                ClearTranslationText();
                var prompt = Program.Settings.GPT.TranslatePrompt;
                var model = Program.Settings.GPT.Models[comboBoxTranslator.SelectedIndex - 2];
                // 测试连续调用 5 次 Ollama 为什么会崩溃？
                // System.AccessViolationException:“Attempted to read or write protected memory. This is often an indication that other memory is corrupt.”
                _ = GptCaller.Chat(model, prompt, sentence, AppendTranslationText);
            }
        }

        private void buttonTranslate_Click(object sender, EventArgs e)
        {
            TranslateSentence();
        }

        private void checkBoxTopmost_CheckedChanged(object sender, EventArgs e)
        {
            TopMost = checkBoxTopmost.Checked;
        }

        #region 额外 prompt 设置
        private void buttonUpdateExtraPrompt_Click(object sender, EventArgs e)
        {
            RuntimeConfig.UpdateExtraPrompt();
            MessageBox.Show($"已重新读取文件{RuntimeConfig.ExtraPromptFilename}:\n" + RuntimeConfig.ExtraPrompt);
        }

        private void checkBoxUseExtraPrompt_CheckedChanged(object sender, EventArgs e)
        {
            RuntimeConfig.useExtraPrompt = checkBoxUseExtraPrompt.Checked;
        }

        private void comboBoxExtraPrompts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxExtraPrompts.SelectedIndex != -1)
            {
                checkBoxUseExtraPrompt.Enabled = true;
            }
            RuntimeConfig.ExtraPromptFilename = comboBoxExtraPrompts.Text;
        }

        private void UpdateExtraPromptCombobox()
        {
            string text = comboBoxExtraPrompts.Text;
            comboBoxExtraPrompts.Items.Clear();
            string[] extra_prompt_files = RuntimeConfig.GetExtraPromptFiles();
            foreach (string filename in extra_prompt_files)
            {
                comboBoxExtraPrompts.Items.Add(filename);

                if (filename == text)
                {
                    comboBoxExtraPrompts.SelectedIndex = comboBoxExtraPrompts.Items.Count - 1;
                }
            }
            if (comboBoxExtraPrompts.SelectedIndex == -1)
            {
                checkBoxUseExtraPrompt.Enabled = false;
            }
        }

        private void comboBoxExtraPrompts_Click(object sender, EventArgs e)
        {
            UpdateExtraPromptCombobox();
        }
        #endregion

        private void checkBoxTranslateKatakana_CheckedChanged(object sender, EventArgs e)
        {
            webView.SendMessage("setTranslateKatakana", checkBoxTranslateKatakana.Checked);
        }

        #region 调整窗口大小
        // https://stackoverflow.com/questions/31199437/borderless-and-resizable-form-c
        // 从↑抄来的代码，无边框模式下可调整窗口大小
        const int WM_NCHITTEST = 0x0084;
        const int HTCLIENT = 1;
        const int HTCAPTION = 2;
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            switch (m.Msg)
            {
                case WM_NCHITTEST:
                    if (m.Result == (IntPtr)HTCLIENT)
                    {
                        m.Result = (IntPtr)HTCAPTION;
                    }
                    break;
            }
        }
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.Style |= 0x40000;
                return cp;
            }
        }
        #endregion

        #region 窗口拖拽
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        private void Drag()
        {
            ReleaseCapture();
            SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
        }
        #endregion
        private void checkBoxUseProxy_CheckedChanged(object sender, EventArgs e)
        {
            RuntimeConfig.UseProxy = checkBoxUseProxy.Checked;
        }

        private void buttonDebug_Click(object sender, EventArgs e)
        {
            Debug.WriteLine("Debug");
        }
    }
}