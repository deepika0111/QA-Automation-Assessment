
namespace AutomationAssessment.Tests;

public class TestDataConfig
{
    public string BaseUrl { get; set; } = string.Empty;
    public int WaitTime { get; set; }
    public string ExpectedTitle { get; set; } = string.Empty;

    public string ProductsPagePath { get; set; } = string.Empty;
    public string CartPagePath { get; set; } = string.Empty;

    public string SearchKeyword { get; set; } = string.Empty;
    public string[] ProductsToAdd { get; set; } = Array.Empty<string>();

    public string SearchProductSelector { get; set; } = string.Empty;
    public string SearchButtonSelector { get; set; } = string.Empty;
    public string ProductInfoSelector { get; set; } = string.Empty;
    public string AddToCartSelector { get; set; } = string.Empty;
    public string CartInfoSelector { get; set; } = string.Empty;

    public string ExpectedSearchHeading { get; set; } = string.Empty;
    public string ExpectedCartText { get; set; } = string.Empty;

    public string ApiBaseUrl { get; set; } = string.Empty;
    public string ProductsListEndpoint { get; set; } = string.Empty;
    public string SearchProductEndpoint { get; set; } = string.Empty;

    public int ApiExpectedStatusCode { get; set; }
    public int ApiNegativeExpectedStatusCode { get; set; }

    public string ApiProductsExpectedText { get; set; } = string.Empty;
    public string ApiSearchExpectedText { get; set; } = string.Empty;
    public string ApiNegativeExpectedMessage { get; set; } = string.Empty;

    public string ApiSearchParameterName { get; set; } = string.Empty;
    public string ApiSearchParameterValue { get; set; } = string.Empty;
}
