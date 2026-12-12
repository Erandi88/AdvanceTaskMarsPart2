using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Mars.Part2.Tests.Pages;

public class SentRequestsPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    private static readonly By ManageRequestsDropdown = By.XPath(
        "//div[contains(@class, 'dropdown')]" +
        "[text()[normalize-space(.)='Manage Requests']]");

    private static readonly By SentRequestsLink =
        By.CssSelector("a[href='/Home/SentRequest']");

    private static readonly By RequestRows =
        By.CssSelector("table.sortableHeader > tbody > tr");


    public SentRequestsPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
    }

    public void Open()
    {
        _wait.Until(driver => driver.FindElements(ManageRequestsDropdown)
            .FirstOrDefault(element => element.Displayed))!.Click();

        _wait.Until(driver => driver.FindElements(SentRequestsLink)
            .FirstOrDefault(link => link.Displayed))!.Click();

        _wait.Until(driver =>
            new Uri(driver.Url).AbsolutePath == "/Home/SentRequest");

        //_driver.Navigate().Refresh();
    }

    public void Refresh()
    {
        _driver.Navigate().Refresh();
    }

    public void OpenAndRefresh()
    {
        Open();
        Refresh();
    }

    public List<(string Status, string Type)> WaitForMatchingRequests(
                            string title, string message, string recipient)
    {
        return _wait.Until(driver =>
        {
            var matches = new List<(string Status, string Type)>();

            foreach (var row in driver.FindElements(RequestRows).Where(row => row.Displayed))
            {
                var cells = row.FindElements(By.TagName("td"));

                // Title, Message, Recipient, Status, and Type are columns 2–6.
                if (cells.Count >= 6 &&
                    cells[1].Text.Trim() == title &&
                    cells[2].Text.Trim() == message &&
                    cells[3].Text.Trim() == recipient)
                {
                    matches.Add((cells[4].Text.Trim(), cells[5].Text.Trim()));
                }
            }

            return matches.Count > 0 ? matches : null;
        })!;
    }

    public void WithdrawRequest(string title, string message, string recipient)
    {
        UpdateRequestStatus(
            title, message, recipient,
            expectedStatus: "Pending",
            finalStatus: "Withdrawn",
            actionButtonLocator: By.XPath(".//button[normalize-space()='Withdraw']"));
    }

    public void CompleteRequest(string title, string message, string recipient)
    {
        UpdateRequestStatus(
            title, message, recipient,
            expectedStatus: "Accepted",
            finalStatus: "Completed",
            actionButtonLocator: By.XPath(".//button[normalize-space()='Completed']"));
    }

    public string[] ReadRequestActions(string title, string message, string recipient, string expectedStatus, string? requiredAction = null)
    {
        return _wait.Until(driver =>
        {
            try
            {
                var row = driver.FindElements(RequestRows).SingleOrDefault(candidate =>
                {
                    var cells = candidate.FindElements(By.TagName("td"));

                    return candidate.Displayed &&
                           cells.Count >= 8 &&
                           cells[1].Text.Trim() == title &&
                           cells[2].Text.Trim() == message &&
                           cells[3].Text.Trim() == recipient &&
                          cells[4].Text.Trim() == expectedStatus;
                });

                if (row is null)
                    return null;

                if (requiredAction is not null)
                {
                    var requiredButton = row
                        .FindElements(By.CssSelector("td:last-child button"))
                        .FirstOrDefault(button =>
                            button.GetDomProperty("textContent")?.Trim() == requiredAction);

                    if (requiredButton is null)
                        return null;

                    ((IJavaScriptExecutor)_driver).ExecuteScript(
                        "arguments[0].scrollIntoView({block: 'center', inline: 'center'});",
                        requiredButton);
                }

                var actions = row.FindElements(By.CssSelector("td:last-child button"))
                .Where(button => button.Displayed)
                .Select(button => button.Text.Trim())
                .ToArray();

                return requiredAction is null || actions.Contains(requiredAction)
                    ? actions
                    : null;
            }
            catch (StaleElementReferenceException)
            {
                return null;
            }
        })!;
    }

    private void UpdateRequestStatus(string title,string message, string recipient,
        string expectedStatus,string finalStatus, By actionButtonLocator)
    {
        IWebElement? FindMatchingRow(IWebDriver driver)
        {
            return driver.FindElements(RequestRows).SingleOrDefault(row =>
            {
                if (!row.Displayed)
                    return false;

                var cells = row.FindElements(By.TagName("td"));

                return cells.Count >= 6 &&
                       cells[1].Text.Trim() == title &&
                       cells[2].Text.Trim() == message &&
                       cells[3].Text.Trim() == recipient;
            });
        }

        string ReadStatus(IWebElement row) =>
            row.FindElements(By.TagName("td"))[4].Text.Trim();

        var request = _wait.Until(FindMatchingRow)!;
        var status = ReadStatus(request);

        if (status == finalStatus)
            return;

        if (status != expectedStatus)
        {
            throw new InvalidOperationException(
                $"Expected request for '{title}' to be {expectedStatus}, but found '{status}'.");
        }

        var button = _wait.Until(driver =>
            FindMatchingRow(driver)?.FindElements(actionButtonLocator)
                .SingleOrDefault())!;

        ((IJavaScriptExecutor)_driver).ExecuteScript(
            "arguments[0].scrollIntoView({block: 'center', inline: 'center'});",
            button);

        _wait.Until(driver =>
            FindMatchingRow(driver)?.FindElements(actionButtonLocator)
                .SingleOrDefault(element => element.Displayed && element.Enabled))!
            .Click();

        _wait.Until(driver =>
        {
            var row = FindMatchingRow(driver);
            return row is not null && ReadStatus(row) == finalStatus;
        });
    }
}