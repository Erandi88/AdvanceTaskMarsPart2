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
    private CertificationData? _secondCertification;
    private CertificationData? _preparedCertification;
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

    // add seceond certification
    [When("I add a second certification record using {string}")]
    public void WhenIAddASecondCertificationRecordUsing(string fileName)
    {
        var filePath = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Certification", fileName);

        var certification = JsonReader.Read<CertificationData>(filePath);

        _secondCertification = certification;
        _testData.CreatedCertifications.Add(certification);
        _certificationPage.SubmitCertification(certification);
    }

    [Then("both certification records should still be displayed exactly once")]
    public void ThenBothCertificationRecordsShouldStillBeDisplayedExactlyOnce()
    {
        var first = _submittedCertification
            ?? throw new InvalidOperationException("Add the first certification first.");

        var second = _secondCertification
            ?? throw new InvalidOperationException("Add the second certification before verifying it.");

        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
        {
            Message = $"Expected exactly one row each for '{first.Certificate}' and '{second.Certificate}'."
        };

        wait.Until(_ =>
            _certificationPage.CountMatchingRecords(first) == 1 &&
            _certificationPage.CountMatchingRecords(second) == 1);
    }

    // attempt to add certification name empty
    [Given("I record the current certification count")]
    public void GivenIRecordTheCurrentCertificationCount()
    {
        _testData.CertificationRowCountBeforeAction =
            _certificationPage.GetRecordCount();
    }

    [When("I attempt to add a certification record using {string}")]
    public void WhenIAttemptToAddACertificationRecordUsing(string fileName)
    {
        var filePath = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Certification", fileName);

        var certification = JsonReader.Read<CertificationData>(filePath);

        bool nameIsOnlySpaces =
            !string.IsNullOrEmpty(certification.Certificate)
            && string.IsNullOrWhiteSpace(certification.Certificate);


        bool issuerIsOnlySpaces =
            !string.IsNullOrEmpty(certification.CertifiedFrom)
            && string.IsNullOrWhiteSpace(certification.CertifiedFrom);

        if (nameIsOnlySpaces || issuerIsOnlySpaces)
        {
            string suffix = Guid.NewGuid().ToString("N")[..8];

            if (nameIsOnlySpaces)
                certification.CertifiedFrom += $" QA-{suffix}";
            else
                certification.Certificate += $" QA-{suffix}";

            _testData.CreatedCertifications.Add(new CertificationData
            {
                Certificate = certification.Certificate.Trim(),
                CertifiedFrom = certification.CertifiedFrom.Trim(),
                Year = certification.Year
            });
        }

        _certificationPage.SubmitCertification(certification);
    }

    [Then("the certification validation message {string} should appear")]
    public void ThenTheCertificationValidationMessageShouldAppear(string message)
    {
        _certificationPage.WaitForValidationMessage(message);
    }

    [Then("the certification count should remain unchanged")]
    public void ThenTheCertificationCountShouldRemainUnchanged()
    {
        int expected = _testData.CertificationRowCountBeforeAction;
        int actual = _certificationPage.GetRecordCount();

        Assert.That(actual, Is.EqualTo(expected),
            "Submitting an incomplete certification should not add a row.");
    }

    // cancel the form
    [When("I fill in the Add New certification form using {string}")]
    public void WhenIFillInTheAddNewCertificationFormUsing(string fileName)
    {
        var filePath = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Certification", fileName);

        var certification = JsonReader.Read<CertificationData>(filePath);

        _certificationPage.FillCertificationForm(certification);
    }

    [When("I cancel the certification form without saving")]
    public void WhenICancelTheCertificationFormWithoutSaving()
    {
        _certificationPage.ClickCancel();
    }

    [Then("the certification form should close")]
    public void ThenTheCertificationFormShouldClose()
    {
        _certificationPage.WaitForFormToClose();
    }

    //Long certification name
    [Given("I have valid certification details from {string}")]
    public void GivenIHaveValidCertificationDetailsFrom(string fileName)
    {
        var filePath = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Certification", fileName);

        _preparedCertification = JsonReader.Read<CertificationData>(filePath);
    }

    [Given("the certificate name is exactly {int} characters long")]
    public void GivenTheCertificateNameIsExactlyCharactersLong(int length)
    {
        var certification = _preparedCertification
            ?? throw new InvalidOperationException("Load the certification JSON first.");

        string prefix = $"{certification.Certificate}-{Guid.NewGuid():N}-";

        if (length < prefix.Length)
            throw new ArgumentOutOfRangeException(nameof(length),
                "The requested length is shorter than the test name prefix.");

        certification.Certificate = prefix + new string('A', length - prefix.Length);

        Assert.That(certification.Certificate.Length, Is.EqualTo(length));
    }

    [When("I add the prepared certification")]
    public void WhenIAddThePreparedCertification()
    {
        var certification = _preparedCertification
            ?? throw new InvalidOperationException(
                "Prepare the certification before submitting it.");

        _submittedCertification = certification;
        _testData.CreatedCertifications.Add(certification);

        _certificationPage.SubmitCertification(certification);
    }

    [Then("the saved certificate name should exactly match the submitted name")]
    public void ThenTheSavedCertificateNameShouldExactlyMatchTheSubmittedName()
    {
        var expected = _submittedCertification
            ?? throw new InvalidOperationException("Submit the certification first.");

        string actual = _certificationPage.ReadCertificateNameFromEdit(expected);

        Assert.That(actual.Length, Is.EqualTo(expected.Certificate.Length),
            "The saved certificate name has a different length.");

        Assert.That(
            string.Equals(actual, expected.Certificate, StringComparison.Ordinal),
            Is.True,
            "The saved certificate name differs from the submitted name.");
    }

    //delete
    [When("I delete the second certification record")]
    public void WhenIDeleteTheSecondCertificationRecord()
    {
        var second = _secondCertification
            ?? throw new InvalidOperationException(
                "Add the second certification before attempting to delete it.");

        _certificationPage.DeleteCertificationIfExists(second);
    }

    [Then("the certification count should be one less than the original count")]
    public void ThenTheCertificationCountShouldBeOneLessThanTheOriginalCount()
    {
        int originalCount = _testData.CertificationRowCountBeforeAction;
        int expectedCount = originalCount - 1;

        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
        {
            Message = $"Expected {expectedCount} certification rows after deletion. " +
                      $"The count before deletion was {originalCount}."
        };

        wait.Until(_ => _certificationPage.GetRecordCount() == expectedCount);
    }

    [Then("the second certification record should no longer be displayed")]
    public void ThenTheSecondCertificationRecordShouldNoLongerBeDisplayed()
    {
        var second = _secondCertification
            ?? throw new InvalidOperationException(
                "Add the second certification before checking its deletion.");

        int matches = _certificationPage.CountMatchingRecords(second);

        Assert.That(matches, Is.Zero,
            $"The deleted certification '{second.Certificate}' is still in the table.");
    }

    // delete the last row
    [Given("my profile has no certification records")]
    public void GivenMyProfileHasNoCertificationRecords()
    {
        Assert.That(_certificationPage.GetRecordCount(), Is.Zero,
            "Use a test profile with an empty Certifications list.");
    }

    [When("I delete the submitted certification record")]
    public void WhenIDeleteTheSubmittedCertificationRecord()
    {
        var certification = _submittedCertification
            ?? throw new InvalidOperationException(
                "Add the certification before attempting to delete it.");

        _certificationPage.DeleteCertificationIfExists(certification);
    }
}