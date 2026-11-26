using Microsoft.Playwright;
using NUnit.Framework;
using RestSharp;
using System.Text.Json;
using Allure.NUnit;
using Allure.Net.Commons;

namespace AutomationAssessment.Tests;

[AllureNUnit]
public class AutomationTests{
    [Test]
    public async Task OpenHomePage()
    {
        using var playwright = await Playwright.CreateAsync();

        var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false
        });

        var page = await browser.NewPageAsync();

        await page.GotoAsync("https://www.automationexercise.com/");

        await page.WaitForTimeoutAsync(5000);

        var pageTitle = await page.TitleAsync();

        Assert.That(pageTitle, Does.Contain("Automation Exercise"));

        await browser.CloseAsync();
    }

    [Test]
    public async Task SearchForBlueTop()
    {
        using var playwright = await Playwright.CreateAsync();

        var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false
        });

        var page = await browser.NewPageAsync();

        await page.GotoAsync("https://www.automationexercise.com/");

        await page.WaitForTimeoutAsync(5000);

        await page.Locator("a[href='/products']").ClickAsync();

        await page.Locator("#search_product").FillAsync("Blue Top");

        await page.Locator("#submit_search").ClickAsync();

        await page.GetByText("Searched Products").WaitForAsync();

        var searchResult = await page.Locator(".productinfo p")
            .AllTextContentsAsync();

        Assert.That(searchResult, Does.Contain("Blue Top"));

        await browser.CloseAsync();
    }
   
[Test]
public async Task AddBlueTopToCart()
{
    using var playwright = await Playwright.CreateAsync();

    var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
    {
        Headless = false
    });

    var page = await browser.NewPageAsync();

    await AllureApi.Step("Open Automation Exercise website", async () =>
    {
        await page.GotoAsync("https://www.automationexercise.com/");
        await page.WaitForTimeoutAsync(5000);
    });

    await AllureApi.Step("Navigate to Products page", async () =>
    {
        await page.Locator("a[href='/products']").ClickAsync();
    });

    await AllureApi.Step("Search for Blue Top", async () =>
    {
        await page.Locator("#search_product").FillAsync("Blue Top");
        await page.Locator("#submit_search").ClickAsync();
        await page.GetByText("Searched Products").WaitForAsync();
    });

    await AllureApi.Step("Add Blue Top to cart", async () =>
    {
        await page.Locator(".productinfo:has-text('Blue Top') a.add-to-cart")
            .ClickAsync();
        await page.GetByText("View Cart").WaitForAsync();
    });

    await AllureApi.Step("Open cart", async () =>
    {
        await page.GetByText("View Cart").ClickAsync();
        await page.WaitForURLAsync("**/view_cart");
    });

    await AllureApi.Step("Verify Blue Top is present in cart", async () =>
    {
        var cart = page.Locator("#cart_info");
        await cart.WaitForAsync();

        var cartText = await cart.InnerTextAsync();

        Console.WriteLine("Cart contents: " + cartText);

        Assert.That(cartText, Does.Contain("Blue Top"));
    });

    await browser.CloseAsync();
}

[Test]
public async Task GetProductsListAPI()
{
    var client = new RestClient("https://www.automationexercise.com");

    var request = new RestRequest("/api/productsList", Method.Get);

    var response = await client.ExecuteAsync(request);

    Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

    Assert.That(response.Content, Does.Contain("products"));
}
[Test]
public async Task SearchProductAPI()
{
    var client = new RestClient("https://www.automationexercise.com");

    var request = new RestRequest("/api/searchProduct", Method.Post);

    request.AddParameter("search_product", "Blue Top");

    var response = await client.ExecuteAsync(request);

    Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

    Assert.That(response.Content, Does.Contain("Blue Top"));
}
[Test]
public async Task SearchProductAPINegative()
{
    var client = new RestClient("https://www.automationexercise.com");

    var request = new RestRequest("/api/searchProduct", Method.Post);

    var response = await client.ExecuteAsync(request);

    var jsonResponse = JsonDocument.Parse(response.Content!);

    var responseCode = jsonResponse.RootElement
        .GetProperty("responseCode")
        .GetInt32();

    var message = jsonResponse.RootElement
        .GetProperty("message")
        .GetString();

    Assert.That(responseCode, Is.EqualTo(400));

    Assert.That(message, Does.Contain("search_product parameter is missing"));
}
}