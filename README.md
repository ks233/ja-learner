<h1 align="center">KS的日语学习工具 v0.5</h1>
<div align="center">
    <strong>📖 简易日语学习 / 视觉小说阅读辅助工具</strong>
    <br />
    <span>句子拆解 • 汉字注音 • 一键查词 • 参考翻译 • 外来语标注 • AI讲解</span>
</div> 
<h3 align="center">
    <a href="https://github.com/ks233/ja-learner/releases">下载</a><span> • </span><a href="https://github.com/ks233/ja-learner/issues">Bug 反馈</a>
</h3>
<div align="center">
    <a href="https://github.com/ks233/ja-learner">
        <img src="README/title.png" alt="Title" >
    </a>
</div>

## 功能介绍

- **语句分析**：用不同样式区分句子成分，为句子中的汉字注音
- **单词查询**：点击单词一键查询 MOJi 辞書，哪里不会点哪里
- **参考翻译**：支持谷歌翻译与 AI 翻译，把握句子整体含义
- **片假不留**：还原片假名的外来语源或含义，满屏片假名也不怕
- **游戏文本分析**：吸附并跟随游戏窗口，配合文本提取工具，实时分析游戏文本
- **AI 讲解**：调用 AI 讲解句子中的单词和语法成分，渲染为易读的 Markdown
- **自定义脚本**：灵活衔接个性化工作流，例如打开外部词典、连接 Anki

## 使用说明

### 分析与查词

- 读取剪贴板或手动输入句子
- 将鼠标悬停在单词上，快速查询离线词典
- 勾选“片假不留”把片假名单词翻译成英文
  - 默认使用谷歌翻译，可以在 `appsettings.toml` 中改为使用 AI。
  - 点击片假名单词上方的英文可以隐藏该单词的翻译，再点一下恢复显示，用于屏蔽错误的翻译结果，或让 AI 重新生成标注
- 可以用 CTRL + 滚轮调整分析界面的显示大小
  - 本质浏览器套壳，你甚至可以按 F12 打开控制台（
- 在语句分析界面点击单词快速查词
  - 左键点击单词：在词典窗口中显示 MOJi 辞書的搜索结果
  - 中键点击单词：在浏览器中打开单词在 MOJi 辞書的搜索页面
  - SHIFT + 左键点击单词：在搜索内容末尾追加单词
- 词典窗口手动搜索
  - 双击搜索框清空搜索内容
  - 点击链接跳转至对应的词典网站

![demo](README/demo.gif)

### 窗口吸附

在主窗口的“系统设置”面板中，首先点击“选择窗口”按钮，然后把鼠标移到想要吸附的窗口，点一下左键。此时右边选框中的文字会变成“与 xxx 对齐”，把选框勾上，窗口就吸附到游戏窗口边上了。

![attach](README/attach.gif)

### 游戏文本提取

本项目**并没有**内置游戏文本提取的功能，但是可以实时读取剪贴板。建议使用 [Textractor](https://github.com/Artikash/Textractor)、[manga-ocr](https://github.com/kha-white/manga-ocr) 等文本提取工具将游戏文本提取至剪贴板，然后在本软件中勾选“读取剪贴板”，即可实时同步游戏文本。配合 Textractor 的使用效果如图：

![text-extraction](README/text-extraction.gif)

### 参考翻译

目前支持了谷歌翻译和 GPT 翻译。其中谷歌翻译无需配置，可以免费无限制使用，而 GPT 需要配置 API Key，消耗 API 余额。

#### 谷歌翻译 & 谷歌生草机

两个接口调用方式不同，通常前者翻译质量更好。

> 如果你的网络环境无法访问谷歌翻译，可以尝试使用 [GoodCoder666/GoogleTranslate_IPFinder](https://github.com/GoodCoder666/GoogleTranslate_IPFinder) 等工具扫描可用 IP，然后修改 HOST。

#### 使用 GPT（需要 API Key）

可配置多个兼容 OpenAI API 的模型。

在 `appsettings.toml` 中配置 GPT 相关字段：

```toml
# Deepseek
[[GPT.Models]]
Alias = "Deepseek"
ApiKey = "sk-xxx"
ApiUrl = "https://api.deepseek.com/v1"
ModelName = "deepseek-flash"

# Ollama 本地模型
[[GPT.Models]]
Alias = "Qwen3"
ApiKey = "ollama" # 填啥都行，但不能为空
ApiUrl = "http://localhost:11434/v1"
ModelName = "qwen3.5:4b"
```

各种 Prompt 也可以在配置文件中自行修改，完成配置后就可以翻译和解释文本了。

![gpt](README/gpt.gif)

### 沉浸模式

- 双击分析页面的背景，进入仅显示语句分析的沉浸模式
- CTRL + 左键拖动窗口
- 左键拖动窗口边缘调整窗口大小

![immersive](README/immersive.gif)

### 自定义脚本

在 `/extensions` 中创建批处理脚本，可用环境变量有 `JA_WORD`、`JA_EXPLAIN`、`JA_SENTENCE`，分别表示单词、词典解释、当前句子。

在 `appsettings.toml` 中可以看到，本软件内置了两个示例：

```toml
[[Extensions]]
Name = "Google"
Command = "google.bat"

[[Extensions]]
Name = "记事本"
Command = "open-in-notepad.bat"
```

分别是“打开浏览器用谷歌搜索”和“用记事本打开”。在词典页面可以看到这两个选项。

另外，在主窗口中，中键点击单词会触发配置文件中的第一个脚本。

你可以用 AI 编写脚本，实现任何你需要的功能，如查询外部词典、接入 Anki 等，但要注意脚本的安全性。

## 使用建议

本项目的分词与注音功能基于 MeCab，虽然整体准确率还算可以，但有时会犯一些低级错误，比如在某些语境下把<ruby>身体<rt>からだ</rt></ruby>注音为 しんたい、把<ruby>二人<rt>ふたり</rt></ruby>注音为 ににん，遇到读音特殊的人名也无法正确注音。用词汇更丰富的 [UniDic](https://clrd.ninjal.ac.jp/unidic/) 词典替换 `dic` 文件夹中默认的 IPADIC 效果会稍好一些。

关于翻译引擎，谷歌翻译大部分时候足够靠谱，但由于日译中会用英语作为中间语言，有时候结果很怪。AI 大模型普遍表现不错，且能用额外 Prompt 定制翻译风格、提供语境和背景知识，翻译作品文本时一致性更强。本地小模型基本纯属娱乐，适合折腾着玩、搞节目效果（笑）。毕竟都是机翻，仅供参考，建议把本软件当做一个精读工具而不是翻译器，把注意力放在日语原文上。

外来语标注默认使用谷歌翻译将片假名单词翻译为英语，谷歌翻译无法结合语境处理同音词，也无法区分一个词是外来语、拟声词还是日语的非标准写法，而 AI 的表现就会好很多。用 AI 分析片假名看似 token 开销大，但软件会缓存已标注的片假名，减少重复调用，蹬一天也用不了几毛钱，推荐尝试。

根据作者自己的使用体验，软件的整体准确率还可以接受，但还是不建议完全初学者使用，以免被误导。如果遇到可疑的注音或翻译，建议查询更权威的词典，比如 [Weblio 辞書](https://www.weblio.jp/)、大辞林、小学馆日中，网络用语可以查 [ニコニコ大百科](https://dic.nicovideo.jp/)。

## 相关项目

开坑的想法主要来源于 [YUKI 翻译器](https://github.com/project-yuki/YUKI) 和 [Translation-Aggregator](https://github.com/Translation-Aggregator/Translation-Aggregator)，前者支持了丰富的翻译接口，内置了文本提取功能，但使用起来比较复杂，且缺少快速查词的功能；后者虽然可以鼠标悬停查词，但只有日英词典、界面比较古老，而且翻译接口几乎炸完了，于是我决定搓一个更简单、更符合自己需求的工具。

使用的第三方工具与参考资料：

- 形态分析：[taku910/mecab](https://github.com/taku910/mecab) 的 .Net 移植版本 [kekyo/MeCab.DotNet](https://github.com/kekyo/MeCab.DotNet)
- ChatGPT：[openai/openai-dotnet](https://github.com/openai/openai-dotnet)
- 前端页面：[WebView2 控件](https://www.nuget.org/packages/Microsoft.Web.WebView2)，Vite + Vue
- 单词搜索：[MOJi 辞書](https://www.mojidict.com/)
- 谷歌翻译：参考了 [FilipePS/Traduzir-paginas-web](https://github.com/FilipePS/Traduzir-paginas-web) 的 API 调用方式
- 其它参考资源：[taishi-i/awesome-japanese-nlp-resources](https://github.com/taishi-i/awesome-japanese-nlp-resources)
- 悬停词典：从 [greyindex/jitendex-yomitan-zh](https://github.com/greyindex/jitendex-yomitan-zh) 整理
