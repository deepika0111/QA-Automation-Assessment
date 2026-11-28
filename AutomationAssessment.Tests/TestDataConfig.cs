
using System.Text.Json;

namespace AutomationAssessment.Tests;

public class TestData
{
    public string BaseUrl { get; set; } = null!;
    public int WaitTime { get; set; }
    public string ExpectedTitle { get; set; } = null!;

    public string ProductsPageSelector { get; set; } = null!;
    public string SearchProductSelector { get; set; } = null!;
    public string SearchButtonSelector { get; set; } = null!;
    public string SearchKeyword { get; set; } = null!;
    public string ExpectedSearchHeading { get; set; } = null!;
    public string BlueTopCardSelector { get; set; } = null!;
    public string AddToCartSelector { get; set; } = null!;

    public string CartConfirmationSelector { get; set; } = null!;
    public string CartConfirmationText { get; set; } = null!;
    public string ViewCartSelector { get; set; } = null!;
    public string CartPageUrl { get; set; } = null!;
    public string CartPageSelector { get; set; } = null!;
    public string ExpectedCartProduct { get; set; } = null!;

    public string HomePageTitleMessage { get; set; } = null!;
    public string SearchProductMessage { get; set; } = null!;
    public string CartDialogMessage { get; set; } = null!;
    public string CartProductMessage { get; set; } = null!;

    public string HomePageSuccessMessage { get; set; } = null!;
    public string SearchProductSuccessMessage { get; set; } = null!;
    public string CartDialogSuccessMessage { get; set; } = null!;
    public string CartSuccessMessage { get; set; } = null!;

    public string ApiBaseUrl { get; set; } = null!;
    public string GetProductsEndpoint { get; set; } = null!;
    public string SearchProductsEndpoint { get; set; } = null!;
    public int ApiExpectedStatusCode { get; set; }
    public string ApiExpectedResponseCode { get; set; } = null!;
    public string ApiSearchParameter { get; set; } = null!;
    public string ApiSearchValue { get; set; } = null!;
    public string ApiExpectedProduct { get; set; } = null!;

    public string NegativeExpectedResponseCode { get; set; } = null!;
    public string NegativeExpectedMessage { get; set; } = null!;

    public string GetApiFailureMessage { get; set; } = null!;
    public string PostApiFailureMessage { get; set; } = null!;
    public string NegativeApiFailureMessage { get; set; } = null!;

    public string GetApiSuccessMessage { get; set; } = null!;
    public string PostApiSuccessMessage { get; set; } = null!;
    public string NegativeApiSuccessMessage { get; set; } = null!;

    public static TestData Load()
    {
        return JsonSerializer.Deserialize<TestData>(
            File.ReadAllText(
                Path.Combine(AppContext.BaseDirectory, "testdata.json")))!;
    }
}
