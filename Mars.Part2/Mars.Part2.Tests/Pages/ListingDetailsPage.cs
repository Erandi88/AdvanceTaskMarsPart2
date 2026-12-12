using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Mars.Part2.Tests.Pages;

public class ListingDetailsPage
{
    private readonly WebDriverWait _wait;

    private static readonly By MessageBox = By.XPath(
        "//div[contains(@class, 'field')]" +
        "[label[normalize-space()='Write a message to the seller']]/textarea");

    private static readonly By EnabledRequestButtons =
        By.CssSelector("div.ui.form div.ui.teal.button:not(.disabled)");

    private static readonly By ConfirmTradeRequestYes = By.XPath(
    "//div[contains(@class, 'modal')]" +
    "[div[@class='header' and normalize-space()='Confirm Trade Request']]" +
    "/div[@class='actions']/button[normalize-space()='Yes']");

    public ListingDetailsPage(IWebDriver driver)
    {
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
    }

    public void OpenTradeRequestConfirmation(string message)
    {
        var messageBox = _wait.Until(driver =>
            driver.FindElements(MessageBox)
                .FirstOrDefault(element => element.Displayed))!;

        messageBox.Clear();
        messageBox.SendKeys(message);

        var requestButton = _wait.Until(driver =>
            driver.FindElements(EnabledRequestButtons)
                .FirstOrDefault(button => button.Displayed &&
                    button.Text.Trim() == "Request"))!;

        requestButton.Click();
    }

    public void ConfirmTradeRequest()
    {
        var yesButton = _wait.Until(driver =>
            driver.FindElements(ConfirmTradeRequestYes)
                .FirstOrDefault(button => button.Displayed && button.Enabled))!;

        yesButton.Click();
    }
}