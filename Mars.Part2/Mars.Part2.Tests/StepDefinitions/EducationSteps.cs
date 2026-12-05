using Mars.Part2.Tests.Context;
using Mars.Part2.Tests.Helpers;
using Mars.Part2.Tests.Model;
using Mars.Part2.Tests.Pages;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using System;
using System.IO;


namespace Mars.Part2.Tests.StepDefinitions;

[Binding]
public sealed class EducationSteps
{
    private readonly IWebDriver _driver;
    private readonly EducationPage _educationPage;
    private readonly TestDataContext _testData;

    private EducationData? _longUniversityEducation;

    private int _originalEducationCount ;

    private EducationData LongUniversityEducation =>
    _longUniversityEducation
    ?? throw new InvalidOperationException("Load the Education JSON first.");


    public EducationSteps(ScenarioContext scenario, TestDataContext testData)
    {
        _driver = scenario.Get<IWebDriver>();
        _educationPage = new EducationPage(_driver);
        _testData = testData;
    }

    [Given("I am on the Education tab")]
    public void GivenIAmOnTheEducationTab()
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

        var tab = wait.Until(driver =>
        {
            var link = driver.FindElement(By.LinkText("Education"));
            return link.Displayed && link.Enabled ? link : null;
        });

        tab!.Click();
    }

    [Given("my profile has no education records")]
    public void GivenMyProfileHasNoEducationRecords()
    {
        Assert.That(_educationPage.GetRecordCount(), Is.Zero,
            "This scenario requires a profile with no education records.");
    }

    [When("I select Add New")]
    public void WhenIOpenTheEducationTabAndSelectAddNew()
    {
        _educationPage.ClickAddNew();
    }

    [When("I cancel without saving")]
    public void WhenICancelWithoutSaving()
    {
        _educationPage.ClickCancel();
    }

    [Then("the education form should close")]
    public void ThenTheEducationFormShouldClose()
    {
        _educationPage.WaitForFormToClose();
    }

    [Then("the education list should remain empty")]
    public void ThenTheEducationListShouldRemainEmpty()
    {
        Assert.That(_educationPage.GetRecordCount(), Is.Zero,
            "Cancelling the Education form should not create a record.");
    }

    //Add Education

    [Given("no education record matches the details in {string}")]
    public void GivenNoEducationRecordMatchesTheDetailsIn(string fileName)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Education", fileName);

        var education = JsonReader.Read<EducationData>(path);
        int matches = _educationPage.CountMatchingRecords(education);

        if (matches == 0)
            return;

        Assert.That(matches, Is.EqualTo(1),
            $"Setup cleanup found {matches} rows matching '{fileName}'. No row was deleted.");

        _educationPage.DeleteEducation(
            country: education.Country,
            university: education.University,
            title: education.Title,
            degree: education.Degree,
            graduationYear: education.GraduationYear);

        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        wait.Message = $"Setup cleanup could not remove the test row from '{fileName}'.";
        wait.Until(_ => _educationPage.CountMatchingRecords(education) == 0);
    }

    [Given("I record the current education count")]
    public void GivenIRecordTheCurrentEducationCount()
    {
        _testData.EducationRowCountBeforeAction = _educationPage.GetRecordCount();
        Console.WriteLine("Current count : " + _educationPage.GetRecordCount());
    }

    [When("I add an education record using {string}")]
    public void WhenIAddAnEducationRecordUsing(string fileName)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Education", fileName);

        var education = JsonReader.Read<EducationData>(path);

        _educationPage.AddEducation(
            university: education.University,
            country: education.Country,
            title: education.Title,
            degree: education.Degree,
            graduationYear: education.GraduationYear);

        _testData.CreatedEducations.Add(education);
    }

    [Then("the education count should be one more than the original count")]
    public void ThenTheEducationCountShouldBeOneMoreThanTheOriginalCount()
    {
        int expectedCount = _testData.EducationRowCountBeforeAction + 1;
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));

        wait.Message = $"Expected {expectedCount} education records " +
                       $"(starting count: {_originalEducationCount}).";

        wait.Until(_ => _educationPage.GetRecordCount() == expectedCount);
    }

    [Then("exactly one education record should match the details in {string}")]
    public void ThenExactlyOneEducationRecordShouldMatch(string fileName)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Education", fileName);

        var expected = JsonReader.Read<EducationData>(path);

        Assert.That(_educationPage.CountMatchingRecords(expected), Is.EqualTo(1),
            $"Expected exactly one education record matching '{fileName}'.");
    }

    [When("I refresh the profile and reopen the Education tab")]
    public void WhenIRefreshTheProfileAndReopenTheEducationTab()
    {
        _driver.Navigate().Refresh();
        GivenIAmOnTheEducationTab();
    }

    //Duplicate education 

    [Given("my Education list contains only the record in {string}")]
    public void GivenMyEducationListContainsOnlyTheRecordIn(string fileName)
    {
        // Reuse the existing setup cleanup for this exact test record.
        GivenNoEducationRecordMatchesTheDetailsIn(fileName);

        Assert.That(_educationPage.GetRecordCount(), Is.Zero,
            "The duplicate test requires an empty Education list before setup.");

        // Reuse the existing Add binding, which also tracks the row for cleanup.
        WhenIAddAnEducationRecordUsing(fileName);

        var path = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Education", fileName);
        var expected = JsonReader.Read<EducationData>(path);

        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        wait.Message = "Expected exactly one saved Education row matching the test data.";
        wait.Until(_ =>
            _educationPage.GetRecordCount() == 1 &&
            _educationPage.CountMatchingRecords(expected) == 1);
    }

    [When("I attempt to add an education record using {string}")]
    public void WhenIAttemptToAddAnEducationRecordUsing(string fileName)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Education", fileName);

        var education = JsonReader.Read<EducationData>(path);

        _educationPage.AddEducation(
            university: education.University,
            country: education.Country,
            title: education.Title,
            degree: education.Degree,
            graduationYear: education.GraduationYear);
    }

    [Then("a duplicate education validation message should appear")]
    public void ThenADuplicateEducationValidationMessageShouldAppear()
    {
        _educationPage.WaitForDuplicateEducationWarning();
    }

    [Then("the education count should be {int}")]
    public void ThenTheEducationCountShouldBe(int expectedCount)
    {
        int actualCount = _educationPage.GetRecordCount();

        Assert.That(actualCount, Is.EqualTo(expectedCount),
            "The Education list should contain the expected number of rows.");
    }

    //empty university
    [When("I submit an education record using {string}")]
    public void WhenISubmitAnEducationRecordUsing(string fileName)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Education", fileName);

        var education = JsonReader.Read<EducationData>(path);
        _educationPage.SubmitEducation(education);
    }

    [Then("the Education validation message \"Please enter all the fields\" should appear")]
    public void ThenTheRequiredFieldsWarningShouldAppear()
    {
        _educationPage.WaitForRequiredFieldsWarning();
    }

    [Then("the Education form should remain open")]
    public void ThenTheEducationFormShouldRemainOpen()
    {
        Assert.That(_educationPage.IsEducationFormOpen(), Is.True,
            "The Education form should stay open after required-field validation.");
    }

    [Then("the education count should remain unchanged")]
    public void ThenTheEducationCountShouldRemainUnchanged()
    {
        int before = _testData.EducationRowCountBeforeAction;
        int after = _educationPage.GetRecordCount();

        Assert.That(after, Is.EqualTo(before),
            "Submitting incomplete Education details should not add a row.");
    }

    [Then("the Education validation message \"Education information was invalid\" should appear")]
    public void ThenTheFieldsSpaceWarningShouldAppear()
    {
        _educationPage.WaitForFieldsSpaceWarning();
    }

    // add a long characters value for university

    [Given("I have valid education details from {string}")]
    public void GivenIHaveValidEducationDetailsFrom(string fileName)
    {
        var filePath = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Education", fileName);

        _longUniversityEducation = JsonReader.Read<EducationData>(filePath);
    } 

    [Given("the university name is exactly {int} characters long")]
    public void GivenTheUniversityNameIsExactlyCharactersLong(int length)
    {
        var education = _longUniversityEducation
            ?? throw new InvalidOperationException("Load the Education JSON first.");

        const string prefix = "QA-10000-";
        education.University = prefix + new string('A', length - prefix.Length);
    }

    [When("I add the education record")]
    public void WhenIAddTheEducationRecord()
    {
        var education = _longUniversityEducation
            ?? throw new InvalidOperationException("Prepare the education details first.");

        Assert.That(_educationPage.CountMatchingRecords(education), Is.Zero,
            "A matching record already exists. Use a unique test name before running.");

        _testData.CreatedEducations.Add(education);
        _educationPage.SubmitEducation(education);
    }

    [Then("the Education success message \"Education has been added\" should appear")]
    public void ThenTheEducationSuccessMessageShouldAppear()
    {
        _educationPage.WaitForEducationMessage();
    }

    [Then("exactly one education record should match the submitted details")]
    public void ThenExactlyOneEducationRecordShouldMatchTheSubmittedDetails()
    {
        var expected = LongUniversityEducation;
        int matchingCount = _educationPage.CountMatchingRecords(expected);

        Assert.That(matchingCount, Is.EqualTo(1),
            "Expected exactly one education record matching the submitted details after refresh.");
    }

    //Delete 
    private EducationData? _educationToDelete;

    [Given("an education record exists using {string}")]
    public void GivenAnEducationRecordExistsUsing(string fileName)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Education", fileName);

        var education = JsonReader.Read<EducationData>(path);
        education.University = $"{education.University} {Guid.NewGuid():N}";

        _educationToDelete = education;
        _testData.CreatedEducations.Add(education);

        _educationPage.SubmitEducation(education);

        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        wait.Message = "Expected exactly one matching education record before deletion.";
        wait.Until(_ => _educationPage.CountMatchingRecords(education) == 1);
    }

    [When("I delete that education record")]
    public void WhenIDeleteThatEducationRecord()
    {
        var education = _educationToDelete
            ?? throw new InvalidOperationException(
                "Create the education record before attempting to delete it.");

        _educationPage.DeleteEducation(
            country: education.Country,
            university: education.University,
            title: education.Title,
            degree: education.Degree,
            graduationYear: education.GraduationYear);
    }

    [Then("the education count should be one less than the original count")]
    public void ThenTheEducationCountShouldBeOneLessThanTheOriginalCount()
    {
        int originalCount = _testData.EducationRowCountBeforeAction;
        int expectedCount = originalCount - 1;

        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        wait.Message =
            $"Expected {expectedCount} education records (starting count: {originalCount}).";

        wait.Until(_ => _educationPage.GetRecordCount() == expectedCount);
    }

    [Then("the deleted education record should no longer be displayed")]
    public void ThenTheDeletedEducationRecordShouldNoLongerBeDisplayed()
    {
        var education = _educationToDelete
            ?? throw new InvalidOperationException(
                "Create the education record before checking its deletion.");

        int matchingCount = _educationPage.CountMatchingRecords(education);

        Assert.That(matchingCount, Is.Zero,
            $"The education record for '{education.University}' is still displayed.");
    }

    //Add second record
    private EducationData? _secondEducation;

    [When("I add a second education record using {string}")]
    public void WhenIAddASecondEducationRecordUsing(string fileName)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Education", fileName);

        var education = JsonReader.Read<EducationData>(path);
        education.University = $"{education.University} {Guid.NewGuid():N}";

        _secondEducation = education;
        _testData.CreatedEducations.Add(education);

        _educationPage.SubmitEducation(education);
    }

    [Then("both education records should still be displayed exactly once")]
    public void ThenBothEducationRecordsShouldStillBeDisplayedExactlyOnce()
    {
        var first = _educationToDelete
            ?? throw new InvalidOperationException("The first education record was not prepared.");

        var second = _secondEducation
            ?? throw new InvalidOperationException("The second education record was not prepared.");

        Assert.That(_educationPage.CountMatchingRecords(first), Is.EqualTo(1),
            $"Expected exactly one row for the first university: '{first.University}'.");

        Assert.That(_educationPage.CountMatchingRecords(second), Is.EqualTo(1),
            $"Expected exactly one row for the second university: '{second.University}'.");
    }
}