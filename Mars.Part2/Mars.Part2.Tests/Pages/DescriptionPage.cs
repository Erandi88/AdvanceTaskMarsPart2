using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Mars.Part2.Tests.Pages;

public class DescriptionPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    private static readonly By EditButton = By.XPath(
        "//*[normalize-space(.)='Description' and .//i]" +
        "//i[contains(@class, 'pencil') or contains(@class, 'write')]");

    /*private static readonly By DescriptionInput =
        By.CssSelector("textarea[name='description']");*/

    private static readonly By SaveButton = By.XPath(
        "//button[normalize-space(.)='Save'] | //input[@value='Save']");

    private static readonly By DescriptionInput = By.CssSelector("textarea");

    public DescriptionPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public string ReadCurrentDescription()
    {
        OpenEditor();

        string description = WaitForActiveElement(DescriptionInput)
            .GetDomProperty("value")
            ?? throw new InvalidOperationException(
                "Could not read the Description field.");

        // Close the editor without saving, even if it has no Cancel button.
        RefreshProfile();

        return description;
    }

    public void SaveDescription(string description)
    {
        OpenEditor();

        var input = WaitForActiveElement(DescriptionInput);
        input.Clear();
        input.SendKeys(description);

        WaitForActiveElement(SaveButton).Click();

        _wait.Until(driver =>
            !driver.FindElements(DescriptionInput).Any(input => input.Displayed));
    }

    public void RefreshProfile()
    {
        _driver.Navigate().Refresh();
        WaitForActiveElement(EditButton);
    }

    private void OpenEditor()
    {
        WaitForActiveElement(EditButton).Click();
    }

    private IWebElement WaitForActiveElement(By locator)
    {
        _wait.Message = $"Could not find a visible, enabled element for {locator}.";
        return _wait.Until(driver =>
            driver.FindElements(locator)
                .FirstOrDefault(element => element.Displayed && element.Enabled))!;
    }
}