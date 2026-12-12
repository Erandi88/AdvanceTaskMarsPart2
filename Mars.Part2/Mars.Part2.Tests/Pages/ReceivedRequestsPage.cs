using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Mars.Part2.Tests.Pages;

public sealed class ReceivedRequestsPage
{
    private readonly WebDriverWait _wait;
    private readonly IWebDriver _driver;

    private static readonly By ManageRequestsDropdown = By.XPath(
        "//div[contains(@class, 'dropdown')]" +
        "[text()[normalize-space(.)='Manage Requests']]");

    private static readonly By ReceivedRequestsLink =
        By.CssSelector("a[href='/Home/ReceivedRequest']");

    private static readonly By RequestRows =
    By.CssSelector("table.sortableHeader > tbody > tr");

    

    public ReceivedRequestsPage(IWebDriver driver)
    {
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
        _driver = driver;
    }

    public void Open()
    {
        _wait.Until(driver => driver.FindElements(ManageRequestsDropdown)
            .FirstOrDefault(element => element.Displayed))!.Click();

        _wait.Until(driver => driver.FindElements(ReceivedRequestsLink)
            .FirstOrDefault(link => link.Displayed))!.Click();

        _wait.Until(driver =>
            new Uri(driver.Url).AbsolutePath == "/Home/ReceivedRequest");
    }

    public sealed record ReceivedRequestRow(
        string Category, string Title, string Message, string Sender, string Status, string Type);

    public ReceivedRequestRow[] WaitForMatchingRequests(
        string title, string sender, string message)
    {
        return _wait.Until(driver =>
        {
            var matches = driver.FindElements(RequestRows)
                .Where(row => row.Displayed)
                .Select(row => row.FindElements(By.TagName("td")))
                .Where(cells => cells.Count >= 6 &&
                    cells[1].Text.Trim() == title &&
                    cells[2].Text.Trim() == message &&
                    cells[3].Text.Trim() == sender)
                .Select(cells => new ReceivedRequestRow(
                    Category: cells[0].Text.Trim(),
                    Title: cells[1].Text.Trim(),
                    Message: cells[2].Text.Trim(),
                    Sender: cells[3].Text.Trim(),
                    Status: cells[4].Text.Trim(),
                    Type: cells[5].Text.Trim()))
                .ToArray();

            Console.WriteLine(matches.Length);
            return matches.Length > 0 ? matches : null;

        })!;
    }

    public void Refresh()
    {
        _driver.Navigate().Refresh();
    }

    private void ClickRequestAction(ReceivedRequestRow request, string expectedStatus, string action)
    {
        var row = _wait.Until(driver =>
            driver.FindElements(RequestRows)
                .Where(candidate => candidate.Displayed)
                .SingleOrDefault(candidate =>
                {
                    var cells = candidate.FindElements(By.TagName("td"));

                    return cells.Count >= 6 &&
                           cells[1].Text.Trim() == request.Title &&
                           cells[2].Text.Trim() == request.Message &&
                           cells[3].Text.Trim() == request.Sender;
                }))!;

        var status = row.FindElements(By.TagName("td"))[4].Text.Trim();

        if (status != expectedStatus)
        {
            throw new InvalidOperationException(
                $"Expected '{request.Title}' to be {expectedStatus}, but found '{status}'.");
        }

        /*var actionButton = row.FindElements(By.TagName("button"))
            .Single(button => button.Text.Trim() == action);*/
        var actionButton = row.FindElement(
            By.XPath($".//button[normalize-space(.)='{action}']"));

        ((IJavaScriptExecutor)_driver).ExecuteScript(
            "arguments[0].scrollIntoView({block: 'center', inline: 'center'});",
            actionButton);

        _wait.Until(_ => actionButton.Displayed && actionButton.Enabled);
        actionButton.Click();

    }

    public void AcceptRequest(ReceivedRequestRow request)
    {
        ClickRequestAction(request, "Pending", "Accept");
    }

    public void CompleteRequest(ReceivedRequestRow request)
    {
        ClickRequestAction(request, "Accepted", "Complete");
    }

    public void DeclineRequest(ReceivedRequestRow request)
    {
        ClickRequestAction(request, "Pending", "Decline");
    }

    public void WaitForRequestAction(ReceivedRequestRow request, string action)
    {
        _wait.Until(driver =>
        {
            try
            {
                return driver.FindElements(RequestRows).Any(row =>
                {
                    if (!row.Displayed)
                        return false;

                    var cells = row.FindElements(By.TagName("td"));

                    return cells.Count >= 8 &&
                           cells[1].Text.Trim() == request.Title &&
                           cells[2].Text.Trim() == request.Message &&
                           cells[3].Text.Trim() == request.Sender &&
                           cells[7].FindElements(By.TagName("button")).Any(button =>
                               button.Displayed &&
                               button.Enabled &&
                               button.Text.Trim() == action);
                });
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
        });
    }

    public string[] ReadRequestActions( ReceivedRequestRow request, string expectedStatus)
    {
        return _wait.Until(driver =>
        {
            try
            {
                var row = driver.FindElements(RequestRows)
                    .SingleOrDefault(candidate =>
                    {
                        var cells = candidate.FindElements(By.TagName("td"));

                        return candidate.Displayed &&
                               cells.Count >= 8 &&
                               cells[1].Text.Trim() == request.Title &&
                               cells[2].Text.Trim() == request.Message &&
                               cells[3].Text.Trim() == request.Sender &&
                               cells[4].Text.Trim() == expectedStatus;
                    });

                if (row is null)
                    return null;

                return row.FindElements(By.CssSelector("td:last-child button"))
                    .Where(button => button.Displayed)
                    .Select(button => button.Text.Trim())
                    .ToArray();
            }
            catch (StaleElementReferenceException)
            {
                return null;
            }
        })!;
    }
}