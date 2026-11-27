
using System.Text.Json;

namespace AutomationAssessment.Tests;

public static class TestDataReader
{
    public static TestDataConfig LoadTestData()
    {
        var filePath = Path.Combine(
            AppContext.BaseDirectory,
            "testdata.json");

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                "Test data file was not found.",
                filePath);
        }

        var jsonData = File.ReadAllText(filePath);

        var testData = JsonSerializer.Deserialize<TestDataConfig>(
            jsonData,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return testData ?? throw new InvalidOperationException(
            "Unable to deserialize testdata.json");
    }
}
