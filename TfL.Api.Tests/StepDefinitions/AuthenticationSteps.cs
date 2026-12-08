
using System.Text.Json;
using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;
using TfL.Api.Tests.Clients;
using TfL.Api.Tests.Configuration;

namespace TfL.Api.Tests.StepDefinitions;

[Binding]
public sealed class AuthenticationSteps
{
    private readonly DummyJsonClient _client;

    private string _username = string.Empty;
    private string _password = string.Empty;
    private string? _accessToken;

    private IAPIResponse _response = null!;
    private JsonElement _responseBody;

    public AuthenticationSteps(DummyJsonClient client)
    {
        _client = client;
    }

    // =========================================================
    // Shared authentication setup
    // =========================================================

    [Given("a registered user with valid credentials")]
    public void GivenARegisteredUser()
    {
        _username = TestConfiguration.Username;
        _password = TestConfiguration.Password;
    }

    // =========================================================
    // TC01 - Authenticate and store the access token
    // =========================================================

    [When("the user submits an authentication request")]
    public async Task WhenTheUserAuthenticates()
    {
        await SubmitAuthenticationRequestAsync();
    }

    [Then("the authentication response status should be {int}")]
    public void ThenTheResponseStatusShouldBe(int expectedStatus)
    {
        Assert.That(
            _response.Status,
            Is.EqualTo(expectedStatus));
    }

    [Then("a valid access token should be returned")]
    public async Task ThenAnAccessTokenShouldBeReturned()
    {
        await ValidateAuthenticationResponseAsync();
    }

    [Then("the access token should be stored for authenticated requests")]
    public void ThenTheAccessTokenShouldBeStored()
    {
        StoreAccessToken();

        Assert.That(
            _accessToken,
            Is.Not.Null.And.Not.Empty);

        Assert.That(
            _accessToken,
            Is.EqualTo(
                _responseBody.GetProperty("accessToken").GetString()));
    }

    // =========================================================
    // TC02 - Verify the currently authenticated user
    // =========================================================

    [Given("the user has successfully authenticated")]
    public async Task GivenTheUserHasAuthenticated()
    {
        await SubmitAuthenticationRequestAsync();

        Assert.That(
            _response.Status,
            Is.EqualTo(200),
            "Authentication failed during scenario setup.");

        await ValidateAuthenticationResponseAsync();

        StoreAccessToken();
    }

    [When("the authenticated user requests their account information")]
    public async Task WhenTheUserRequestsAccountInformation()
    {
        Assert.That(
            _accessToken,
            Is.Not.Null.And.Not.Empty,
            "No access token is available.");

        _response = await _client.Request.GetAsync(
            "/auth/me",
            new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Authorization"] = $"Bearer {_accessToken}"
                }
            });

        Assert.That(
            _response.Status,
            Is.EqualTo(200),
            "Authenticated account information could not be retrieved.");

        _responseBody = (await _response.JsonAsync())
            ?? throw new InvalidOperationException(
                "Account information response contains no JSON.");
    }

    [Then("the authenticated user ID should be {int}")]
    public void ThenTheUserIdShouldBe(int expectedId)
    {
        Assert.That(
            _responseBody.GetProperty("id").GetInt32(),
            Is.EqualTo(expectedId));
    }

    [Then("the authenticated user first name should be {string}")]
    public void ThenTheFirstNameShouldBe(string expectedFirstName)
    {
        Assert.That(
            _responseBody.GetProperty("firstName").GetString(),
            Is.EqualTo(expectedFirstName));
    }

    [Then("the authenticated user last name should be {string}")]
    public void ThenTheLastNameShouldBe(string expectedLastName)
    {
        Assert.That(
            _responseBody.GetProperty("lastName").GetString(),
            Is.EqualTo(expectedLastName));
    }

    // =========================================================
    // Reusable authentication helpers
    // =========================================================

    private async Task SubmitAuthenticationRequestAsync()
    {
        _response = await _client.Request.PostAsync(
            "/auth/login",
            new APIRequestContextOptions
            {
                DataObject = new
                {
                    username = _username,
                    password = _password,
                    expiresInMins = TestConfiguration.TokenExpiryMinutes
                }
            });
    }

    private async Task ValidateAuthenticationResponseAsync()
    {
        _responseBody = (await _response.JsonAsync())
            ?? throw new InvalidOperationException(
                "Authentication response contains no JSON.");

        Assert.That(
            _responseBody.TryGetProperty("accessToken", out var token),
            Is.True,
            "Authentication response does not contain an access token.");

        Assert.That(
            token.ValueKind,
            Is.EqualTo(JsonValueKind.String));

        Assert.That(
            string.IsNullOrWhiteSpace(token.GetString()),
            Is.False,
            "The returned access token is empty.");
    }

    private void StoreAccessToken()
    {
        _accessToken = _responseBody
            .GetProperty("accessToken")
            .GetString();
    }
}
