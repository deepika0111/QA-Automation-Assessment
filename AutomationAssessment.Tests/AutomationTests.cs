
using Microsoft.Playwright;
using NUnit.Framework;
using RestSharp;
using System.Text.Json;
using Allure.NUnit;
using Allure.Net.Commons;

namespace AutomationAssessment.Tests;

[AllureNUnit]
public class AutomationTests
{
    private TestDataConfig _testData = null!;

    [SetUp]
    public void Setup()
    {
        _testData = TestDataReader.LoadTestData();
    }

    // ==================================================
    // UI TEST 1 - OPEN HOME PAGE
    // ==================================================

    [Test]
    public async Task OpenHomePage()
    {
        using var playwright = await Playwright.CreateAsync();

        var browser = await playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions
            {
                Headless = false
            });

        try
        {
            var page = await browser.NewPageAsync();

            page.SetDefaultTimeout(_testData.WaitTime);
            page.SetDefaultNavigationTimeout(_testData.WaitTime);

            await AllureApi.Step("Open home page", async () =>
            {
                await page.GotoAsync(
                    _testData.BaseUrl,
                    new PageGotoOptions
                    {
                        WaitUntil = WaitUntilState.DOMContentLoaded,
                        Timeout = _testData.WaitTime
                    });
            });

            await AllureApi.Step("Validate page title", async () =>
            {
                var pageTitle = await page.TitleAsync();

                Assert.That(
                    pageTitle,
                    Does.Contain(_testData.ExpectedTitle));
            });
        }
        finally
        {
            await browser.CloseAsync();
        }
    }

    // ==================================================
    // UI TEST 2 - SEARCH FOR BLUE TOP
    // ==================================================

    [Test]
    public async Task SearchForBlueTop()
    {
        using var playwright = await Playwright.CreateAsync();

        var browser = await playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions
            {
                Headless = false
            });

        try
        {
            var page = await browser.NewPageAsync();

            page.SetDefaultTimeout(_testData.WaitTime);
            page.SetDefaultNavigationTimeout(_testData.WaitTime);

            await AllureApi.Step("Open home page", async () =>
            {
                await page.GotoAsync(
                    _testData.BaseUrl,
                    new PageGotoOptions
                    {
                        WaitUntil = WaitUntilState.DOMContentLoaded,
                        Timeout = _testData.WaitTime
                    });
            });

            await AllureApi.Step("Navigate to products page", async () =>
            {
                await page.Locator(
                    $"a[href='{_testData.ProductsPagePath}']")
                    .ClickAsync();
            });

            await AllureApi.Step("Search for Blue Top", async () =>
            {
                await page.Locator(
                    _testData.SearchProductSelector)
                    .FillAsync(_testData.SearchKeyword);

                await page.Locator(
                    _testData.SearchButtonSelector)
                    .ClickAsync();

                await page.GetByText(
                    _testData.ExpectedSearchHeading)
                    .WaitForAsync();
            });

            await AllureApi.Step("Validate search results", async () =>
            {
                var searchResults = await page.Locator(
                    _testData.ProductInfoSelector)
                    .AllTextContentsAsync();

                Console.WriteLine("Search results:");

                foreach (var result in searchResults)
                {
                    Console.WriteLine(result);
                }

                Assert.That(
                    searchResults,
                    Does.Contain(_testData.ExpectedCartText));
            });
        }
        finally
        {
            await browser.CloseAsync();
        }
    }

    // ==================================================
    // UI TEST 3 - SEARCH BLUE TOP AND ADD TO CART
    // ==================================================

    [Test]
    public async Task AddBlueTopToCart()
    {
        using var playwright = await Playwright.CreateAsync();

        var browser = await playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions
            {
                Headless = false
            });

        try
        {
            var page = await browser.NewPageAsync();

            page.SetDefaultTimeout(_testData.WaitTime);
            page.SetDefaultNavigationTimeout(_testData.WaitTime);

            await AllureApi.Step("Open home page", async () =>
            {
                await page.GotoAsync(
                    _testData.BaseUrl,
                    new PageGotoOptions
                    {
                        WaitUntil = WaitUntilState.DOMContentLoaded,
                        Timeout = _testData.WaitTime
                    });
            });

            await AllureApi.Step("Navigate to products page", async () =>
            {
                await page.Locator(
                    $"a[href='{_testData.ProductsPagePath}']")
                    .ClickAsync();
            });

            await AllureApi.Step("Search for Blue Top", async () =>
            {
                await page.Locator(
                    _testData.SearchProductSelector)
                    .FillAsync(_testData.SearchKeyword);

                await page.Locator(
                    _testData.SearchButtonSelector)
                    .ClickAsync();

                await page.GetByText(
                    _testData.ExpectedSearchHeading)
                    .WaitForAsync();
            });

            await AllureApi.Step("Find Blue Top and add to cart", async () =>
            {
                var productCards = page.Locator(".productinfo");

                var productCount = await productCards.CountAsync();

                bool productFound = false;

                for (int i = 0; i < productCount; i++)
                {
                    var productCard = productCards.Nth(i);

                    var productName = await productCard
                        .Locator("p")
                        .InnerTextAsync();

                    productName = productName.Trim();

                    Console.WriteLine(
                        $"Checking product: {productName}");

                    if (productName.Equals(
                        _testData.SearchKeyword,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine(
                            $"Exact product found: {productName}");

                        await productCard
                            .Locator(_testData.AddToCartSelector)
                            .ClickAsync();

                        await page.GetByText("View Cart")
                            .WaitForAsync();

                        productFound = true;

                        break;
                    }
                }

                Assert.That(
                    productFound,
                    Is.True,
                    $"Product '{_testData.SearchKeyword}' was not found.");
            });

            await AllureApi.Step("Open cart", async () =>
            {
                await page.GetByText("View Cart")
                    .ClickAsync();

                await page.WaitForURLAsync(
                    $"**{_testData.CartPagePath}");
            });

            await AllureApi.Step("Verify Blue Top in cart", async () =>
            {
                var cart = page.Locator(
                    _testData.CartInfoSelector);

                await cart.WaitForAsync();

                var cartText = await cart.InnerTextAsync();

                Console.WriteLine(
                    "Cart contents: " + cartText);

                Assert.That(
                    cartText,
                    Does.Contain(_testData.ExpectedCartText));
            });
        }
        finally
        {
            await browser.CloseAsync();
        }
    }

    // ==================================================
    // API TEST 1 - GET PRODUCTS LIST
    // ==================================================

    [Test]
    public async Task GetProductsListAPI()
    {
        var client = new RestClient(_testData.ApiBaseUrl);

        var request = new RestRequest(
            _testData.ProductsListEndpoint,
            Method.Get);

        var response = await client.ExecuteAsync(request);

        Assert.That(
            (int)response.StatusCode,
            Is.EqualTo(_testData.ApiExpectedStatusCode));

        Assert.That(
            response.Content,
            Does.Contain(_testData.ApiProductsExpectedText));
    }

    // ==================================================
    // API TEST 2 - SEARCH PRODUCT
    // ==================================================

    [Test]
    public async Task SearchProductAPI()
    {
        var client = new RestClient(_testData.ApiBaseUrl);

        var request = new RestRequest(
            _testData.SearchProductEndpoint,
            Method.Post);

        request.AddParameter(
            _testData.ApiSearchParameterName,
            _testData.ApiSearchParameterValue);

        var response = await client.ExecuteAsync(request);

        Assert.That(
            (int)response.StatusCode,
            Is.EqualTo(_testData.ApiExpectedStatusCode));

        Assert.That(
            response.Content,
            Does.Contain(_testData.ApiSearchExpectedText));
    }

    // ==================================================
    // API TEST 3 - NEGATIVE SEARCH
    // ==================================================

    [Test]
    public async Task SearchProductAPINegative()
    {
        var client = new RestClient(_testData.ApiBaseUrl);

        var request = new RestRequest(
            _testData.SearchProductEndpoint,
            Method.Post);

        // Intentionally do not add the search parameter

        var response = await client.ExecuteAsync(request);

        // Validate HTTP status code
        Assert.That(
            (int)response.StatusCode,
            Is.EqualTo(_testData.ApiExpectedStatusCode));

        Assert.That(
            response.Content,
            Is.Not.Null.And.Not.Empty);

        var jsonResponse = JsonDocument.Parse(
            response.Content!);

        var responseCode = jsonResponse.RootElement
            .GetProperty("responseCode")
            .GetInt32();

        var message = jsonResponse.RootElement
            .GetProperty("message")
            .GetString();

        // Validate API response code
        Assert.That(
            responseCode,
            Is.EqualTo(_testData.ApiNegativeExpectedStatusCode));

        // Validate API error message
        Assert.That(
            message,
            Does.Contain(_testData.ApiNegativeExpectedMessage));
    }
}
