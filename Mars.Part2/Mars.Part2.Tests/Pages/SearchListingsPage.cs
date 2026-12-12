using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Mars.Part2.Tests.Pages;

public class SearchListingsPage
{
    private readonly WebDriverWait _wait;

    private static readonly By SearchInput =
        By.CssSelector("input[placeholder='Search skills']");
    private static readonly By ListingLinks = By.CssSelector("a.service-info");

    private static readonly By ResultCards = By.CssSelector("div.ui.card");
    private static readonly By ResultTitle = By.CssSelector("a.service-info");
    private static readonly By ResultSeller = By.CssSelector("a.seller-info");

    private static readonly By NoResultsMessage = By.XPath(
    "//*[normalize-space(.)='No results found, please select a new category!']");

    public SearchListingsPage(IWebDriver driver)
    {
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
    }

    public void SearchByTitle(string title)
    {
        var input = _wait.Until(driver =>
            driver.FindElements(SearchInput)
                .FirstOrDefault(element => element.Displayed && element.Enabled))!;

        input.Clear();
        input.SendKeys(title);
        input.SendKeys(Keys.Enter);
    }

    public void OpenListingByTitle(string title)
    {
        var listingLink = _wait.Until(driver =>
            driver.FindElements(ListingLinks)
                .FirstOrDefault(link => link.Displayed && link.Text.Trim() == title))!;

        listingLink.Click();
    }

    //find card count which matches the title
    public int WaitForMatchingListingCount(string title, string seller)
    {
        var matches = _wait.Until(driver =>
        {
            var matchingCards = driver.FindElements(ResultCards)
                .Where(card => card.Displayed &&
                    card.FindElements(ResultTitle)
                        .Any(link => link.Text.Trim() == title) &&
                    card.FindElements(ResultSeller)
                        .Any(link => link.Text.Trim() == seller))
                .ToArray();

            return matchingCards.Length > 0 ? matchingCards : null;
        })!;

        Console.WriteLine("Matching listing count "+matches.Length);
        return matches.Length;
    }

    public void WaitForNoResults(string title)
    {
        var previousMessage = _wait.Message;

        try
        {
            _wait.Message = $"Expected Search to report no results for '{title}'.";

            _wait.Until(driver =>
                driver.FindElements(NoResultsMessage)
                    .Any(element => element.Displayed));
        }
        finally
        {
            _wait.Message = previousMessage;
        }
    }
}