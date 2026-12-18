using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Net;
using System.Text;

namespace ja_learner
{
    internal class GptCaller
    {
        public static async Task<string> Chat(GPTModel model, string systemPrompt, string userPrompt, Action<string> streamCallback = null, CancellationTokenSource cts = null)
        {
            OpenAIClientOptions opt = new OpenAIClientOptions() { Endpoint = new Uri(model.ApiUrl) };
            if (RuntimeConfig.UseProxy)
            {
                var httpClient = new HttpClient(new HttpClientHandler
                {
                    Proxy = new WebProxy("http://127.0.0.1:7890"),
                    UseProxy = true
                });
                opt.Transport = new HttpClientPipelineTransport(httpClient);
            }

            if (RuntimeConfig.useExtraPrompt)
            {
                systemPrompt += RuntimeConfig.ExtraPrompt;
            }
            ChatClient chatClient = new(
                    model: model.ModelName,
                    credential: new ApiKeyCredential(model.ApiKey),

                    options: opt
                );

            List<ChatMessage> messages = new List<ChatMessage>();
            messages.Add(new SystemChatMessage(systemPrompt));
            messages.Add(new UserChatMessage(userPrompt));
            ChatCompletionOptions completionOption = new();

            // 关闭 ollama 的思考
#pragma warning disable OPENAI001
            completionOption.ReasoningEffortLevel = new ChatReasoningEffortLevel("none");
#pragma warning restore OPENAI001

            StringBuilder sb = new StringBuilder();
            try
            {

                var completionUpdates = chatClient.CompleteChatStreamingAsync(messages, completionOption);
                await foreach (var completionUpdate in completionUpdates)
                {
                    if (cts != null && cts.Token.IsCancellationRequested) break;
                    if (completionUpdate.ContentUpdate.Count > 0)
                    {
                        streamCallback?.Invoke(completionUpdate.ContentUpdate[0].Text);
                        sb.Append(completionUpdate.ContentUpdate[0].Text);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return sb.ToString();
        }
    }

}
