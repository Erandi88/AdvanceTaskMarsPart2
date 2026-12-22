using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace Mars.Part2.Tests.Pages;

public sealed class ChangePasswordPage
{
    private readonly WebDriverWait _wait;
    private readonly IWebDriver _driver;

    private static readonly By AccountMenu =
    By.CssSelector("span.item.ui.dropdown.link");

    private static readonly By ChangePasswordOption =
        By.LinkText("Change Password");
    private static readonly By CurrentPasswordInput = By.Name("oldPassword");
    private static readonly By NewPasswordInput = By.Name("newPassword");
    private static readonly By ConfirmPasswordInput = By.Name("confirmPassword");

    private static readonly By SubmitButton =
        By.XPath("//button[normalize-space(.)='Save']");

    public ChangePasswordPage(IWebDriver driver)
    {
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        _driver = driver;

    }

    public void OpenChangePasswordForm()
    {
        var accountMenu = WaitForClickable(AccountMenu);
        new Actions(_driver).MoveToElement(accountMenu).Perform();

        WaitForClickable(ChangePasswordOption).Click();

        _wait.Message = "The Change Password form did not open.";
        _wait.Until(driver =>
            driver.FindElements(By.CssSelector("input[type='password']"))
                .Any(input => input.Displayed));
    }


    public void FillChangePasswordForm(string currentPassword, string newPassword)
    {
        FillChangePasswordForm(currentPassword, newPassword, newPassword);
    }

    public void FillChangePasswordForm(
    string currentPassword, string newPassword, string confirmPassword)
    {
        OpenChangePasswordForm();

        FillPasswordField(CurrentPasswordInput, currentPassword);
        FillPasswordField(NewPasswordInput, newPassword);
        FillPasswordField(ConfirmPasswordInput, confirmPassword);
    }

    private void FillPasswordField(By locator, string value)
    {
        var input = WaitForClickable(locator);
        input.Clear();

        if (!string.IsNullOrEmpty(value))
            input.SendKeys(value);
    }

    public void SubmitPasswordChange()
    {
        WaitForClickable(SubmitButton).Click();
    }

    public void ChangePassword(string currentPassword, string newPassword)
    {
        FillChangePasswordForm(currentPassword, newPassword);
        SubmitPasswordChange();
    }

    private IWebElement WaitForClickable(By locator)
    {
        _wait.Message = $"Could not find a visible, enabled element: {locator}.";

        return _wait.Until(driver =>
            driver.FindElements(locator)
                .FirstOrDefault(element => element.Displayed && element.Enabled))!;
    }

    public void WaitForPasswordChangeConfirmation()
    {
        var confirmation = By.XPath(
            "//*[normalize-space(.)='Password Changed Successfully']");

        _wait.Message = "Mars did not display 'Password Changed Successfully'.";

        _wait.Until(driver =>
            driver.FindElements(confirmation).Any(element => element.Displayed));
    }

    //confirmation password different
    public void WaitForPasswordMismatchMessage()
    {
        var warning = By.XPath(
            "//*[normalize-space(.)='Passwords does not match']");

        _wait.Message = "Mars did not display 'Passwords does not match'.";
        _wait.Until(driver =>
            driver.FindElements(warning).Any(element => element.Displayed));
    }

    public bool IsChangePasswordFormOpen()
    {
        return _driver.FindElements(CurrentPasswordInput)
            .Any(input => input.Displayed);
    }

    //current password is incorrect - verification message
    public void WaitForPasswordValidationMessage(string expectedMessage)
    {
        var warning = By.XPath($"//*[normalize-space(.)='{expectedMessage}']");

        _wait.Message = $"Mars did not display '{expectedMessage}'.";
        _wait.Until(driver =>
            driver.FindElements(warning).Any(element => element.Displayed));
    }
}