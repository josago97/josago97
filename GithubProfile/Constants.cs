namespace GithubProfile;

public static class Constants
{
    public static string OpenRouterApiKey { get; }

    static Constants()
    {
        OpenRouterApiKey = Environment.GetEnvironmentVariable("API_KEY")
            ?? throw new InvalidOperationException("API_KEY no está definida");
    }
}
