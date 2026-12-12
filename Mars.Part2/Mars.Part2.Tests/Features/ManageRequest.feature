Feature: Manage Requests

Background:
    Given I am signed in to Mars

@manageRequests @receivedRequests @positive @P2_MR_RECEIVED_001
Scenario: View a pending exchange request before and after refresh
    Given I have a listing created using "ActiveListing.json"
    And I switch to the requester account
    And I open the seller's listing in Search
    When I submit a skill-trade request with a valid message
    And I switch back to the seller account
    And I open Received Requests
    Then exactly one received request should match the listing title, sender, and message
    And that received request should have category "Test Automation", status "Pending", and type "Exchange"
    When I refresh Received Requests
    Then the same received request should appear exactly once with unchanged details

@manageRequests @receivedRequests @positive @P2_MR_RECEIVED_002
Scenario: Accept a pending exchange request and verify it after refresh
    Given I have a listing created using "ActiveListing.json"
    And I switch to the requester account
    And I open the seller's listing in Search
    When I submit a skill-trade request with a valid message
    And I switch back to the seller account
    And I open Received Requests
    Then exactly one received request should match the listing title, sender, and message
    And that received request should have category "Test Automation", status "Pending", and type "Exchange"
    When I accept that received request
    Then that received request should show "Complete" as its available action
    When I refresh Received Requests
    Then the same received request should appear exactly once with status "Accepted" and its other details unchanged

@manageRequests @receivedRequests @positive @P2_MR_RECEIVED_003
Scenario: Decline a pending exchange request and verify the decision on both accounts
    Given I have a listing created using "ActiveListing.json"
    And I switch to the requester account
    And I open the seller's listing in Search
    When I submit a skill-trade request with a valid message
    And I switch back to the seller account
    And I open Received Requests
    Then exactly one received request should match the listing title, sender, and message
    And that received request should have category "Test Automation", status "Pending", and type "Exchange"

    When I decline that received request
    And I refresh Received Requests
    Then the same received request should appear exactly once with status "Declined" and its other details unchanged
    And that "Declined" received request should no longer offer "Accept" or "Decline"

    When I switch back to the requester account
    And I open Sent Requests and refresh the page
    Then exactly one request should match the listing title, message, and recipient
    And that request should have status "Declined" and type "Exchange"

@manageRequests @sentRequests @positive @P2_MR_SENT_001
Scenario: View an accepted exchange request in Sent Requests before and after refresh
    Given I have a listing created using "ActiveListing.json"
    And I switch to the requester account
    And I open the seller's listing in Search
    When I submit a skill-trade request with a valid message
    And I switch back to the seller account
    And I open Received Requests
    Then exactly one received request should match the listing title, sender, and message
    And that received request should have category "Test Automation", status "Pending", and type "Exchange"

    When I accept that received request
    Then that received request should show "Complete" as its available action

    When I switch back to the requester account
    And I open Sent Requests
    Then exactly one request should match the listing title, message, and recipient
    And that request should have status "Accepted" and type "Exchange"

    When I refresh Sent Requests
    Then exactly one request should match the listing title, message, and recipient
    And that request should have status "Accepted" and type "Exchange"


@manageRequests @sentRequests @positive @P2_MR_SENT_002
Scenario: Withdraw a pending request and verify the status on both accounts
    Given I have a listing created using "ActiveListing.json"
    And I switch to the requester account
    And I open the seller's listing in Search
    When I submit a skill-trade request with a valid message
    And I open Sent Requests
    Then exactly one request should match the listing title, message, and recipient
    And that request should have status "Pending" and type "Exchange"

    When I withdraw that sent request
    And I refresh Sent Requests
    Then exactly one request should match the listing title, message, and recipient
    And that request should have status "Withdrawn" and type "Exchange"
    And that sent request should no longer offer "Withdraw"

    When I switch back to the seller account
    And I open Received Requests
    Then exactly one received request should match the listing title, sender, and message
    And that received request should have category "Test Automation", status "Withdrawn", and type "Exchange"
    And that "Withdrawn" received request should no longer offer "Accept" or "Decline"

@manageRequests @completeRequests @positive @P2_MR_COMPLETE_001
Scenario: Complete an accepted exchange request and verify it after refresh
    Given I have a listing created using "ActiveListing.json"
    And I switch to the requester account
    And I open the seller's listing in Search
    When I submit a skill-trade request with a valid message
    And I switch back to the seller account
    And I open Received Requests
    Then exactly one received request should match the listing title, sender, and message
    And that received request should have category "Test Automation", status "Pending", and type "Exchange"

    When I accept that received request
    Then that received request should show "Complete" as its available action
    When I complete that received request
    And I switch back to the requester account
    And I open Sent Requests
    Then exactly one request should match the listing title, message, and recipient
    And that request should have status "Accepted" and type "Exchange"

    When I mark that sent request as completed
    Then exactly one request should match the listing title, message, and recipient
    And that request should have status "Completed" and type "Exchange"
    And that sent request should offer "Review"

    When I refresh Sent Requests
    Then exactly one request should match the listing title, message, and recipient
    And that request should have status "Completed" and type "Exchange"
    And that sent request should offer "Review"


@manageRequests @completeRequests @positive @P2_MR_COMPLETE_002
Scenario: Verify both accounts show Completed after requester confirmation
    Given I have a listing created using "ActiveListing.json"
    And I switch to the requester account
    And I open the seller's listing in Search
    When I submit a skill-trade request with a valid message
    And I switch back to the seller account
    And I open Received Requests
    Then exactly one received request should match the listing title, sender, and message
    And that received request should have category "Test Automation", status "Pending", and type "Exchange"

    When I accept that received request
    Then that received request should show "Complete" as its available action
    When I complete that received request
    And I switch back to the requester account
    And I open Sent Requests
    Then exactly one request should match the listing title, message, and recipient
    And that request should have status "Accepted" and type "Exchange"

    When I mark that sent request as completed
    Then exactly one request should match the listing title, message, and recipient
    And that request should have status "Completed" and type "Exchange"
    And that sent request should offer "Review"

    When I refresh Sent Requests
    Then exactly one request should match the listing title, message, and recipient
    And that request should have status "Completed" and type "Exchange"
    And that sent request should offer "Review"

    When I switch back to the seller account
    And I open Received Requests
    And I refresh Received Requests
    Then exactly one received request should match the listing title, sender, and message
    And that received request should have category "Test Automation", status "Completed", and type "Exchange"
    And that "Completed" received request should offer no actions

