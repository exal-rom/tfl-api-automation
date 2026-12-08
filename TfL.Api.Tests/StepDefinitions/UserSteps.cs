
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;
using TfL.Api.Tests.Clients;

namespace TfL.Api.Tests.StepDefinitions;

[Binding]
public sealed class UsersSteps
{
    private readonly DummyJsonClient _client;

    private JsonElement _referenceUsers;
    private JsonElement _responseBody;
    private IAPIResponse _response = null!;
    private int[] _expectedIds = Array.Empty<int>();

    private JsonElement _newUser;

    public UsersSteps(DummyJsonClient client)
    {
        _client = client;
    }

    // =========================================================
    // TC03 - Verify users with red hair
    // =========================================================

    [Given("the complete user dataset has been retrieved")]
    public async Task GivenTheCompleteUserDataset()
    {
        var referenceResponse = await _client.Request.GetAsync(
            "/users?limit=0&select=id,hair");

        Assert.That(
            referenceResponse.Status,
            Is.EqualTo(200));

        var referenceBody = (await referenceResponse.JsonAsync())
            ?? throw new InvalidOperationException(
                "Reference response contains no JSON.");

        _referenceUsers = referenceBody.GetProperty("users");

        Assert.That(
            _referenceUsers.GetArrayLength(),
            Is.EqualTo(referenceBody.GetProperty("total").GetInt32()));

        Assert.That(
            _referenceUsers.GetArrayLength(),
            Is.GreaterThan(0));
    }

    [When("users are filtered by hair colour {string}")]
    public async Task WhenUsersAreFilteredByHairColour(string colour)
    {
        _expectedIds = _referenceUsers.EnumerateArray()
            .Where(user => user.GetProperty("hair")
                .GetProperty("color").GetString() == colour)
            .Select(user => user.GetProperty("id").GetInt32())
            .ToArray();

        Assert.That(
            _expectedIds,
            Is.Not.Empty,
            "Reference dataset contains no matching users.");

        _response = await _client.Request.GetAsync(
            $"/users/filter?key=hair.color&value={Uri.EscapeDataString(colour)}");

        _responseBody = (await _response.JsonAsync())
            ?? throw new InvalidOperationException(
                "Filtered response contains no JSON.");
    }

    [Then("the users response status should be {int}")]
    public void ThenTheUsersResponseStatus(int expectedStatus)
    {
        Assert.That(
            _response.Status,
            Is.EqualTo(expectedStatus));
    }

    [Then("the returned user count should match the reference dataset")]
    public void ThenTheUserCountShouldMatch()
    {
        Assert.That(
            _responseBody.GetProperty("total").GetInt32(),
            Is.EqualTo(_expectedIds.Length));

        Assert.That(
            _responseBody.GetProperty("users").GetArrayLength(),
            Is.EqualTo(_expectedIds.Length));

        TestContext.Out.WriteLine(
            $"Expected matching users: {_expectedIds.Length}");
    }

    [Then("every returned user should have hair colour {string}")]
    public void ThenEveryUserShouldHaveHairColour(string colour)
    {
        foreach (var user in
            _responseBody.GetProperty("users").EnumerateArray())
        {
            Assert.That(
                user.GetProperty("hair")
                    .GetProperty("color").GetString(),
                Is.EqualTo(colour));
        }
    }

    [Then("the returned user IDs should match the reference dataset")]
    public void ThenTheUserIdsShouldMatch()
    {
        var actualIds = _responseBody.GetProperty("users")
            .EnumerateArray()
            .Select(user => user.GetProperty("id").GetInt32())
            .ToArray();

        Assert.That(
            actualIds,
            Is.EquivalentTo(_expectedIds));
    }

    // =========================================================
    // TC04 - Add a new user with complete personal and
    //        address details
    // =========================================================

    [Given("a new user with complete personal and address details")]
    public void GivenANewUser()
    {
        _newUser = JsonSerializer.SerializeToElement(new
        {
            firstName = "James",
            lastName = "Wilson",
            age = 35,
            gender = "male",
            hair = new
            {
                color = "Brown",
                type = "Straight"
            },
            address = new
            {
                address = "10 Downing Street",
                city = "London",
                state = "Greater London",
                stateCode = "LND",
                postalCode = "SW1A 2AA",
                coordinates = new
                {
                    lat = 51.5034,
                    lng = -0.1276
                },
                country = "United Kingdom"
            }
        });
    }

    [When("the new user creation request is submitted")]
    public async Task WhenTheNewUserIsSubmitted()
    {
        _response = await _client.Request.PostAsync(
            "/users/add",
            new APIRequestContextOptions
            {
                DataObject = _newUser
            });

        _responseBody = (await _response.JsonAsync())
            ?? throw new InvalidOperationException(
                "User creation response contains no JSON.");
    }

    [Then("a new user ID should be returned")]
    public void ThenANewUserIdShouldBeReturned()
    {
        Assert.That(
            _responseBody.GetProperty("id").GetInt32(),
            Is.GreaterThan(0));
    }

    [Then("the returned personal details should match the request")]
    public void ThenPersonalDetailsShouldMatch()
    {
        foreach (var field in new[]
        {
            "firstName",
            "lastName",
            "age",
            "gender"
        })
        {
            AssertFieldMatches(field);
        }
    }

    [Then("the returned hair details should match the request")]
    public void ThenHairDetailsShouldMatch()
    {
        AssertFieldMatches("hair");
    }

    [Then("the returned full address should match the request")]
    public void ThenFullAddressShouldMatch()
    {
        AssertFieldMatches("address");
    }

    // =========================================================
    // Reusable verification helper
    // =========================================================

    private void AssertFieldMatches(string field)
    {
        var expected = JsonNode.Parse(
            _newUser.GetProperty(field).GetRawText());

        var actual = JsonNode.Parse(
            _responseBody.GetProperty(field).GetRawText());

        Assert.That(
            JsonNode.DeepEquals(expected, actual),
            Is.True,
            $"Returned field '{field}' does not match the request.");
    }
}
