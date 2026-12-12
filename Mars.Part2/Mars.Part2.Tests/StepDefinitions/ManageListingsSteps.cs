using Mars.Part2.Tests.Context;
using Mars.Part2.Tests.Helpers;
using Mars.Part2.Tests.Hooks;
using Mars.Part2.Tests.Model;
using Mars.Part2.Tests.Pages;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using System;
using System.IO;
using System.Text.RegularExpressions;

namespace Mars.Part2.Tests.StepDefinitions;

[Binding]
public sealed class ManageListingsSteps
{
    private readonly ShareSkillPage _form;
    private readonly ManageListingsPage _listings;
    private readonly IWebDriver _driver;
    private readonly SearchListingsPage _search;
    private readonly ManageListingsPage listingDetailsPage;
    private readonly SentRequestsPage sentRequestsPage;
    private readonly ScenarioContext _scenario;
    private readonly TestDataContext _testData;
    private ShareSkillData? _expectedListing;
    private string? _listingTitle;
    private int _listingCountBeforeRename;
    private string? _updatedListingTitle;
    private string? _addedTag;
    private string? _firstListingTitle;
    private string? _secondListingTitle;
    internal const string SubmittedRequestKey = "SubmittedTradeRequest";

    public ManageListingsSteps(ScenarioContext scenario)
    {
        var driver = scenario.Get<IWebDriver>();

        _form = new ShareSkillPage(driver);
        _listings = new ManageListingsPage(driver);
        _search = new SearchListingsPage(driver);
        listingDetailsPage = new ManageListingsPage(driver);
        sentRequestsPage = new SentRequestsPage(driver);
        _testData = new TestDataContext();
        _scenario = scenario;
        _driver = driver;
        _scenario.Set<Action>(DeleteCreatedListing, BrowserHooks.ListingCleanupKey);
    }

    [Given("I have a listing created using {string}")]
    public void GivenIHaveAListingCreatedUsing(string fileName)
    {
        string filePath = Path.Combine(
            AppContext.BaseDirectory, "TestData", "ManageListings", fileName);

        var data = JsonReader.Read<ShareSkillData>(filePath);

        string suffix = Guid.NewGuid().ToString("N")[..8];
        string title = $"{data.Title} {suffix}";

        Assert.That(title.Length, Is.LessThanOrEqualTo(100),
            "The generated title must fit the listing title field.");

        _listings.Open();
        Assert.That(_listings.FindListingByTitle(title), Is.False,
            "The generated test title should not already exist.");

        _form.OpenShareSkill();
        _form.FillForm(data, title);

        // Track the listing before Save in case Mars saves it
        // but Selenium fails while waiting for confirmation.
        _expectedListing = data;
        _listingTitle = title;

        _form.ClickSave();
        _form.WaitForSaveToComplete();
    }

    [When("I open Manage Listings")]
    public void WhenIOpenManageListings()
    {
        _listings.Open();
    }

    [When("I click Edit for that listing")]
    public void WhenIClickEditForThatListing()
    {
        var title = _listingTitle
            ?? throw new InvalidOperationException("Create the test listing first.");

        _listings.OpenListingForEdit(title);
    }

    [Then("the Edit Listing form should open")]
    public void ThenTheEditListingFormShouldOpen()
    {
        Assert.That(_form.GetTitle(), Is.Not.Null.And.Not.Empty,
            "The Edit Listing form should open with a populated Title field.");
    }

    [Then("the form fields should match the saved listing details")]
    public void ThenTheFormFieldsShouldMatchTheSavedListingDetails()
    {
        AssertListingFormMatches(GetListingTitle());
    }

    //update only the title of existing list

    [Given("I record the current number of listings")]
    public void GivenIRecordTheCurrentNumberOfListings()
    {
        _listings.Open();
        _listingCountBeforeRename = _listings.GetAllListingTitles().Count();
    }

    [When("I change only the listing title and save")]
    public void WhenIChangeOnlyTheListingTitleAndSave()
    {
        string suffix = Guid.NewGuid().ToString("N")[..8];
        string updatedTitle = $"QA Renamed Listing {suffix}";

        _form.EnterTitle(updatedTitle);

        // Remember the new title before Save in case the save succeeds
        // but the wait for confirmation fails.
        _updatedListingTitle = updatedTitle;

        _form.ClickSave();
        _form.WaitForSaveToComplete();
    }

    [When("I refresh Manage Listings")]
    public void WhenIRefreshManageListings()
    {
        _listings.Open();
        _driver.Navigate().Refresh();
        _listings.Open();
    }

    [Then("the original listing title should no longer appear")]
    public void ThenTheOriginalListingTitleShouldNoLongerAppear()
    {
        string originalTitle = GetListingTitle();
        int matches = _listings.GetAllListingTitles()
            .Count(title => title == originalTitle);

        Assert.That(matches, Is.Zero,
            $"The original listing title '{originalTitle}' still appears after refresh.");
    }

    [Then("the updated listing title should appear exactly once")]
    public void ThenTheUpdatedListingTitleShouldAppearExactlyOnce()
    {
        string updatedTitle = _updatedListingTitle
            ?? throw new InvalidOperationException("Rename the test listing first.");

        int matches = _listings.GetAllListingTitles()
            .Count(title => title == updatedTitle);

        Assert.That(matches, Is.EqualTo(1),
            $"Expected exactly one listing titled '{updatedTitle}' after refresh.");
    }

    [Then("the number of listings should remain unchanged")]
    public void ThenTheNumberOfListingsShouldRemainUnchanged()
    {
        int actualCount = _listings.GetAllListingTitles().Count();

        Assert.That(actualCount, Is.EqualTo(_listingCountBeforeRename),
            "Renaming should not add or remove a listing.");
    }

    [When("I open the renamed listing for editing")]
    public void WhenIOpenTheRenamedListingForEditing()
    {
        _listings.OpenListingForEdit(GetUpdatedListingTitle());
    }

    [Then("the other form fields should match the original listing details")]
    public void ThenTheOtherFormFieldsShouldMatchTheOriginalListingDetails()
    {
        AssertListingFormMatches(GetUpdatedListingTitle());
    }

    // empty title
    [When("I clear the listing title and attempt to save")]
    public void WhenIClearTheListingTitleAndAttemptToSave()
    {
        _form.ClearTitle();

        Assert.That(_form.GetTitle(), Is.Empty,
            "The Title field must be empty before clicking Save.");

        _form.ClickSave();
    }

    [Then("I should see the listing validation message {string}")]
    public void ThenIShouldSeeTheListingValidationMessage(string expectedMessage)
    {
        Assert.That(_form.IsValidationMessageDisplayed(expectedMessage), Is.True,
            $"Expected Mars to display: '{expectedMessage}'.");
    }

    // cancel the valid changes
    [When("I enter a valid replacement title and cancel without saving")]
    public void WhenIEnterAValidReplacementTitleAndCancelWithoutSaving()
    {
        string suffix = Guid.NewGuid().ToString("N")[..8];
        string replacementTitle = $"QA Cancel Rename {suffix}";

        _form.EnterTitle(replacementTitle);

        Assert.That(_form.GetTitle(), Is.EqualTo(replacementTitle),
            "The replacement title should be present before clicking Cancel.");

        // If Mars saves it unexpectedly, cleanup can find it by this title.
        _updatedListingTitle = replacementTitle;

        _form.ClickCancel();
        _form.WaitForFormToClose();
    }

    [Then("the replacement listing title should not appear")]
    public void ThenTheReplacementListingTitleShouldNotAppear()
    {
        string replacementTitle = _updatedListingTitle
            ?? throw new InvalidOperationException("Enter a replacement title first.");

        Assert.That(_listings.GetAllListingTitles(), Does.Not.Contain(replacementTitle),
            "Cancelling should not save the replacement title.");
    }

    //Append a new tag
    
    [When("I add the tag {string} and save the listing")]
    public void WhenIAddTheTagAndSaveTheListing(string tag)
    {
        var original = _expectedListing
            ?? throw new InvalidOperationException("Create the test listing first.");

        Assert.That(original.Tags, Does.Not.Contain(tag),
            "Use a tag that is not already on the listing.");

        _form.AppendTag(tag);

        var expectedTags = original.Tags.Append(tag).ToArray();

        Assert.That(_form.GetTags(), Is.EquivalentTo(expectedTags),
            "Adding a tag should keep all original tags and add the new tag once.");

        _addedTag = tag;
        _form.ClickSave();
        _form.WaitForSaveToComplete();
    }

    [Then("the listing should contain its original tags and the new tag")]
    public void ThenTheListingShouldContainItsOriginalTagsAndTheNewTag()
    {
        var original = _expectedListing
            ?? throw new InvalidOperationException("Create the test listing first.");

        string addedTag = _addedTag
            ?? throw new InvalidOperationException("Add the new tag first.");

        var expectedTags = original.Tags.Append(addedTag).ToArray();

        

        Assert.That(_form.GetTags(), Is.EquivalentTo(expectedTags),
            "The saved listing should contain all original tags and the new tag exactly once.");
    }

    //update the credit amount
    [When("I change the credit amount to {string} and save the listing")]
    public void WhenIChangeTheCreditAmountAndSaveTheListing(string amount)
    {
        Assert.That(_form.GetSkillTrade(), Is.EqualTo("Credit"),
            "The listing must use Credit before updating the amount.");

        Assert.That(_form.GetCreditAmount(), Is.Not.EqualTo(amount),
            "The new credit amount must differ from the current amount.");

        _form.UpdateCreditAmount(amount);

        Assert.That(_form.GetCreditAmount(), Is.EqualTo(amount),
            "The credit field should contain the new amount before Save.");

        _form.ClickSave();
        _form.WaitForSaveToComplete();
    }

    [Then("the saved credit amount should be {string}")]
    public void ThenTheSavedCreditAmountShouldBe(string expectedAmount)
    {
        Assert.That(_form.GetSkillTrade(), Is.EqualTo("Credit"),
            "The listing should still use Credit after saving.");

        string actualAmount = _form.GetCreditAmount();

        Console.WriteLine("Actual amount : " + actualAmount);
        Console.WriteLine("Expected amount : " + expectedAmount);

        Assert.That(actualAmount, Is.EqualTo(expectedAmount),
            "The updated credit amount should persist after refresh.");
    }

    //10,000 characters
    [When("I paste a 10000-character title and save the listing")]
    public void WhenIPasteALongTitleAndSaveTheListing()
    {
        string suffix = Guid.NewGuid().ToString("N")[..8];
        string prefix = $"QA Long Edit {suffix} ";
        string pastedTitle = prefix + new string('A', 10_000 - prefix.Length);
        string expectedTitle = pastedTitle[..100];

        _form.PasteTitle(pastedTitle);

        Assert.That(_form.GetTitle(), Is.EqualTo(expectedTitle),
            "The Title field should keep exactly the first 100 pasted characters.");

        _updatedListingTitle = expectedTitle;

        _form.ClickSave();
        _form.WaitForSaveToComplete();
    }

    /* Mange Listing - View*/

    [When("I click View for that listing")]
    public void WhenIClickViewForThatListing()
    {
        _listings.OpenListingForView(GetListingTitle());
    }

    [Then("the listing details should show the saved title and full description")]
    public void ThenTheListingDetailsShouldShowTheSavedTitleAndFullDescription()
    {
        var expected = _expectedListing
            ?? throw new InvalidOperationException("Create the test listing first.");

        string expectedTitle = GetListingTitle();
        string actualTitle = _listings.GetViewedListingTitle();
        string actualDescription = _listings.GetViewedListingDescription();

        Assert.Multiple(() =>
        {
            Assert.That(actualTitle, Is.EqualTo(expectedTitle),
                "View should show the title of the selected listing.");

            Assert.That(actualDescription, Is.EqualTo(expected.Description),
                "View should show the full saved description.");
        });
    }

    //view the Skilled trade amount
    [Then("the Skills Trade section should show {string} credits per service")]
    public void ThenTheSkillsTradeSectionShouldShowCreditsPerService(string amount)
    {
        string actual = _listings.GetViewedSkillsTradeText();
        string pattern = $@"(?i)(?<![\d.]){Regex.Escape(amount)}\s*(?:credits?\s*)?(?:per\s+service|/\s*service\b)";

        Assert.That(actual, Does.Match(pattern),
            $"Expected {amount} credits per service in Skills Trade, but View showed '{actual}'.");
    }


    //view the skill exchange skill
    [Then("the Skills Trade section should show the saved exchange skill")]
    public void ThenTheSkillsTradeSectionShouldShowTheSavedExchangeSkill()
    {
        var expected = _expectedListing
            ?? throw new InvalidOperationException("Create the test listing first.");

        Assert.That(_listings.GetViewedSkillExchangeTags(),
            Is.EquivalentTo(expected.SkillExchangeTags),
            "Skills Trade should show exactly the skills the seller requested in exchange.");
    }

    //Cancel the Delete a record
    [Given("I have two listings created using {string}")]
    public void GivenIHaveTwoListingsCreatedUsing(string fileName)
    {
        GivenIHaveAListingCreatedUsing(fileName);
        _firstListingTitle = _listingTitle;

        GivenIHaveAListingCreatedUsing(fileName);
        _secondListingTitle = _listingTitle;
    }

    [When("I click Delete for the first listing")]
    public void WhenIClickDeleteForTheFirstListing()
    {
        var title = _firstListingTitle
            ?? throw new InvalidOperationException("Create the first test listing before clicking Delete.");

        _listings.OpenDeleteConfirmation(title);
    }

    [Then("the deletion confirmation should open")]
    public void ThenTheDeletionConfirmationShouldOpen()
    {
        var title = _firstListingTitle
            ?? throw new InvalidOperationException("Create the first test listing first.");

        _listings.WaitForDeleteConfirmation(title);
    }

    [When("I cancel the deletion")]
    public void WhenICancelTheDeletion()
    {
        _listings.CancelDeleteConfirmation();
    }

    [Then("the deletion confirmation should close")]
    public void ThenTheDeletionConfirmationShouldClose()
    {
        _listings.WaitForDeleteConfirmationToClose();
    }

    [Then("both listings should appear exactly once after refreshing Manage Listings")]
    public void ThenBothListingsShouldAppearExactlyOnceAfterRefreshingManageListings()
    {
        var firstTitle = _firstListingTitle
            ?? throw new InvalidOperationException("Create the first test listing first.");

        var secondTitle = _secondListingTitle
            ?? throw new InvalidOperationException("Create the second test listing first.");

        _driver.Navigate().Refresh();

        // Call your existing wait for Manage Listings to be ready here.

        var firstCount = _listings.CountListingsByTitle(firstTitle);
        var secondCount = _listings.CountListingsByTitle(secondTitle);

        Assert.Multiple(() =>
        {
            Assert.That(firstCount, Is.EqualTo(1),
                $"The selected listing '{firstTitle}' should still appear exactly once.");

            Assert.That(secondCount, Is.EqualTo(1),
                $"The other listing '{secondTitle}' should still appear exactly once.");
        });
    }

    // delete the exact record
    [When("I confirm the deletion")]
    public void WhenIConfirmTheDeletion()
    {
        var title = _firstListingTitle
            ?? throw new InvalidOperationException("Create the first test listing first.");

        _listings.ConfirmDelete(title);
    }

    [Then("only the second test listing should remain after refreshing Manage Listings")]
    public void ThenOnlyTheSecondTestListingShouldRemainAfterRefreshingManageListings()
    {
        var firstTitle = _firstListingTitle
            ?? throw new InvalidOperationException("Create the first test listing first.");

        var secondTitle = _secondListingTitle
            ?? throw new InvalidOperationException("Create the second test listing first.");

        _driver.Navigate().Refresh();

        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        wait.Until(driver =>
            driver.FindElements(By.XPath("//table/thead/tr/th[normalize-space()='Title']"))
                .Any(header => header.Displayed));

        var firstCount = _listings.CountListingsByTitle(firstTitle);
        var secondCount = _listings.CountListingsByTitle(secondTitle);

        Assert.Multiple(() =>
        {
            Assert.That(firstCount, Is.Zero,
                $"The selected listing '{firstTitle}' should be gone after refresh.");

            Assert.That(secondCount, Is.EqualTo(1),
                $"The other test listing '{secondTitle}' should still appear exactly once.");
        });
    }


    // Send a skill-trade request and verify it after refresh

    [Given("I open the seller's listing in Search")]
    public void GivenIOpenTheSellersListingInSearch()
    {
        Assert.That(_listingTitle, Is.Not.Null.And.Not.Empty,
            "Expected the seller's listing title from the setup step.");

        var searchPage = new SearchListingsPage(_driver);
        _search.SearchByTitle(_listingTitle!);
        _search.OpenListingByTitle(_listingTitle!);
    }


    private const string RequestMessage =
    "I would like help testing API responses in Postman. Please confirm your availability.";

    [When("I submit a skill-trade request with a valid message")]
    public void WhenISubmitASkillTradeRequestWithAValidMessage()
    {
        var listingDetailsPage = new ListingDetailsPage(_driver);

        listingDetailsPage.OpenTradeRequestConfirmation(RequestMessage);
        listingDetailsPage.ConfirmTradeRequest();

        _requestSubmitted = true;

        _scenario.Set(
         (Title: _listingTitle!, Message: RequestMessage),
         SubmittedRequestKey);

        Console.WriteLine("Title : " + _listingTitle);
    }

    [When("I open Sent Requests and refresh the page")]
    public void WhenIOpenSentRequestsAndRefreshThePage()
    {
        var sentRequestsPage = new SentRequestsPage(_driver);
        sentRequestsPage.OpenAndRefresh();
    }

    private (string Status, string Type)? _matchedRequest;

    [Then("exactly one request should match the listing title, message, and recipient")]
    public void ThenExactlyOneRequestShouldMatch()
    {
        Assert.That(_listingTitle, Is.Not.Null.And.Not.Empty,
            "Expected the listing title generated during setup.");

        var sentRequestsPage = new SentRequestsPage(_driver);
        var matches = sentRequestsPage.WaitForMatchingRequests(
            _listingTitle!, RequestMessage, "Chamika");

        Assert.That(matches, Has.Count.EqualTo(1),
            $"Expected exactly one sent request for '{_listingTitle}' to Chamika.");

        _matchedRequest = matches.Single();
    }

    [Then("that request should have status {string} and type {string}")]
    public void ThenThatRequestShouldHaveStatusAndType(string status, string type)
    {
        var request = _matchedRequest
            ?? throw new InvalidOperationException("Verify the matching request first.");

        Assert.That(request.Status, Is.EqualTo(status));
        Assert.That(request.Type, Is.EqualTo(type));
    }

    //Disable an active listing and verify that it disappears from Search
    [Given("exactly one search result matches the listing title and seller")]
    public void GivenExactlyOneSearchResultMatchesTheListingTitleAndSeller()
    {
        Assert.That(_listingTitle, Is.Not.Null.And.Not.Empty,
            "Expected the listing title generated during setup.");

        var title = _listingTitle!;
        const string seller = "Chamika Rama";

        _search.SearchByTitle(title);

        Assert.That(_search.WaitForMatchingListingCount(title, seller),
            Is.EqualTo(1),
            $"Expected exactly one search result for '{title}' by '{seller}'.");
    }

    [When("I turn off Active for that listing")]
    public void WhenITurnOffActiveForThatListing()
    {
        Assert.That(_listingTitle, Is.Not.Null.And.Not.Empty,
            "Expected the listing title generated during setup.");

        _listings.TurnOffActive(_listingTitle!);
    }

    [Then("I should see the listing notification {string}")]
    public void ThenIShouldSeeTheListingNotification(string expectedMessage)
    {
        _listings.WaitForListingNotification(expectedMessage);
    }

    [Then("that listing should appear exactly once in Manage Listings")]
    public void ThenThatListingShouldAppearExactlyOnceInManageListings()
    {
        Assert.That(_listingTitle, Is.Not.Null.And.Not.Empty,
            "Expected the listing title generated during setup.");

        var title = _listingTitle!;

        Assert.That(_listings.CountListingsByTitle(title), Is.EqualTo(1),
            $"Expected exactly one listing titled '{title}' after refresh.");
    }

    [Then("its Active switch should be off")]
    public void ThenItsActiveSwitchShouldBeOff()
    {
        Assert.That(_listingTitle, Is.Not.Null.And.Not.Empty,
            "Expected the listing title generated during setup.");

        var title = _listingTitle!;

        Assert.That(_listings.IsListingActive(title), Is.False,
            $"Expected the Active switch for '{title}' to stay off after refresh.");
    }

    [When("I search again for the same listing title")]
    public void WhenISearchAgainForTheSameListingTitle()
    {
        Assert.That(_listingTitle, Is.Not.Null.And.Not.Empty,
            "Expected the listing title generated during setup.");

        _search.SearchByTitle(_listingTitle!);
    }

    [Then("no search result should match the listing title and seller")]
    public void ThenNoSearchResultShouldMatchTheListingTitleAndSeller()
    {
        _search.WaitForNoResults(_listingTitle!);
    }

    //Enable record
    [When("I turn on Active for that listing")]
    public void WhenITurnOnActiveForThatListing()
    {
        Assert.That(_listingTitle, Is.Not.Null.And.Not.Empty,
            "Expected the listing title generated during setup.");

        _listings.TurnOnActive(_listingTitle!);
    }

    [Then("its Active switch should be on")]
    public void ThenItsActiveSwitchShouldBeOn()
    {
        Assert.That(_listingTitle, Is.Not.Null.And.Not.Empty,
            "Expected the listing title generated during setup.");

        var title = _listingTitle!;

        Assert.That(_listings.IsListingActive(title), Is.True,
            $"Expected the Active switch for '{title}' to stay on after refresh.");
    }

    [Then("exactly one search result should match the listing title and seller")]
    public void ThenExactlyOneSearchResultShouldMatchTheListingTitleAndSeller()
    {
        Assert.That(_listingTitle, Is.Not.Null.And.Not.Empty,
            "Expected the listing title generated during setup.");

        var title = _listingTitle!;
        const string seller = "Chamika Rama";

        Assert.That(_search.WaitForMatchingListingCount(title, seller),
            Is.EqualTo(1),
            $"Expected exactly one search result for '{title}' by '{seller}'.");
    }

    /* Helpers */
    private void AssertListingFormMatches(string expectedTitle)
    {
        var expected = _expectedListing
            ?? throw new InvalidOperationException("Create the test listing first.");

        Assert.Multiple(() =>
        {
            Assert.That(_form.GetTitle(), Is.EqualTo(expectedTitle), "Title");
            Assert.That(_form.GetDescription(), Is.EqualTo(expected.Description), "Description");
            Assert.That(_form.GetCategory(), Is.EqualTo(expected.Category), "Category");
            Assert.That(_form.GetSubcategory(), Is.EqualTo(expected.Subcategory), "Subcategory");
            Assert.That(_form.GetTags(), Is.EquivalentTo(expected.Tags), "Tags");
            Assert.That(_form.GetServiceType(), Is.EqualTo(expected.ServiceType), "Service type");
            Assert.That(_form.GetLocationType(), Is.EqualTo(expected.LocationType), "Location type");
            Assert.That(_form.GetSkillTrade(), Is.EqualTo(expected.SkillTrade), "Skill trade");
            Assert.That(_form.GetActiveStatus(), Is.EqualTo(expected.ActiveStatus), "Active status");

            if (expected.SkillTrade == "Credit")
            {
                Assert.That(_form.GetCreditAmount(),
                    Is.EqualTo(expected.CreditAmount), "Credit amount");
            }
            else if (expected.SkillTrade == "Skill-exchange")
            {
                Assert.That(_form.GetSkillExchangeTags(),
                    Is.EquivalentTo(expected.SkillExchangeTags), "Skill exchange tags");
            }
        });
    }

    private string GetUpdatedListingTitle()
    {
        return _updatedListingTitle
            ?? throw new InvalidOperationException("Rename the test listing first.");
    }

    private string GetListingTitle()
    {
        return _listingTitle
            ?? throw new InvalidOperationException("Create the test listing first.");
    }





    //[AfterScenario("manageListings", Order = 100)]
    /*private  void DeleteCreatedListing()
    {
        var titles = new[]
        {
        _updatedListingTitle,
        _listingTitle,
        _firstListingTitle,
        _secondListingTitle
    }
        .OfType<string>()
        .Where(title => !string.IsNullOrWhiteSpace(title))
        .Distinct(StringComparer.Ordinal).ToArray();

        if (titles.Length == 0)
        {
            return;
        }

        if (_scenario.ContainsKey(LoginSteps.RequesterSwitchStarted))
        {
            RestoreSellerSession();
        }

        foreach (var title in titles)
        {
            Console.WriteLine($"[Manage Listings cleanup] Checking '{title}'");

            DeleteTestListingIfPresent(title);

            Console.WriteLine($"[Manage Listings cleanup] Verified '{title}' is absent");
        }
    }*/

    private bool _requestSubmitted;
    private void DeleteCreatedListing()
    {
        var titles = new[]
        {
        _updatedListingTitle,
        _listingTitle,
        _firstListingTitle,
        _secondListingTitle
        }
        .OfType<string>()
        .Where(title => !string.IsNullOrWhiteSpace(title))
        .Distinct(StringComparer.Ordinal)
        .ToArray();

        if (titles.Length == 0)
        {
            return;
        }

        if (_scenario.ContainsKey(LoginSteps.RequesterSwitchStarted))
        {
            if (_requestSubmitted && _listingTitle is string requestTitle)
            {
                if (_scenario.ContainsKey(LoginSteps.SellerReturnStarted))
                {
                    RestoreRequesterSession();
                }

                CleanUpSubmittedRequest(requestTitle);
            }

            RestoreSellerSession();
        }

        foreach (var title in titles)
        {
            Console.WriteLine($"[Manage Listings cleanup] Checking '{title}'");

            DeleteTestListingIfPresent(title);

            Console.WriteLine($"[Manage Listings cleanup] Verified '{title}' is absent");
        }
    }

    private void CleanUpSubmittedRequest(string title)
    {
        const string sender = "Erandi";
        const string recipient = "Chamika";

        var sentRequests = new SentRequestsPage(_driver);
        sentRequests.OpenAndRefresh();

        var sentMatches = sentRequests.WaitForMatchingRequests(
            title, RequestMessage, recipient);

        Assert.That(sentMatches, Has.Count.EqualTo(1),
            $"Expected exactly one sent request for '{title}' during cleanup.");

        var status = sentMatches.Single().Status;

        switch (status)
        {
            case "Pending":
                sentRequests.WithdrawRequest(title, RequestMessage, recipient);
                Console.WriteLine($"[Cleanup] Request for '{title}' is withdrawn.");
                break;

            case "Accepted":
                RestoreSellerSession();

                var receivedRequests = new ReceivedRequestsPage(_driver);
                receivedRequests.Open();

                var receivedMatches = receivedRequests.WaitForMatchingRequests(
                    title, sender, RequestMessage);

                Assert.That(receivedMatches, Has.Length.EqualTo(1),
                    $"Expected exactly one received request for '{title}' during cleanup.");

                receivedRequests.CompleteRequest(receivedMatches[0]);

                RestoreRequesterSession();
                sentRequests.OpenAndRefresh();
                sentRequests.CompleteRequest(title, RequestMessage, recipient);

                Console.WriteLine($"[Cleanup] Request for '{title}' is completed.");
                break;

            case "Withdrawn":
            case "Completed":
            case "Declined":

                break;

            default:
                throw new InvalidOperationException(
                    $"Unexpected request status '{status}' for '{title}' during cleanup.");
        }
    }

    private void DeleteTestListingIfPresent(string title)
    {
        _listings.Open();
        _listings.DeleteListingIfExists(title);

        Assert.That(_listings.FindListingByTitle(title), Is.False,
            $"Cleanup should remove the test listing '{title}'.");
    }

    private void RestoreSellerSession()
    {
        var email = Environment.GetEnvironmentVariable("MARS_EMAIL");
        var password = Environment.GetEnvironmentVariable("MARS_PASSWORD");

        Assert.That(email, Is.Not.Null.And.Not.Empty, "MARS_EMAIL is not set.");
        Assert.That(password, Is.Not.Null.And.Not.Empty, "MARS_PASSWORD is not set.");

        var loginPage = new LoginPage(_scenario.Get<IWebDriver>());
        loginPage.SignOutIfSignedIn();
        loginPage.Login(email!, password!);

        Assert.That(loginPage.IsLoggedInSuccessfully(), Is.True,
            "Expected Chamika's session before deleting the test listing.");
    }

    private void RestoreRequesterSession()
    {
        var email = Environment.GetEnvironmentVariable("MARS_REQUESTER_EMAIL");
        var password = Environment.GetEnvironmentVariable("MARS_REQUESTER_PASSWORD");

        Assert.That(email, Is.Not.Null.And.Not.Empty, "MARS_REQUESTER_EMAIL is not set.");
        Assert.That(password, Is.Not.Null.And.Not.Empty, "MARS_REQUESTER_PASSWORD is not set.");

        var loginPage = new LoginPage(_driver);
        loginPage.SignOutIfSignedIn();
        loginPage.Login(email!, password!);

        Assert.That(loginPage.IsLoggedInSuccessfully(), Is.True,
            "Expected Erandi to be signed in before withdrawing the test request.");
    }

    /*The Given prepares a listing. It saves the generated title in _listingTitle before clicking Save. 
    If Mars saves the listing but Selenium times out waiting for confirmation, cleanup still knows which title to look for.
    
    The scenario performs its action. A prefill test only opens Edit, so _updatedListingTitle stays null. 
    A rename test stores the new title in _updatedListingTitle before clicking Save. _listingTitle still holds the original 
    title.
    
    The hook checks the titles it knows about. is string updatedTitle means “if this field isn’t null, put its value in the 
    local variable updatedTitle.” If there is no updated title, the hook skips that block.

    The helper opens Manage Listings, deletes an exact match if present, and verifies it’s gone. If the listing is 
    already absent, there’s nothing to delete.*/
}