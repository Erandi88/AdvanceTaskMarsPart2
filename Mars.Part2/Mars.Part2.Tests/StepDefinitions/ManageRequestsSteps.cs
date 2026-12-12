using Mars.Part2.Tests.Context;
using Mars.Part2.Tests.Pages;
using OpenQA.Selenium;
using Reqnroll;

namespace Mars.Part2.Tests.StepDefinitions;

[Binding]
public sealed class ManageRequestsSteps
{
    private readonly TestDataContext _testData;
    private readonly ReceivedRequestsPage _receivedRequests;
    private ReceivedRequestsPage.ReceivedRequestRow? _requestBeforeRefresh;
    private readonly ScenarioContext _scenario;
    private readonly SentRequestsPage _sentRequests;
    public ManageRequestsSteps(TestDataContext testData, ScenarioContext scenario)
    {
        _testData = testData;
        _receivedRequests = new ReceivedRequestsPage(scenario.Get<IWebDriver>());
        _sentRequests = new SentRequestsPage(scenario.Get<IWebDriver>());
        _scenario = scenario;
    }

    //View a pending exchange request before and after refresh

    [When("I open Received Requests")]
    public void WhenIOpenReceivedRequests()
    {
        _receivedRequests.Open();
    }

    [Then("exactly one received request should match the listing title, sender, and message")]
    public void ThenExactlyOneReceivedRequestShouldMatch()
    {
        /*var title = _testData.RequestListingTitle;
        var message = _testData.RequestMessage;*/

        Assert.That(_scenario.ContainsKey(ManageListingsSteps.SubmittedRequestKey),
            Is.True, "Expected the submission step to save the request details.");

        var (title, message) = _scenario.Get<(string Title, string Message)>(
            ManageListingsSteps.SubmittedRequestKey);

        Console.WriteLine("Title : "+title);

        Assert.That(title, Is.Not.Null.And.Not.Empty,
            "Expected the listing title from request setup.");
        Assert.That(message, Is.Not.Null.And.Not.Empty,
            "Expected the message Erandi submitted.");

        var matches = _receivedRequests.WaitForMatchingRequests(
            title!, "Erandi", message!);

        Assert.That(matches, Has.Length.EqualTo(1),
            $"Expected exactly one received request from Erandi for '{title}'.");

        _requestBeforeRefresh = matches[0];
    }

    [Then("that received request should have category {string}, status {string}, and type {string}")]
    public void ThenThatReceivedRequestShouldHaveDetails(
        string category, string status, string type)
    {
        var request = _requestBeforeRefresh
            ?? throw new InvalidOperationException("Verify the matching request first.");

        Assert.That(request.Category, Is.EqualTo(category));
        Assert.That(request.Status, Is.EqualTo(status));
        Assert.That(request.Type, Is.EqualTo(type));
    }

    [When("I refresh Received Requests")]
    public void WhenIRefreshReceivedRequests()
    {
        _receivedRequests.Refresh();
    }

    [Then("the same received request should appear exactly once with unchanged details")]
    public void ThenTheSameReceivedRequestShouldAppearExactlyOnceWithUnchangedDetails()
    {
        var before = _requestBeforeRefresh
            ?? throw new InvalidOperationException(
                "Verify the received request before refreshing.");

        var matches = _receivedRequests.WaitForMatchingRequests(
            before.Title, before.Sender, before.Message);

        Assert.That(matches, Has.Length.EqualTo(1),
            $"Expected exactly one request from '{before.Sender}' for '{before.Title}' after refresh.");

        Assert.That(matches[0], Is.EqualTo(before),
            "Expected the received request details to stay unchanged after refresh.");
    }

    //@P2_MR_RECEIVED_002 - Change status to Accept from Pending
    [When("I accept that received request")]
    public void WhenIAcceptThatReceivedRequest()
    {
        var request = _requestBeforeRefresh
            ?? throw new InvalidOperationException(
                "Verify the pending received request before accepting it.");

        _receivedRequests.AcceptRequest(request);
    }

    [Then("that received request should show {string} as its available action")]
    public void ThenThatReceivedRequestShouldShowAsItsAvailableAction(string action)
    {
        var request = _requestBeforeRefresh
            ?? throw new InvalidOperationException(
                "Verify the matching received request before checking its action.");

        _receivedRequests.WaitForRequestAction(request, action);
    }

    [Then("the same received request should appear exactly once with status {string} and its other details unchanged")]
    public void ThenTheSameReceivedRequestShouldHaveStatusAfterRefresh(string status)
    {
        var before = _requestBeforeRefresh
            ?? throw new InvalidOperationException(
                "Verify the pending request before accepting it.");

        var matches = _receivedRequests.WaitForMatchingRequests(
            before.Title, before.Sender, before.Message);

        Assert.That(matches, Has.Length.EqualTo(1),
            $"Expected exactly one received request for '{before.Title}' after refresh.");

        Assert.That(matches[0], Is.EqualTo(before with { Status = status }),
            $"Expected status '{status}' with all other request details unchanged.");
    }

    //decline request
    [When("I decline that received request")]
    public void WhenIDeclineThatReceivedRequest()
    {
        var request = _requestBeforeRefresh
            ?? throw new InvalidOperationException(
                "Verify the pending received request before declining it.");

        _receivedRequests.DeclineRequest(request);
    }

    [Then("that {string} received request should no longer offer {string} or {string}")]
    public void ThenThatReceivedRequestShouldNoLongerOffer(
    string expectedStatus, string firstAction, string secondAction)
    {
        var request = _requestBeforeRefresh
            ?? throw new InvalidOperationException(
                "Verify the matching received request before checking its actions.");

        var actions = _receivedRequests.ReadRequestActions(request, expectedStatus);

        Assert.That(actions, Does.Not.Contain(firstAction));
        Assert.That(actions, Does.Not.Contain(secondAction));
    }

    //View an accepted exchange request in Sent Requests before and after refresh

    [When("I open Sent Requests")]
    public void WhenIOpenSentRequests()
    {
        _sentRequests.Open();
    }

    [When("I refresh Sent Requests")]
    public void WhenIRefreshSentRequests()
    {
        _sentRequests.Refresh();
    }

    //Withdraw the request
    [When("I withdraw that sent request")]
    public void WhenIWithdrawThatSentRequest()
    {
        Assert.That(_scenario.ContainsKey(ManageListingsSteps.SubmittedRequestKey),
            Is.True, "Expected the submission step to save the request details.");

        var (title, message) = _scenario.Get<(string Title, string Message)>(
            ManageListingsSteps.SubmittedRequestKey);

        _sentRequests.WithdrawRequest(title, message, "Chamika");
    }

    [Then("that sent request should no longer offer {string}")]
    public void ThenThatSentRequestShouldNoLongerOffer(string action)
    {
        var (title, message) = _scenario.Get<(string Title, string Message)>(
            ManageListingsSteps.SubmittedRequestKey);

        /*var actions = _sentRequests.ReadWithdrawnRequestActions(
            title, message, "Chamika");*/
        var actions = _sentRequests.ReadRequestActions(
                         title, message, "Chamika", "Withdrawn");

        Assert.That(actions, Does.Not.Contain(action),
            $"Request '{title}' should no longer offer '{action}' after withdrawal.");
    }

    //Complete an accepted exchange request and verify it after refresh

    [When("I complete that received request")]
    public void WhenICompleteThatReceivedRequest()
    {
        var request = _requestBeforeRefresh
            ?? throw new InvalidOperationException(
                "Verify the matching received request before completing it.");

        _receivedRequests.CompleteRequest(request);
    }

    [When("I mark that sent request as completed")]
    public void WhenIMarkThatSentRequestAsCompleted()
    {
        Assert.That(_scenario.ContainsKey(ManageListingsSteps.SubmittedRequestKey),
            Is.True, "Expected the submission step to save the request details.");

        var (title, message) = _scenario.Get<(string Title, string Message)>(
            ManageListingsSteps.SubmittedRequestKey);

        _sentRequests.CompleteRequest(title, message, "Chamika");
    }

    [Then("that sent request should offer {string}")]
    public void ThenThatSentRequestShouldOffer(string action)
    {
        var (title, message) = _scenario.Get<(string Title, string Message)>(
            ManageListingsSteps.SubmittedRequestKey);

        var actions = _sentRequests.ReadRequestActions(
            title, message, "Chamika", "Completed", requiredAction: action);

        Assert.That(actions, Does.Contain(action),
            $"Expected the completed request for '{title}' to offer '{action}'.");
    }

    //Verify both accounts show Completed after requester confirmation

    [Then("that {string} received request should offer no actions")]
    public void ThenThatReceivedRequestShouldOfferNoActions(string status)
    {
        var request = _requestBeforeRefresh
            ?? throw new InvalidOperationException(
                "Verify the matching received request before checking its actions.");

        var actions = _receivedRequests.ReadRequestActions(request, status);

        Assert.That(actions, Is.Empty,
            $"Expected no available actions for '{request.Title}' with status '{status}'.");
    }
}