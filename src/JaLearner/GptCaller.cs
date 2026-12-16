using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Net;

namespace ja_learner
{
    internal class GptCaller
    {
        public static async Task Chat(GPTModel model, string systemPrompt, string userPrompt, Action<string> streamCallback)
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

            try
            {
                var completionUpdates = chatClient.CompleteChatStreamingAsync(messages);
                await foreach (var completionUpdate in completionUpdates)
                {
                    if (completionUpdate.ContentUpdate.Count > 0)
                    {
                        streamCallback(completionUpdate.ContentUpdate[0].Text);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }

}
