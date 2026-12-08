
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;
using TfL.Api.Tests.Clients;

namespace TfL.Api.Tests.StepDefinitions;

[Binding]
public sealed class ProductSteps
{
    private readonly DummyJsonClient _client;

    private string _expectedTitle = string.Empty;
    private IAPIResponse _response = null!;
    private JsonElement _responseBody;
    private JsonElement _product;

    private JsonElement _originalProduct;
    private int _productId;
    private string _updatedTitle = string.Empty;

    public ProductSteps(DummyJsonClient client)
    {
        _client = client;
    }

    // =========================================================
    // TC05 - Verify the price of an iPhone 13 Pro
    // =========================================================

    [Given("the expected product is {string}")]
    public void GivenTheExpectedProduct(string title)
    {
        _expectedTitle = title;
    }

    [When("the product is searched by title")]
    public async Task WhenTheProductIsSearched()
    {
        _response = await _client.Request.GetAsync(
            $"/products/search?q={Uri.EscapeDataString(_expectedTitle)}");
    }

    [Then("the products response status should be {int}")]
    public void ThenTheProductsResponseStatus(int expectedStatus)
    {
        Assert.That(_response.Status, Is.EqualTo(expectedStatus));
    }

    [Then("the expected product should be returned")]
    public async Task ThenTheExpectedProductShouldBeReturned()
    {
        _responseBody = (await _response.JsonAsync())
            ?? throw new InvalidOperationException(
                "Product response contains no JSON.");

        var matchingProducts = _responseBody
            .GetProperty("products")
            .EnumerateArray()
            .Where(product => product.GetProperty("title")
                .GetString() == _expectedTitle)
            .ToArray();

        Assert.That(
            matchingProducts,
            Has.Length.EqualTo(1),
            $"Expected one exact match for '{_expectedTitle}'.");

        _product = matchingProducts[0];
    }

    [Then("the product ID should be {int}")]
    public void ThenTheProductIdShouldBe(int expectedId)
    {
        Assert.That(
            _product.GetProperty("id").GetInt32(),
            Is.EqualTo(expectedId));
    }

    [Then("the product price should be {double}")]
    public void ThenTheProductPriceShouldBe(double expectedPrice)
    {
        Assert.That(
            _product.GetProperty("price").GetDecimal(),
            Is.EqualTo((decimal)expectedPrice));
    }

    // =========================================================
    // TC06 - Retrieve the fifteenth product using pagination
    // =========================================================

    [When("products are retrieved with skip {int} and limit {int}")]
    public async Task WhenProductsAreRetrievedWithPagination(
        int skip, int limit)
    {
        _response = await _client.Request.GetAsync(
            $"/products?skip={skip}&limit={limit}");
    }

    [Then("the response should contain exactly {int} product")]
    public async Task ThenTheResponseShouldContainExactly(
        int expectedCount)
    {
        _responseBody = (await _response.JsonAsync())
            ?? throw new InvalidOperationException(
                "Paginated response contains no JSON.");

        Assert.That(
            _responseBody.GetProperty("products").GetArrayLength(),
            Is.EqualTo(expectedCount));
    }

    [Then("the pagination metadata should show skip {int} and limit {int}")]
    public void ThenPaginationMetadataShouldMatch(
        int expectedSkip, int expectedLimit)
    {
        Assert.That(
            _responseBody.GetProperty("skip").GetInt32(),
            Is.EqualTo(expectedSkip));

        Assert.That(
            _responseBody.GetProperty("limit").GetInt32(),
            Is.EqualTo(expectedLimit));
    }

    // =========================================================
    // TC07 - Update the title of an existing product
    // =========================================================

    [Given("the original product with ID {int} has been retrieved")]
    public async Task GivenTheOriginalProduct(int productId)
    {
        _productId = productId;

        var referenceResponse = await _client.Request.GetAsync(
            $"/products/{_productId}");

        Assert.That(
            referenceResponse.Status,
            Is.EqualTo(200));

        _originalProduct = (await referenceResponse.JsonAsync())
            ?? throw new InvalidOperationException(
                "Original product response contains no JSON.");

        Assert.That(
            _originalProduct.GetProperty("id").GetInt32(),
            Is.EqualTo(_productId));
    }

    [When("the product title is updated to {string}")]
    public async Task WhenTheProductTitleIsUpdated(string title)
    {
        _updatedTitle = title;

        Assert.That(
            _originalProduct.GetProperty("title").GetString(),
            Is.Not.EqualTo(_updatedTitle),
            "The requested title must differ from the original title.");

        _response = await _client.Request.PatchAsync(
            $"/products/{_productId}",
            new APIRequestContextOptions
            {
                DataObject = new
                {
                    title = _updatedTitle
                }
            });
    }

    [Then("the updated product ID should match the original product")]
    public async Task ThenTheUpdatedProductIdShouldMatch()
    {
        _responseBody = (await _response.JsonAsync())
            ?? throw new InvalidOperationException(
                "Updated product response contains no JSON.");

        Assert.That(
            _responseBody.GetProperty("id").GetInt32(),
            Is.EqualTo(_productId));
    }

    [Then("the returned product title should match the requested title")]
    public void ThenTheUpdatedTitleShouldMatch()
    {
        Assert.That(
            _responseBody.GetProperty("title").GetString(),
            Is.EqualTo(_updatedTitle));
    }

    [Then("the other relevant product attributes should remain unchanged")]
    public void ThenOtherProductAttributesShouldRemainUnchanged()
    {
        foreach (var field in new[]
        {
            "price",
            "brand",
            "category",
            "stock",
            "discountPercentage"
        })
        {
            var expected = JsonNode.Parse(
                _originalProduct.GetProperty(field).GetRawText());

            var actual = JsonNode.Parse(
                _responseBody.GetProperty(field).GetRawText());

            Assert.That(
                JsonNode.DeepEquals(expected, actual),
                Is.True,
                $"Product attribute '{field}' changed unexpectedly.");
        }
    }
}
