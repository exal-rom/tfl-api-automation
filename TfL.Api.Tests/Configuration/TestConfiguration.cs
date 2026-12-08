namespace TfL.Api.Tests.Configuration;

public static class TestConfiguration
{
    public static string BaseUrl =>
        Environment.GetEnvironmentVariable("DUMMYJSON_BASE_URL")
        ?? "https://dummyjson.com";

    public static string Username =>
        Environment.GetEnvironmentVariable("DUMMYJSON_USERNAME")
        ?? "emilys";

    public static string Password =>
        Environment.GetEnvironmentVariable("DUMMYJSON_PASSWORD")
        ?? "emilyspass";

    public const int RequestTimeoutMs = 30000;

    public const int TokenExpiryMinutes = 30;
}