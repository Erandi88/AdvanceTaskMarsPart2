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

   
}

