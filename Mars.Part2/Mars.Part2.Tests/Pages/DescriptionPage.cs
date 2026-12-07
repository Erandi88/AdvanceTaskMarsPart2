using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Diagnostics;
using System.Linq;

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

        _wait.Message = "The Description editor did not close after clicking Save.";

        _wait.Until(driver =>
        {
            try
            {
                return !driver.FindElements(DescriptionInput)
                    .Any(input => input.Displayed);
            }
            catch (StaleElementReferenceException)
            {
                // The page changed during this check. Find the elements again.
                return false;
            }
        });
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

    
    public string EnterUnsavedDescription(string draft)
    {
        OpenEditor();

        var input = WaitForActiveElement(DescriptionInput);
        input.Clear();
        input.SendKeys(draft);

        return WaitForActiveElement(DescriptionInput).GetDomProperty("value")
            ?? throw new InvalidOperationException("Could not read the draft.");
    }

    //add 601 characters
    public void TypeIntoOpenDescription(string text)
    {
        WaitForActiveElement(DescriptionInput).SendKeys(text);
    }

    public string ReadOpenDescription()
    {
        return WaitForActiveElement(DescriptionInput).GetDomProperty("value")
            ?? throw new InvalidOperationException("Could not read the Description field.");
    }

    //paste 601 characters
    public void PasteIntoEmptyDescription(string text)
    {
        OpenEditor();

        var input = WaitForActiveElement(DescriptionInput);
        input.Clear();

        SetClipboardText(text);
        input.SendKeys(Keys.Control + "v" + Keys.Null);
    }

    private static void SetClipboardText(string text)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = "-NoProfile -NonInteractive -STA -Command " +
                        "\"Set-Clipboard -Value ([Console]::In.ReadToEnd())\"",
            UseShellExecute = false,
            RedirectStandardInput = true,
            CreateNoWindow = true
        };

        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException("Could not start PowerShell.");

        process.StandardInput.Write(text);
        process.StandardInput.Close();
        process.WaitForExit();

        if (process.ExitCode != 0)
            throw new InvalidOperationException("Could not set the clipboard text.");
    }

    //clear the text field
    public void AttemptToSaveEmptyDescription()
    {
        OpenEditor();

        var input = WaitForActiveElement(DescriptionInput);
        input.SendKeys(Keys.Control + "a" + Keys.Null);
        input.SendKeys(Keys.Backspace);

        if (ReadOpenDescription() != string.Empty)
        {
            throw new InvalidOperationException(
                "The Description field was not empty before clicking Save.");
        }

        WaitForActiveElement(SaveButton).Click();
    }

    public void WaitForValidationMessage(string expectedMessage)
    {
        var locator = By.XPath(
            $"//*[normalize-space(.)='{expectedMessage}']");

        _wait.Message = $"Expected Description validation message: '{expectedMessage}'.";

        _wait.Until(driver =>
            driver.FindElements(locator).Any(element => element.Displayed));
    }

    public bool IsDescriptionEditorOpen()
    {
        return _driver.FindElements(DescriptionInput).Any(input => input.Displayed);
    }

    //add space for description
    public void ClickSaveInOpenEditor()
    {
        WaitForActiveElement(SaveButton).Click();
    }
}