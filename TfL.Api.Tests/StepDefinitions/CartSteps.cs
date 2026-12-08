
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;
using TfL.Api.Tests.Clients;

namespace TfL.Api.Tests.StepDefinitions;

[Binding]
public sealed class CartSteps
{
    private readonly DummyJsonClient _client;

    private IAPIResponse _response = null!;
    private JsonElement _responseBody;
    private JsonElement _originalCart;

    private int _cartId;
    private const int UserId = 1;

    private readonly Dictionary<int, int> _selectedProducts = new();

    private readonly Dictionary<int, JsonElement> _catalogue = new();

    private decimal _expectedTotal;
    private decimal _expectedDiscountedTotal;
    private decimal _expectedCombinedPercentage;

    private DateTimeOffset _deletionRequestedAt;

    public CartSteps(DummyJsonClient client)
    {
        _client = client;
    }

    // =========================================================
    // TC08 - Create cart and validate discount percentages
    // =========================================================

    [Given("five distinct products have been selected for a cart")]
    public void GivenFiveProductsHaveBeenSelected()
    {
        _selectedProducts.Add(15, 1);
        _selectedProducts.Add(121, 1);
        _selectedProducts.Add(123, 1);
        _selectedProducts.Add(144, 1);
        _selectedProducts.Add(98, 1);

        Assert.That(_selectedProducts.Count, Is.EqualTo(5));
    }

    [Given("their original catalogue prices and discounts have been retrieved")]
    public async Task GivenCatalogueDetailsHaveBeenRetrieved()
    {
        foreach (var product in _selectedProducts)
        {
            var referenceResponse = await _client.Request.GetAsync(
                $"/products/{product.Key}");

            Assert.That(
                referenceResponse.Status,
                Is.EqualTo(200),
                $"Could not retrieve product {product.Key}.");

            var catalogueProduct = (await referenceResponse.JsonAsync())
                ?? throw new InvalidOperationException(
                    "Catalogue response contains no JSON.");

            Assert.That(
                catalogueProduct.GetProperty("id").GetInt32(),
                Is.EqualTo(product.Key));

            _catalogue.Add(product.Key, catalogueProduct);

            decimal price = catalogueProduct
                .GetProperty("price").GetDecimal();

            decimal discount = catalogueProduct
                .GetProperty("discountPercentage").GetDecimal();

            decimal lineTotal = price * product.Value;

            decimal discountedPrice = Math.Round(
                lineTotal * (1m - discount / 100m),
                0,
                MidpointRounding.AwayFromZero);

            _expectedTotal += lineTotal;
            _expectedDiscountedTotal += discountedPrice;
            _expectedCombinedPercentage += discount;
        }
    }

    [When("the cart creation request is submitted")]
    public async Task WhenTheCartIsCreated()
    {
        _response = await _client.Request.PostAsync(
            "/carts/add",
            new APIRequestContextOptions
            {
                DataObject = new
                {
                    userId = UserId,
                    products = _selectedProducts.Select(product => new
                    {
                        id = product.Key,
                        quantity = product.Value
                    }).ToArray()
                }
            });
    }

    [Then("the carts response status should be {int}")]
    public async Task ThenTheCartsResponseStatus(int expectedStatus)
    {
        Assert.That(
            _response.Status,
            Is.EqualTo(expectedStatus));

        _responseBody = (await _response.JsonAsync())
            ?? throw new InvalidOperationException(
                "Cart response contains no JSON.");
    }

    [Then("a new cart ID should be returned")]
    public void ThenANewCartIdShouldBeReturned()
    {
        Assert.That(
            _responseBody.GetProperty("id").GetInt32(),
            Is.GreaterThan(0));
    }

    [Then("the returned cart contents should match the request")]
    public void ThenTheCartContentsShouldMatch()
    {
        var products = _responseBody.GetProperty("products");

        Assert.That(
            _responseBody.GetProperty("userId").GetInt32(),
            Is.EqualTo(UserId));

        Assert.That(
            products.GetArrayLength(),
            Is.EqualTo(_selectedProducts.Count));

        Assert.That(
            _responseBody.GetProperty("totalProducts").GetInt32(),
            Is.EqualTo(_selectedProducts.Count));

        Assert.That(
            _responseBody.GetProperty("totalQuantity").GetInt32(),
            Is.EqualTo(_selectedProducts.Values.Sum()));

        var actualIds = products.EnumerateArray()
            .Select(product => product.GetProperty("id").GetInt32())
            .ToArray();

        Assert.That(
            actualIds,
            Is.EquivalentTo(_selectedProducts.Keys));

        foreach (var product in products.EnumerateArray())
        {
            int id = product.GetProperty("id").GetInt32();

            Assert.That(
                product.GetProperty("quantity").GetInt32(),
                Is.EqualTo(_selectedProducts[id]));
        }
    }

    [Then("the returned product prices and discounts should match the catalogue")]
    public void ThenProductPricesAndDiscountsShouldMatch()
    {
        foreach (var product in
            _responseBody.GetProperty("products").EnumerateArray())
        {
            int id = product.GetProperty("id").GetInt32();

            var original = _catalogue[id];

            foreach (var field in new[]
            {
                "title",
                "price",
                "discountPercentage"
            })
            {
                AssertJsonFieldMatches(original, product, field);
            }
        }
    }

    [Then("the individual product totals and discounted prices should be correct")]
    public void ThenIndividualProductCalculationsShouldBeCorrect()
    {
        foreach (var product in
            _responseBody.GetProperty("products").EnumerateArray())
        {
            int id = product.GetProperty("id").GetInt32();

            var original = _catalogue[id];

            decimal price = original
                .GetProperty("price").GetDecimal();

            decimal discount = original
                .GetProperty("discountPercentage").GetDecimal();

            int quantity = _selectedProducts[id];

            decimal expectedLineTotal = price * quantity;

            decimal expectedDiscountedPrice = Math.Round(
                expectedLineTotal * (1m - discount / 100m),
                0,
                MidpointRounding.AwayFromZero);

            Assert.That(
                product.GetProperty("total").GetDecimal(),
                Is.EqualTo(expectedLineTotal).Within(0.001m),
                $"Incorrect line total for product {id}.");

            Assert.That(
                product.GetProperty("discountedPrice").GetDecimal(),
                Is.EqualTo(expectedDiscountedPrice).Within(0.001m),
                $"Incorrect discounted price for product {id}.");
        }
    }

    [Then("the aggregate cart totals should be correct")]
    public void ThenAggregateCartTotalsShouldBeCorrect()
    {
        Assert.That(
            _responseBody.GetProperty("total").GetDecimal(),
            Is.EqualTo(_expectedTotal).Within(0.001m));

        Assert.That(
            _responseBody.GetProperty("discountedTotal").GetDecimal(),
            Is.EqualTo(_expectedDiscountedTotal).Within(0.001m));

        TestContext.Out.WriteLine(
            $"Original cart total: {_expectedTotal:F2}");

        TestContext.Out.WriteLine(
            $"Discounted cart total: {_expectedDiscountedTotal:F2}");
    }

    [Then("the combined product discount percentages should be correct")]
    public void ThenCombinedDiscountPercentagesShouldBeCorrect()
    {
        decimal actualCombinedPercentage = _responseBody
            .GetProperty("products")
            .EnumerateArray()
            .Sum(product => product
                .GetProperty("discountPercentage").GetDecimal());

        Assert.That(
            actualCombinedPercentage,
            Is.EqualTo(_expectedCombinedPercentage).Within(0.001m));

        TestContext.Out.WriteLine(
            $"Combined product discounts: {actualCombinedPercentage:F2}%");
    }

    [Then("the effective cart discount percentage should be correct")]
    public void ThenEffectiveDiscountPercentageShouldBeCorrect()
    {
        decimal actualTotal = _responseBody
            .GetProperty("total").GetDecimal();

        decimal actualDiscountedTotal = _responseBody
            .GetProperty("discountedTotal").GetDecimal();

        Assert.That(actualTotal, Is.GreaterThan(0m));
        Assert.That(_expectedTotal, Is.GreaterThan(0m));

        decimal actualPercentage =
            (actualTotal - actualDiscountedTotal)
            / actualTotal * 100m;

        decimal expectedPercentage =
            (_expectedTotal - _expectedDiscountedTotal)
            / _expectedTotal * 100m;

        Assert.That(
            actualPercentage,
            Is.EqualTo(expectedPercentage).Within(0.001m));

        TestContext.Out.WriteLine(
            $"Effective cart discount: {actualPercentage:F2}%");
    }

    // =========================================================
    // TC09 - Delete an existing cart
    // =========================================================

    [Given("the original cart with ID {int} has been retrieved")]
    public async Task GivenTheOriginalCart(int cartId)
    {
        _cartId = cartId;

        var referenceResponse = await _client.Request.GetAsync(
            $"/carts/{_cartId}");

        Assert.That(
            referenceResponse.Status,
            Is.EqualTo(200));

        _originalCart = (await referenceResponse.JsonAsync())
            ?? throw new InvalidOperationException(
                "Original cart response contains no JSON.");

        Assert.That(
            _originalCart.GetProperty("id").GetInt32(),
            Is.EqualTo(_cartId));
    }

    [When("the cart deletion request is submitted")]
    public async Task WhenTheCartIsDeleted()
    {
        _deletionRequestedAt = DateTimeOffset.UtcNow;

        _response = await _client.Request.DeleteAsync(
            $"/carts/{_cartId}");
    }

    [Then("the deleted cart ID should match the original cart")]
    public void ThenDeletedCartIdShouldMatch()
    {
        Assert.That(
            _responseBody.GetProperty("id").GetInt32(),
            Is.EqualTo(_cartId));
    }

    [Then("the cart should be marked as deleted")]
    public void ThenTheCartShouldBeMarkedAsDeleted()
    {
        Assert.That(
            _responseBody.GetProperty("isDeleted").GetBoolean(),
            Is.True);
    }

    [Then("a valid deletion timestamp should be returned")]
    public void ThenAValidDeletionTimestampShouldBeReturned()
    {
        string? deletedOn = _responseBody
            .GetProperty("deletedOn").GetString();

        Assert.That(
            DateTimeOffset.TryParse(deletedOn, out var timestamp),
            Is.True,
            "Deletion timestamp is missing or invalid.");

        Assert.That(
            timestamp,
            Is.InRange(
                _deletionRequestedAt.AddMinutes(-2),
                DateTimeOffset.UtcNow.AddMinutes(2)),
            "Deletion timestamp is outside the expected time window.");
    }

    [Then("the original cart contents and totals should remain unchanged")]
    public void ThenOriginalCartContentsShouldRemainUnchanged()
    {
        foreach (var field in new[]
        {
            "userId",
            "total",
            "discountedTotal",
            "totalProducts",
            "totalQuantity"
        })
        {
            AssertJsonFieldMatches(
                _originalCart,
                _responseBody,
                field);
        }

        var originalProducts = _originalCart
            .GetProperty("products")
            .EnumerateArray()
            .ToDictionary(product =>
                product.GetProperty("id").GetInt32());

        var deletedProducts = _responseBody
            .GetProperty("products")
            .EnumerateArray()
            .ToDictionary(product =>
                product.GetProperty("id").GetInt32());

        Assert.That(
            deletedProducts.Keys,
            Is.EquivalentTo(originalProducts.Keys));

        foreach (var product in originalProducts)
        {
            var expected = JsonNode.Parse(
                product.Value.GetRawText());

            var actual = JsonNode.Parse(
                deletedProducts[product.Key].GetRawText());

            Assert.That(
                JsonNode.DeepEquals(expected, actual),
                Is.True,
                $"Cart product {product.Key} changed during deletion.");
        }
    }

    // =========================================================
    // Reusable verification helper
    // =========================================================

    private static void AssertJsonFieldMatches(
        JsonElement expectedObject,
        JsonElement actualObject,
        string field)
    {
        var expected = JsonNode.Parse(
            expectedObject.GetProperty(field).GetRawText());

        var actual = JsonNode.Parse(
            actualObject.GetProperty(field).GetRawText());

        Assert.That(
            JsonNode.DeepEquals(expected, actual),
            Is.True,
            $"Field '{field}' does not match the reference value.");
    }
}