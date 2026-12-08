using Reqnroll;
using TfL.Api.Tests.Clients;

namespace TfL.Api.Tests.Hooks;

[Binding]
public sealed class ScenarioHooks
{
    private readonly DummyJsonClient _client;

    public ScenarioHooks(DummyJsonClient client)
    {
        _client = client;
    }

    [BeforeScenario]
    public async Task BeforeScenarioAsync()
    {
        await _client.InitializeAsync();
    }

    [AfterScenario]
    public async Task AfterScenarioAsync()
    {
        await _client.DisposeAsync();
    }
}