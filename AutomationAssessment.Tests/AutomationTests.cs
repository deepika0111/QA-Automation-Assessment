
using Microsoft.Playwright;
using NUnit.Framework;
using RestSharp;
using Allure.NUnit;
using Allure.Net.Commons;

namespace AutomationAssessment.Tests;

[AllureNUnit]
public class AutomationTests
{
    private TestData testData = null!;

    [SetUp]
    public void Setup()
    {
        testData = TestData.Load();
    }

    // UI Test: Search Blue Top and Add to Cart
    [Test]
    public async Task SearchBlueTopAndAddToCart()
    {
        var playwright = await Playwright.CreateAsync();

        var browser = await playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions { Headless = false });

        var page = await browser.NewPageAsync();

        page.SetDefaultTimeout(testData.WaitTime);

        try
        {
            // STEP 1: Validate Home Page
            await AllureApi.Step("Validate Home Page", async () =>
            {
                await page.GotoAsync(testData.BaseUrl);

                var actualTitle = await page.TitleAsync();

                Assert.That(
                    actualTitle,
                    Is.EqualTo(testData.ExpectedTitle),
                    testData.HomePageTitleMessage);

                Console.WriteLine(
                    string.Format(
                        testData.HomePageSuccessMessage,
                        actualTitle));
            });

            // STEP 2: Navigate to Products Page
            await AllureApi.Step("Navigate to Products Page", async () =>
            {
                await page.Locator(testData.ProductsPageSelector)
                    .ClickAsync();
            });

            // STEP 3: Search Blue Top and Validate Search Result
            await AllureApi.Step("Search and Validate Blue Top", async () =>
            {
                await page.Locator(testData.SearchProductSelector)
                    .FillAsync(testData.SearchKeyword);

                await page.Locator(testData.SearchButtonSelector)
                    .ClickAsync();

                await page.GetByText(
                    testData.ExpectedSearchHeading,
                    new PageGetByTextOptions { Exact = true })
                    .WaitForAsync();

                var product = page.Locator(testData.BlueTopCardSelector)
                    .Filter(new LocatorFilterOptions
                    {
                        HasText = testData.SearchKeyword
                    });

                await product.First.WaitForAsync();

                Assert.That(
                    await product.First.IsVisibleAsync(),
                    Is.True,
                    testData.SearchProductMessage);

                Console.WriteLine(
                    string.Format(
                        testData.SearchProductSuccessMessage,
                        testData.SearchKeyword));
            });

            // STEP 4: Add Blue Top to Cart
            await AllureApi.Step("Add Blue Top to Cart", async () =>
            {
                var product = page.Locator(testData.BlueTopCardSelector)
                    .Filter(new LocatorFilterOptions
                    {
                        HasText = testData.SearchKeyword
                    }).First;

                await product.HoverAsync();

                await product.Locator(testData.AddToCartSelector)
                    .First.ClickAsync();
            });

            // STEP 5: Validate Add to Cart Confirmation
            await AllureApi.Step("Validate Add to Cart Confirmation", async () =>
            {
                var dialog = page.Locator(testData.CartConfirmationSelector);

                await dialog.WaitForAsync();

                var confirmationText = await dialog.InnerTextAsync();

                Assert.That(
                    confirmationText,
                    Does.Contain(testData.CartConfirmationText),
                    testData.CartDialogMessage);

                Console.WriteLine(
                    string.Format(
                        testData.CartDialogSuccessMessage,
                        testData.CartConfirmationText));
            });

            // STEP 6: Navigate to Cart and Validate Product
            await AllureApi.Step("Validate Product in Cart", async () =>
            {
                await page.Locator(testData.ViewCartSelector)
                    .ClickAsync();

                await page.WaitForURLAsync(testData.CartPageUrl);

                var cart = page.Locator(testData.CartPageSelector);

                var cartText = await cart.InnerTextAsync();

                Assert.That(
                    cartText,
                    Does.Contain(testData.ExpectedCartProduct),
                    testData.CartProductMessage);

                Console.WriteLine(
                    string.Format(
                        testData.CartSuccessMessage,
                        testData.ExpectedCartProduct));
            });
        }
        finally
        {
            await browser.CloseAsync();
            playwright.Dispose();
        }
    }

    // API Test 1: GET Products List
    [Test]
    public async Task GetProductsListAPI()
    {
        var client = new RestClient(testData.ApiBaseUrl);

        var request = new RestRequest(
            testData.GetProductsEndpoint,
            Method.Get);

        var response = await client.ExecuteAsync(request);

        Assert.That(
            (int)response.StatusCode,
            Is.EqualTo(testData.ApiExpectedStatusCode),
            testData.GetApiFailureMessage);

        Assert.That(
            response.Content,
            Does.Contain(testData.ApiExpectedResponseCode),
            testData.GetApiFailureMessage);

        Assert.That(
            response.Content,
            Does.Contain("products"),
            testData.GetApiFailureMessage);

        Console.WriteLine(
            string.Format(
                testData.GetApiSuccessMessage,
                (int)response.StatusCode));
    }

    // API Test 2: POST Search Product
    [Test]
    public async Task SearchProductAPI()
    {
        var client = new RestClient(testData.ApiBaseUrl);

        var request = new RestRequest(
            testData.SearchProductsEndpoint,
            Method.Post);

        request.AddParameter(
            testData.ApiSearchParameter,
            testData.ApiSearchValue);

        var response = await client.ExecuteAsync(request);

        Assert.That(
            (int)response.StatusCode,
            Is.EqualTo(testData.ApiExpectedStatusCode),
            testData.PostApiFailureMessage);

        Assert.That(
            response.Content,
            Does.Contain(testData.ApiExpectedProduct),
            testData.PostApiFailureMessage);

        Console.WriteLine(
            string.Format(
                testData.PostApiSuccessMessage,
                testData.ApiExpectedProduct));
    }

    // API Test 3: Negative POST Search Product
    [Test]
    public async Task SearchProductNegativeAPI()
    {
        var client = new RestClient(testData.ApiBaseUrl);

        var request = new RestRequest(
            testData.SearchProductsEndpoint,
            Method.Post);

        // Not passing the search_product parameter

        var response = await client.ExecuteAsync(request);

        Assert.That(
            (int)response.StatusCode,
            Is.EqualTo(testData.ApiExpectedStatusCode),
            testData.NegativeApiFailureMessage);

        Assert.That(
            response.Content,
            Does.Contain(testData.NegativeExpectedResponseCode),
            testData.NegativeApiFailureMessage);

        Assert.That(
            response.Content,
            Does.Contain(testData.NegativeExpectedMessage),
            testData.NegativeApiFailureMessage);

        Console.WriteLine(testData.NegativeApiSuccessMessage);
    }
}
