namespace GithubProfile;

public static class Constants
{
    public static string ApiKey { get; }

    static Constants()
    {
        ApiKey = Environment.GetEnvironmentVariable("API_KEY")
            ?? throw new InvalidOperationException("API_KEY no está definida");
    }
}
