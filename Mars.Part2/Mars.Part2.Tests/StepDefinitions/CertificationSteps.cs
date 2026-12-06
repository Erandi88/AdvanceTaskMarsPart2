using Mars.Part2.Tests.Context;
using Mars.Part2.Tests.Helpers;
using Mars.Part2.Tests.Models;
using Mars.Part2.Tests.Pages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;

namespace Mars.Part2.Tests.StepDefinitions;

[Binding]
public class CertificationSteps
{
    private readonly CertificationPage _certificationPage;
    private readonly IWebDriver _driver;

    private CertificationData? _submittedCertification;
    private readonly TestDataContext _testData;

    public CertificationSteps(ScenarioContext scenario, TestDataContext testData)
    {
        _driver = scenario.Get<IWebDriver>();
        _certificationPage = new CertificationPage(_driver);
        _testData = testData;
    }

    [Given("I am on the Certifications tab")]
    public void GivenIAmOnTheCertificationsTab()
    {
        _certificationPage.OpenCertificationsTab();
    }

    //Add valid certificate 

    [Given("no certification record matches the details in {string}")]
    public void GivenNoCertificationRecordMatchesTheDetailsIn(string fileName)
    {
        var filePath = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Certification", fileName);

        var expected = JsonReader.Read<CertificationData>(filePath);

        _certificationPage.DeleteCertificationIfExists(expected);

        Assert.That(_certificationPage.CountMatchingRecords(expected), Is.Zero,
            $"The leftover certification '{expected.Certificate}' should be removed.");

        
    }

    [When("I add a certification record using {string}")]
    public void WhenIAddACertificationRecordUsing(string fileName)
    {
        var filePath = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Certification", fileName);

        var certification = JsonReader.Read<CertificationData>(filePath);

        _submittedCertification = certification;
        _testData.CreatedCertifications.Add(certification);
        _certificationPage.SubmitCertification(certification);
    }

    [When("I refresh the profile and reopen the Certifications tab")]
    public void WhenIRefreshTheProfileAndReopenTheCertificationsTab()
    {
        _driver.Navigate().Refresh();
        _certificationPage.OpenCertificationsTab();
    }

    [Then("exactly one certification record should match the submitted details")]
    public void ThenExactlyOneCertificationRecordShouldMatchTheSubmittedDetails()
    {
        var expected = _submittedCertification
            ?? throw new InvalidOperationException(
                "Submit a certification before verifying it.");

        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
        {
            Message = $"Expected exactly one certification record for '{expected.Certificate}' after refresh."
        };

        wait.Until(_ => _certificationPage.CountMatchingRecords(expected) == 1);
    }

    // Duplicate 

    [When("I attempt to add the same certification again")]
    public void WhenIAttemptToAddTheSameCertificationAgain()
    {
        var certification = _submittedCertification
            ?? throw new InvalidOperationException(
                "Add the original certification before attempting a duplicate.");

        _certificationPage.SubmitCertification(certification);
    }

    [Then("a duplicate certification validation message should appear")]
    public void ThenADuplicateCertificationValidationMessageShouldAppear()
    {
        _certificationPage.WaitForDuplicateCertificationWarning();
    }
}