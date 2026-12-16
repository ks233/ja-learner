namespace ja_learner.GUI
{
    partial class ExplainPanel
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            textBoxSentence = new TextBox();
            buttonExplain = new Button();
            panel1 = new Panel();
            webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webView).BeginInit();
            SuspendLayout();
            // 
            // textBoxSentence
            // 
            textBoxSentence.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxSentence.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            textBoxSentence.Location = new Point(3, 3);
            textBoxSentence.Multiline = true;
            textBoxSentence.Name = "textBoxSentence";
            textBoxSentence.Size = new Size(419, 76);
            textBoxSentence.TabIndex = 0;
            // 
            // buttonExplain
            // 
            buttonExplain.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            buttonExplain.Location = new Point(3, 85);
            buttonExplain.Name = "buttonExplain";
            buttonExplain.Size = new Size(419, 23);
            buttonExplain.TabIndex = 3;
            buttonExplain.Text = "分析";
            buttonExplain.UseVisualStyleBackColor = true;
            buttonExplain.Click += buttonExplain_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(webView);
            panel1.Location = new Point(3, 114);
            panel1.Name = "panel1";
            panel1.Size = new Size(419, 135);
            panel1.TabIndex = 4;
            // 
            // webView
            // 
            webView.AllowExternalDrop = true;
            webView.CreationProperties = null;
            webView.DefaultBackgroundColor = Color.White;
            webView.Dock = DockStyle.Fill;
            webView.Location = new Point(0, 0);
            webView.Name = "webView";
            webView.Size = new Size(419, 135);
            webView.TabIndex = 2;
            webView.ZoomFactor = 1D;
            // 
            // ExplainPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(buttonExplain);
            Controls.Add(textBoxSentence);
            Name = "ExplainPanel";
            Size = new Size(425, 252);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private string getHtmlTemplate()
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ 
            font-family: 'Microsoft YaHei UI', Arial, sans-serif;
            font-size: 20px;
        }}
        h1, h2, h3, h4, h5, h6, p, ol {{ 
            margin-top: 0;
            margin-bottom: 0;
        }}
    </style>
    <script>
        function setMarkdown(markdown) {{
            document.body.innerHTML = markdown;
        }}
    </script>
</head>
<body>
</body>
</html>";
        }

        private TextBox textBoxSentence;
        private Button buttonExplain;
        private Panel panel1;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
    }
}
