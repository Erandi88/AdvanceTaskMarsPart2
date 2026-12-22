using System;
using System.IO;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Mars.Part2.Tests.Context;
using Mars.Part2.Tests.Helpers;
using Mars.Part2.Tests.Pages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;

namespace Mars.Part2.Tests.Hooks;

[Binding]
public sealed class BrowserHooks
{
    private static ExtentReports _report = null!;

    private readonly ScenarioContext _scenario;
    private readonly TestDataContext _testData;

    private ExtentTest _scenarioReport = null!;
    private IWebDriver? _driver;

    internal const string ListingCleanupKey = "ManageListingsCleanup";

    public BrowserHooks(ScenarioContext scenario, TestDataContext testData)
    {
        _scenario = scenario;
        _testData = testData;
    }

    [BeforeTestRun]
    public static void StartReport()
    {
        var path = Path.Combine(
            AppContext.BaseDirectory, "MarsPart2Report.html");

        _report = new ExtentReports();
        _report.AttachReporter(new ExtentSparkReporter(path));
    }

    [BeforeScenario]
    public void OpenBrowser()
    {
        _scenarioReport = _report.CreateTest(_scenario.ScenarioInfo.Title);

        var driver = CommonDriver.CreateChromeDriver();
        _driver = driver;

        _scenario.Set<IWebDriver>(driver);
        driver.Navigate().GoToUrl("http://localhost:5003/Home");
    }

    [AfterScenario]
    public void AfterScenario()
    {
        var driver = _driver;
        var scenarioError = _scenario.TestError;

        try
        {
            if (scenarioError is not null)
            {
                _scenarioReport.Fail(scenarioError.ToString());
                CaptureFailureScreenshot(driver);
            }

            if (driver is not null)
            {
                if (_scenario.ContainsKey(ListingCleanupKey))
                {
                    var cleanupListings = _scenario.Get<Action>(ListingCleanupKey);
                    cleanupListings();
                }
                if (_testData.CreatedEducations.Count > 0)
                    CleanupEducation(new EducationPage(driver), driver);

                if (_testData.CreatedCertifications.Count > 0)
                    CleanupCertifications(driver);

                if (_testData.OriginalDescription is string original)
                {
                    new DescriptionPage(driver).SaveDescription(original);
                }
            }
        }
        catch (Exception error)
        {
            _scenarioReport.Fail($"TearDown failed: {error.Message}");
            throw;
        }
        finally
        {
            driver?.Dispose();
        }

        if (scenarioError is null)
            _scenarioReport.Pass("Scenario checks and cleanup completed.");
    }

    [AfterTestRun]
    public static void SaveReport()
    {
        _report.Flush();
    }

    private void CaptureFailureScreenshot(IWebDriver? driver)
    {
        if (driver is not ITakesScreenshot screenshotDriver)
            return;

        try
        {
            var screenshot = screenshotDriver.GetScreenshot();

            _scenarioReport.AddScreenCaptureFromBase64String(
                screenshot.AsBase64EncodedString, "Before cleanup");
        }
        catch (WebDriverException screenshotError)
        {
            _scenarioReport.Warning(
                $"Screenshot unavailable: {screenshotError.Message}");
        }
    }

    private void CleanupEducation(EducationPage educationPage, IWebDriver driver)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

        foreach (var education in _testData.CreatedEducations.ToArray())
        {
            int matches = educationPage.CountMatchingRecords(education);

            if (matches > 1)
            {
                throw new InvalidOperationException(
                    $"Cleanup found {matches} matching rows for " +
                    $"'{education.University}'. No row was deleted.");
            }

            if (matches == 1)
            {
                educationPage.DeleteEducation(
                    country: education.Country,
                    university: education.University,
                    title: education.Title,
                    degree: education.Degree,
                    graduationYear: education.GraduationYear);

                wait.Message =
                    $"Cleanup could not remove '{education.University}'.";

                wait.Until(_ =>
                    educationPage.CountMatchingRecords(education) == 0);
            }

            _testData.CreatedEducations.Remove(education);
        }
    }

    private void CleanupCertifications(IWebDriver driver)
    {
        var page = new CertificationPage(driver);
        page.OpenCertificationsTab();

        foreach (var certification in _testData.CreatedCertifications.ToArray())
        {
            page.DeleteCertificationIfExists(certification);
            _testData.CreatedCertifications.Remove(certification);
        }
    }
}