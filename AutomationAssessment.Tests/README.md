# QA Automation Assessment

## Project Overview

This project demonstrates UI and API test automation using C#, Playwright, NUnit, and RestSharp. It automates key user flows and validates API responses on the Automation Exercise website.

## Tech Stack

- **Programming Language:** C#
- **UI Automation:** Playwright
- **Test Framework:** NUnit
- **API Testing:** RestSharp
- **Test Reporting:** Allure Reports
- **IDE:** Visual Studio / Visual Studio Code
- **Build Tool:** .NET CLI

## Project Structure

```text
QA_Assessment/
├── AutomationAssessment.slnx
├── .gitignore
├── README.md
└── AutomationAssessment.Tests/
    ├── AutomationAssessment.Tests.csproj
    └── AutomationTests.cs
```

Generated folders such as `bin`, `obj`, and Allure reports are excluded from version control.

## Test Coverage

### UI Automation

- Verify navigation to the Products page.
- Search for a product (Blue Top).
- Add a product to the shopping cart.
- Verify that the selected product appears in the cart.

### API Automation

- Validate the GET Products List endpoint.
- Validate the POST Search Product endpoint.
- Verify API behavior for missing or invalid search input.

## Prerequisites

Install the following before running the project:

- .NET SDK compatible with the project target framework.
- Node.js and npm (for Allure CLI installation).
- Allure Commandline.
- Required browser binaries for Playwright.

## Setup Instructions

1. Clone the repository.
2. Open the solution in your preferred C# IDE.
3. Navigate to the project directory.
4. Restore dependencies:

```powershell
dotnet restore
```

5. Install the Playwright browser if required by the project:

```powershell
pwsh bin/Debug/net11.0/playwright.ps1 install
```

## Running Tests

Run all test cases from the solution root:

```powershell
dotnet test
```

## Allure Reporting

Generate the Allure report:

```powershell
allure.cmd generate "AutomationAssessment.Tests/bin/Debug/net11.0/allure-results" --clean -o "allure-report"
```

Open the report:

```powershell
allure.cmd open "allure-report"
```

## Test Execution Results

The current test suite contains **4 automated test cases** covering UI and API functionality.

All 6 test cases passed in the latest verified execution.

## Application Under Test

[Automation Exercise](https://www.automationexercise.com/)

## Author

/QA Automation Assessment Project/
