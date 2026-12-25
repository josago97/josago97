using System.ClientModel;
using System.ClientModel.Primitives;
using OpenAI;
using OpenAI.Chat;

namespace GithubProfile;

internal class Model
{
    private const string BASE_URL = "https://api.groq.com/openai/v1";
    private static readonly string[] MODELS = [
        "openai/gpt-oss-120b",
        "llama-3.3-70b-versatile",
        "openai/gpt-oss-20b",
        "llama-3.1-8b-instant"
    ];
    private static readonly OpenAIClientOptions CHAT_CLIENT_OPTIONS = new OpenAIClientOptions
    {
        Endpoint = new Uri(BASE_URL),
        NetworkTimeout = TimeSpan.FromMinutes(10),
        RetryPolicy = new ClientRetryPolicy(5)
    };

    private ApiKeyCredential _credentials = new ApiKeyCredential(Constants.OpenRouterApiKey);

    public async Task<string> SendMessageAsync(string message)
    {
        string? responseText = null;
        int modelIndex = 0;
        Exception? lastException = null;

        do
        {
            ChatClient chatClient = new ChatClient(MODELS[modelIndex], _credentials, CHAT_CLIENT_OPTIONS);

            try
            {
                ChatCompletion response = await chatClient.CompleteChatAsync(message);
                responseText = response.Content[0].Text;
            }
            catch (Exception ex)
            {
                lastException = ex;
                modelIndex++;
            }
        } 
        while (string.IsNullOrWhiteSpace(responseText) && modelIndex < MODELS.Length);

        if (lastException is not null)
            throw lastException;

        if (responseText is null)
            throw new Exception("AI model did not respond");

        return responseText;
    }
}
