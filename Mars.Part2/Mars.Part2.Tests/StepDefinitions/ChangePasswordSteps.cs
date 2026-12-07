using Mars.Part2.Tests.Helpers;
using Mars.Part2.Tests.Pages;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using System;

namespace Mars.Part2.Tests.StepDefinitions;

[Binding]
public sealed class ChangePasswordSteps
{
    private readonly IWebDriver _driver;
    private string _originalPassword = string.Empty;
    private string _newPassword = string.Empty;
    private bool _changeAttempted;
    private bool? _reachedProfileAfterSignIn;

    private bool? _previousPasswordWasRejected;

    private string _email = string.Empty;

    public ChangePasswordSteps(ScenarioContext scenario)
    {
        _driver = scenario.Get<IWebDriver>();
    }

    [Given("I am signed in to Mars with the dedicated password test account")]
    public void GivenIAmSignedInWithTheDedicatedPasswordTestAccount()
    {
        _email = ReadRequiredVariable("MARS_PASSWORD_TEST_EMAIL");
        _originalPassword = ReadRequiredVariable("MARS_PASSWORD_TEST_CURRENT");

        var loginPage = new LoginPage(_driver);
        loginPage.Login(_email, _originalPassword);

        Assert.That(loginPage.IsLoggedInSuccessfully(), Is.True,
            "The dedicated password test account should reach the Profile page.");
    }

    [When("I open the Change Password form")]
    public void WhenIOpenTheChangePasswordForm()
    {
        new ChangePasswordPage(_driver).OpenChangePasswordForm();
    }

    [When("I change the password for that account")]
    public void WhenIChangeThePasswordForThatAccount()
    {
        _newPassword = ReadRequiredVariable("MARS_PASSWORD_TEST_NEW");

        if (string.Equals(_originalPassword, _newPassword, StringComparison.Ordinal))
            throw new InvalidOperationException("The two test passwords must be different.");

        var page = new ChangePasswordPage(_driver);

        page.FillChangePasswordForm(_originalPassword, _newPassword);
        _changeAttempted = true;
        page.SubmitPasswordChange();

     
    }

    [Then("I should see the confirmation message \"Password Changed Successfully\"")]
    public void ThenIShouldSeeThePasswordChangeConfirmation()
    {
        new ChangePasswordPage(_driver).WaitForPasswordChangeConfirmation();
    }

    [When("I sign in to the same account with the new password in a fresh browser session")]
    public void WhenISignInWithTheNewPasswordInAFreshBrowserSession()
    {
        using var freshDriver = CommonDriver.CreateChromeDriver();
        freshDriver.Navigate().GoToUrl("http://localhost:5003/Home");

        var loginPage = new LoginPage(freshDriver);
        loginPage.Login(_email, _newPassword);

        _reachedProfileAfterSignIn = loginPage.IsLoggedInSuccessfully();
    }

    [Then("I should reach my Profile page")]
    public void ThenIShouldReachMyProfilePage()
    {
        Assert.That(_reachedProfileAfterSignIn, Is.True,
            "Signing in with the supplied password should reach the Profile page.");
    }

    //change password differnt for confirmation password
    [When("I submit a password change with a different confirmation password")]
    public void WhenISubmitAPasswordChangeWithADifferentConfirmationPassword()
    {
        _newPassword = ReadRequiredVariable("MARS_PASSWORD_TEST_NEW");

        if (string.Equals(_originalPassword, _newPassword, StringComparison.Ordinal))
            throw new InvalidOperationException("The test passwords must be different.");

        var page = new ChangePasswordPage(_driver);

        page.FillChangePasswordForm(
            currentPassword: _originalPassword,
            newPassword: _newPassword,
            confirmPassword: _originalPassword);

        _changeAttempted = true;
        page.SubmitPasswordChange();
    }

    /*[Then("I should see the password validation message \"Passwords does not match\"")]
    public void ThenIShouldSeeThePasswordMismatchMessage()
    {
        new ChangePasswordPage(_driver).WaitForPasswordMismatchMessage();
    }*/

    [Then("the Change Password form should remain open")]
    public void ThenTheChangePasswordFormShouldRemainOpen()
    {
        var page = new ChangePasswordPage(_driver);

        Assert.That(page.IsChangePasswordFormOpen(), Is.True,
            "The form should stay open when the new and confirmation passwords differ.");
    }

    [When("I sign in to the same account with the current password in a fresh browser session")]
    public void WhenISignInWithTheCurrentPasswordInAFreshBrowserSession()
    {
        using var freshDriver = CommonDriver.CreateChromeDriver();
        freshDriver.Navigate().GoToUrl("http://localhost:5003/Home");

        var loginPage = new LoginPage(freshDriver);
        loginPage.Login(_email, _originalPassword);

        _reachedProfileAfterSignIn = loginPage.IsLoggedInSuccessfully();
    }

    //current password is incorrect
    [When("I submit a password change with an incorrect current password")]
    public void WhenISubmitAPasswordChangeWithAnIncorrectCurrentPassword()
    {
        _newPassword = ReadRequiredVariable("MARS_PASSWORD_TEST_NEW");

        if (string.Equals(_originalPassword, _newPassword, StringComparison.Ordinal))
            throw new InvalidOperationException("The test passwords must be different.");

        
        string incorrectPassword;
        do
        {
            incorrectPassword = $"Qa!7{Guid.NewGuid():N}"[..12];
        }
        while (incorrectPassword == _originalPassword ||
               incorrectPassword == _newPassword);

        
        var page = new ChangePasswordPage(_driver);

        // The two-parameter method enters _newPassword in both new-password fields.
        page.FillChangePasswordForm(incorrectPassword, _newPassword);

        _changeAttempted = true;
        page.SubmitPasswordChange();
    }

    [Then("I should see the password validation message {string}")]
    public void ThenIShouldSeeThePasswordValidationMessage(string expectedMessage)
    {
        new ChangePasswordPage(_driver).WaitForPasswordValidationMessage(expectedMessage);
    }

    //current password empty
    [When("I submit a password change with the current password blank")]
    public void WhenISubmitAPasswordChangeWithTheCurrentPasswordBlank()
    {
        _newPassword = ReadRequiredVariable("MARS_PASSWORD_TEST_NEW");

        if (string.Equals(_originalPassword, _newPassword, StringComparison.Ordinal))
            throw new InvalidOperationException("The test passwords must be different.");

        var page = new ChangePasswordPage(_driver);
        page.FillChangePasswordForm(string.Empty, _newPassword);

        _changeAttempted = true;
        page.SubmitPasswordChange();
    }

    //new password and confirm password empty
    [When("I submit a password change with the new password and confirmation blank")]
    public void WhenISubmitAPasswordChangeWithBothNewPasswordFieldsBlank()
    {
        _newPassword = string.Empty;

        var page = new ChangePasswordPage(_driver);
        page.FillChangePasswordForm(_originalPassword, _newPassword, string.Empty);

        _changeAttempted = true;
        page.SubmitPasswordChange();
    }

    //Confirmation password empty
    [When("I submit a password change with the confirmation password blank")]
    public void WhenISubmitAPasswordChangeWithTheConfirmationPasswordBlank()
    {
        _newPassword = ReadRequiredVariable("MARS_PASSWORD_TEST_NEW");

        if (string.Equals(_originalPassword, _newPassword, StringComparison.Ordinal))
            throw new InvalidOperationException("The test passwords must be different.");

        var page = new ChangePasswordPage(_driver);
        page.FillChangePasswordForm(_originalPassword, _newPassword, string.Empty);

        _changeAttempted = true;
        page.SubmitPasswordChange();
    }

    //New password empty
    [When("I submit a password change with the new password blank")]
    public void WhenISubmitAPasswordChangeWithTheNewPasswordBlank()
    {
        _newPassword = ReadRequiredVariable("MARS_PASSWORD_TEST_NEW");

        if (string.Equals(_originalPassword, _newPassword, StringComparison.Ordinal))
            throw new InvalidOperationException("The test passwords must be different.");

        var page = new ChangePasswordPage(_driver);
        page.FillChangePasswordForm(
            currentPassword: _originalPassword,
            newPassword: string.Empty,
            confirmPassword: _newPassword);

        _changeAttempted = true;
        page.SubmitPasswordChange();
    }

   
    [When("I attempt to sign in to the same account with the previous password in a fresh browser session")]
    public void WhenIAttemptToSignInWithThePreviousPassword()
    {
        using var freshDriver = CommonDriver.CreateChromeDriver();
        freshDriver.Navigate().GoToUrl("http://localhost:5003/Home");

        new LoginPage(freshDriver).Login(_email, _originalPassword);

        var rejectionMessage = By.XPath("//*[normalize-space(.)='Confirm your email']");
        var accountMenu = By.CssSelector("span.item.ui.dropdown.link");

        var wait = new WebDriverWait(freshDriver, TimeSpan.FromSeconds(10))
        {
            Message = "Mars did not show a sign-in outcome for the previous password."
        };

        // Wait for rejection or for the signed-in menu to appear.
        wait.Until(driver =>
            driver.FindElements(rejectionMessage).Any(element => element.Displayed) ||
            driver.FindElements(accountMenu).Any(element => element.Displayed));

        bool isOnHome = new Uri(freshDriver.Url).AbsolutePath.TrimEnd('/')
            .Equals("/Home", StringComparison.OrdinalIgnoreCase);

        bool isSignedIn = freshDriver.FindElements(accountMenu)
            .Any(element => element.Displayed);

        _previousPasswordWasRejected = isOnHome && !isSignedIn;
    }

    [Then("I should remain on the Home page without being signed in")]
    public void ThenIShouldRemainOnHomeWithoutBeingSignedIn()
    {
        Assert.That(_previousPasswordWasRejected, Is.True,
            "The previous password should leave the user signed out on Home.");
    }



    private static string ReadRequiredVariable(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);

        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Set the {name} environment variable.");

        return value;
    }


    //Restores the original password for the tagged scenario and verifies it in a fresh browser
    [AfterScenario("changePassword")]
    public void RestoreOriginalPassword()
    {
        if (!_changeAttempted)
            return;

        if (!string.IsNullOrEmpty(_newPassword))
        {
            Console.WriteLine("1111");
            using var restoreDriver = CommonDriver.CreateChromeDriver();

            if (SignInForCleanup(restoreDriver, _newPassword))
            {
                Console.WriteLine("2222");
                var page = new ChangePasswordPage(restoreDriver);
                page.ChangePassword(_newPassword, _originalPassword);
                page.WaitForPasswordChangeConfirmation();
            }
        }

        Console.WriteLine("3333");

        using var verifyDriver = CommonDriver.CreateChromeDriver();

        Assert.That(SignInForCleanup(verifyDriver, _originalPassword), Is.True,
            "Cleanup could not verify the original password. Check the dedicated test account before rerunning.");
    }

    private bool SignInForCleanup(IWebDriver driver, string password)
    {
        driver.Navigate().GoToUrl("http://localhost:5003/Home");

        var loginPage = new LoginPage(driver);
        loginPage.Login(_email, password);

        return loginPage.IsLoggedInSuccessfully();
    }
}