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
    internal const string RequesterSwitchStarted = "RequesterSwitchStarted";
    internal const string SellerReturnStarted = "SellerReturnStarted";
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

    [Given("I switch to the requester account")]
    public void GivenISwitchToTheRequesterAccount()
    {
        var email = Environment.GetEnvironmentVariable("MARS_REQUESTER_EMAIL");
        var password = Environment.GetEnvironmentVariable("MARS_REQUESTER_PASSWORD");

        Assert.That(email, Is.Not.Null.And.Not.Empty, "MARS_REQUESTER_EMAIL is not set.");
        Assert.That(password, Is.Not.Null.And.Not.Empty, "MARS_REQUESTER_PASSWORD is not set.");

        var loginPage = new LoginPage(_scenario.Get<IWebDriver>());

        _scenario.Set(true, RequesterSwitchStarted);
        loginPage.SignOut();
        loginPage.Login(email!, password!);

        Assert.That(loginPage.IsLoggedInSuccessfully(), Is.True,
            "Expected the requester to be signed in and Sign Out to be visible.");
    }

    [When("I switch back to the seller account")]
    public void WhenISwitchBackToTheSellerAccount()
    {
        var loginPage = new LoginPage(_scenario.Get<IWebDriver>());

        _scenario.Set(true, SellerReturnStarted);
        loginPage.SignOut();

        GivenIAmSignedInToMars();
    }
    [When("I switch back to the requester account")]
    public void WhenISwitchBackToTheRequesterAccount()
    {
        GivenISwitchToTheRequesterAccount();
    }

}