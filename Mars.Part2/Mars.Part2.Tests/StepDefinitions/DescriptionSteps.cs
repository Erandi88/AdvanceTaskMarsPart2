using System;
using System.IO;
using Mars.Part2.Tests.Context;
using Mars.Part2.Tests.Helpers;
using Mars.Part2.Tests.Model;
using Mars.Part2.Tests.Pages;
using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;

namespace Mars.Part2.Tests.StepDefinitions;

[Binding]
public sealed class DescriptionSteps
{
    private readonly DescriptionPage _descriptionPage;
    private readonly TestDataContext _testData;
    private string? _submittedDescription;
    private string? _boundaryDraft;
    private string? _expectedPastedDescription;

    public DescriptionSteps(ScenarioContext scenario, TestDataContext testData)
    {
        _descriptionPage = new DescriptionPage(scenario.Get<IWebDriver>());
        _testData = testData;
    }

    [Given("I remember my current profile description")]
    public void GivenIRememberMyCurrentProfileDescription()
    {
        _testData.OriginalDescription = _descriptionPage.ReadCurrentDescription();
        Console.WriteLine("Original description : "+ _testData.OriginalDescription);
    }

    [When("I update my profile description using {string}")]
    public void WhenIUpdateMyProfileDescriptionUsing(string fileName)
    {
        var filePath = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Description", fileName);

        var data = JsonReader.Read<DescriptionData>(filePath);

        _submittedDescription = data.Description;

        Console.WriteLine("Original description : " + _testData.OriginalDescription);
        Console.WriteLine("description : " + data.Description);

        Assert.That(data.Description, Is.Not.EqualTo(_testData.OriginalDescription),
            "The replacement description must differ from the original.");

        _descriptionPage.SaveDescription(data.Description);
    }

    [Then("my profile description should match the submitted text")]
    public void ThenMyProfileDescriptionShouldMatchTheSubmittedText()
    {
        var expected = _submittedDescription
            ?? throw new InvalidOperationException("Submit a description first.");

        string actual = _descriptionPage.ReadCurrentDescription();

        Assert.That(actual, Is.EqualTo(expected),
            "The saved profile description did not match the submitted text.");
    }

    [When("I refresh the profile")]
    public void WhenIRefreshTheProfile()
    {
        _descriptionPage.RefreshProfile();
    }

    [Given("my profile already has a description")]
    public void GivenMyProfileAlreadyHasADescription()
    {
        Assert.That(
            string.IsNullOrWhiteSpace(_testData.OriginalDescription),
            Is.False,
            "Start this scenario with an existing profile description.");
    }

    //Refresh the profile while editing a description
    [When("I enter an unsaved description using {string}")]
    public void WhenIEnterAnUnsavedDescriptionUsing(string fileName)
    {
        var filePath = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Description", fileName);

        var draft = JsonReader.Read<DescriptionData>(filePath).Description;
        var original = _testData.OriginalDescription
            ?? throw new InvalidOperationException("Capture the original description first.");

        Assert.That(draft, Is.Not.EqualTo(original),
            "The draft must differ from the original description.");

        string enteredText = _descriptionPage.EnterUnsavedDescription(draft);

        Assert.That(enteredText, Is.EqualTo(draft),
            "The editor should contain the draft before refresh.");
    }

    [Then("my profile description should match the original text")]
    public void ThenMyProfileDescriptionShouldMatchTheOriginalText()
    {
        var original = _testData.OriginalDescription
            ?? throw new InvalidOperationException("Capture the original description first.");

        string actual = _descriptionPage.ReadCurrentDescription();

        Assert.That(actual, Is.EqualTo(original),
            "Refreshing should discard the draft and preserve the saved description.");
    }

    [When("I update my profile description with exactly {int} characters")]
    public void WhenIUpdateMyProfileDescriptionWithExactlyCharacters(int length)
    {
        const string prefix = "QA boundary test description. ";

        if (length < prefix.Length)
            throw new ArgumentOutOfRangeException(nameof(length));

        string description = prefix + new string('A', length - prefix.Length);

        Assert.That(description.Length, Is.EqualTo(length));
        Assert.That(description, Is.Not.EqualTo(_testData.OriginalDescription),
            "The test description must differ from the original.");

        _submittedDescription = description;
        _descriptionPage.SaveDescription(description);
    }

    //add 601 characters
    [When("I enter exactly {int} characters into the Description field without saving")]
    public void WhenIEnterDescriptionWithoutSaving(int length)
    {
        _boundaryDraft = new string('A', length);

        string actual = _descriptionPage.EnterUnsavedDescription(_boundaryDraft);

        Assert.That(actual, Is.EqualTo(_boundaryDraft),
            $"The field should accept the first {length} characters.");
    }

    [When("I attempt to type {string} as the 601st character")]
    public void WhenIAttemptToTypeThe601stCharacter(string character)
    {
        _descriptionPage.TypeIntoOpenDescription(character);
    }

    [Then("the Description field should still contain the original 600 characters")]
    public void ThenTheDescriptionFieldShouldStillContainTheOriginal600Characters()
    {
        var expected = _boundaryDraft
            ?? throw new InvalidOperationException("Enter the 600-character draft first.");

        string actual = _descriptionPage.ReadOpenDescription();

        Assert.That(actual.Length, Is.EqualTo(600),
            "The Description field should block the 601st character.");

        Assert.That(actual, Is.EqualTo(expected),
            "Typing the extra character should leave the original 600 characters unchanged.");
    }

    //paste 601 characters
    [When("I paste a 601-character description into the empty Description field")]
    public void WhenIPasteA601CharacterDescription()
    {
        _expectedPastedDescription = new string('A', 599) + "X";
        _descriptionPage.PasteIntoEmptyDescription(_expectedPastedDescription + "Z");
    }

    [Then("the Description field should contain only the first 600 pasted characters")]
    public void ThenTheDescriptionFieldShouldContainOnlyTheFirst600PastedCharacters()
    {
        var expected = _expectedPastedDescription
            ?? throw new InvalidOperationException("Paste the description first.");

        string actual = _descriptionPage.ReadOpenDescription();

        Assert.That(actual.Length, Is.EqualTo(600),
            "The field should retain exactly 600 characters after paste.");

        Assert.That(actual, Is.EqualTo(expected),
            "The field should keep the first 600 characters, ending in X, and discard Z.");
    }

    //empty description
    [When("I attempt to save an empty description")]
    public void WhenIAttemptToSaveAnEmptyDescription()
    {
        _descriptionPage.AttemptToSaveEmptyDescription();
    }

    [Then("the description validation message {string} should appear")]
    public void ThenTheDescriptionValidationMessageShouldAppear(string message)
    {
        _descriptionPage.WaitForValidationMessage(message);
    }

    [Then("the Description editor should remain open")]
    public void ThenTheDescriptionEditorShouldRemainOpen()
    {
        Assert.That(_descriptionPage.IsDescriptionEditorOpen(), Is.True,
            "The editor should remain open after an empty description is rejected.");
    }

    //space for description
    [When("I attempt to replace the description with {int} spaces")]
    public void WhenIAttemptToReplaceTheDescriptionWithSpaces(int count)
    {
        string spaces = new string(' ', count);
        string actual = _descriptionPage.EnterUnsavedDescription(spaces);

        Assert.That(actual, Is.EqualTo(spaces),
            $"The editor should contain exactly {count} spaces before Save.");

        _descriptionPage.ClickSaveInOpenEditor();
    }

    //add special characters
    [When("I attempt to save a description using {string}")]
    public void WhenIAttemptToSaveADescriptionUsing(string fileName)
    {
        var filePath = Path.Combine(
            AppContext.BaseDirectory, "TestData", "Description", fileName);

        var data = JsonReader.Read<DescriptionData>(filePath);
        string enteredText = _descriptionPage.EnterUnsavedDescription(data.Description);

        Assert.That(enteredText, Is.EqualTo(data.Description),
            "The editor should contain the test input before Save.");

        _descriptionPage.ClickSaveInOpenEditor();
    }

}

