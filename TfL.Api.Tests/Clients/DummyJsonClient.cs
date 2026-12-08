
using Microsoft.Playwright;
using TfL.Api.Tests.Configuration;

namespace TfL.Api.Tests.Clients;

public sealed class DummyJsonClient : IAsyncDisposable
{
    private IPlaywright? _playwright;
    private IAPIRequestContext? _requestContext;

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();

        _requestContext = await _playwright.APIRequest.NewContextAsync(
            new APIRequestNewContextOptions
            {
                BaseURL = TestConfiguration.BaseUrl,
                Timeout = TestConfiguration.RequestTimeoutMs
            });
    }

    public IAPIRequestContext Request =>
        _requestContext ?? throw new InvalidOperationException(
            "API request context has not been initialized.");

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_requestContext is not null)
            {
                await _requestContext.DisposeAsync();
            }
        }
        finally
        {
            _playwright?.Dispose();
        }
    }
}
