using System;
using Mars.Part2.Tests.Pages;
using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;

namespace Mars.Part2.Tests.StepDefinitions;

[Binding]
public sealed class LoginSteps
{
    private readonly ScenarioContext _scenario;

    public LoginSteps(ScenarioContext scenario)
    {
        _scenario = scenario;
    }

    [Given("I am signed in to Mars")]
    public void GivenIAmSignedInToMars()
    {
        var email = Environment.GetEnvironmentVariable("MARS_EMAIL");
        var password = Environment.GetEnvironmentVariable("MARS_PASSWORD");

        Assert.That(email, Is.Not.Null.And.Not.Empty, "MARS_EMAIL is not set.");
        Assert.That(password, Is.Not.Null.And.Not.Empty, "MARS_PASSWORD is not set.");

        var driver = _scenario.Get<IWebDriver>();
        var loginPage = new LoginPage(driver);

        loginPage.Login(email!, password!);

        Assert.That(loginPage.IsLoggedInSuccessfully(), Is.True,
            "Expected the Profile page to open and Sign Out to be visible.");
    }
}