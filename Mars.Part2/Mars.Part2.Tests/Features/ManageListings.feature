Feature: Manage Listings

Background:
    Given I am signed in to Mars

@manageListings @positive @Edit
Scenario: Open a selected listing with its saved details prefilled
    Given I have a listing created using "EditListingPrefill.json"
    When I open Manage Listings
    And I click Edit for that listing
    Then the Edit Listing form should open
    And the form fields should match the saved listing details

@manageListings @positive @Update
Scenario: Update only the title of an existing listing
    Given I have a listing created using "EditListingPrefill.json"
    And I record the current number of listings
    When I click Edit for that listing
    And I change only the listing title and save
    And I refresh Manage Listings
    Then the original listing title should no longer appear
    And the updated listing title should appear exactly once
    And the number of listings should remain unchanged
    When I open the renamed listing for editing
    Then the other form fields should match the original listing details

@manageListings @negative @Update
Scenario: Reject an update with an empty listing title
    Given I have a listing created using "EditListingPrefill.json"
    And I record the current number of listings
    When I click Edit for that listing
    And I clear the listing title and attempt to save
    Then I should see the listing validation message "Please type a Title."
    When I refresh Manage Listings
    Then the number of listings should remain unchanged
    When I click Edit for that listing
    Then the form fields should match the saved listing details

@manageListings @Update
Scenario: Cancel a valid change to a listing title
    Given I have a listing created using "EditListingPrefill.json"
    And I record the current number of listings
    When I click Edit for that listing
    And I enter a valid replacement title and cancel without saving
    And I refresh Manage Listings
    Then the replacement listing title should not appear
    And the number of listings should remain unchanged
    When I click Edit for that listing
    Then the form fields should match the saved listing details

@manageListings @positive @Update
Scenario: Add a tag without replacing the original listing tags
    Given I have a listing created using "EditListingPrefill.json"
    And I record the current number of listings
    When I click Edit for that listing
    And I add the tag "RegressionTesting" and save the listing
    And I refresh Manage Listings
    Then the number of listings should remain unchanged
    When I click Edit for that listing
    Then the listing should contain its original tags and the new tag

@manageListings @positive @Update
Scenario: Update the credit amount on an existing listing
    Given I have a listing created using "EditListingPrefill.json"
    And I record the current number of listings
    When I click Edit for that listing
    And I change the credit amount to "10" and save the listing
    And I refresh Manage Listings
    Then the number of listings should remain unchanged
    When I click Edit for that listing
    Then the saved credit amount should be "10"

@manageListings @Update
Scenario: Limit a pasted listing title to 100 characters
    Given I have a listing created using "EditListingPrefill.json"
    And I record the current number of listings
    When I click Edit for that listing
    And I paste a 10000-character title and save the listing
    And I refresh Manage Listings
    Then the original listing title should no longer appear
    And the updated listing title should appear exactly once
    And the number of listings should remain unchanged
    When I open the renamed listing for editing
    Then the other form fields should match the original listing details

@manageListings @positive @view
Scenario: View the selected listing's saved title and full description
    Given I have a listing created using "EditListingPrefill.json"
    When I open Manage Listings
    And I click View for that listing
    Then the listing details should show the saved title and full description

@manageListings @view @knownDefect
Scenario: Show the saved credit amount per service when viewing a Credit listing
    Given I have a listing created using "EditListingPrefill.json"
    When I open Manage Listings
    And I click Edit for that listing
    Then the saved credit amount should be "5"
    When I open Manage Listings
    And I click View for that listing
    Then the Skills Trade section should show "5" credits per service

@manageListings @positive @view
Scenario: View the offered service and the requested exchange skill
    Given I have a listing created using "ViewSkillExchangeListing.json"
    When I open Manage Listings
    And I click View for that listing
    Then the listing details should show the saved title and full description
    And the Skills Trade section should show the saved exchange skill

@manageListings @positive @delete
Scenario: Cancel deleting a selected listing
    Given I have two listings created using "EditListingPrefill.json"
    When I open Manage Listings
    And I click Delete for the first listing
    Then the deletion confirmation should open
    When I cancel the deletion
    Then the deletion confirmation should close
    And both listings should appear exactly once after refreshing Manage Listings

@manageListings @positive @delete
Scenario: Confirm deletion removes only the selected listing
    Given I have two listings created using "EditListingPrefill.json"
    When I open Manage Listings
    And I click Delete for the first listing
    Then the deletion confirmation should open
    When I confirm the deletion
    Then the deletion confirmation should close
    And only the second test listing should remain after refreshing Manage Listings

@manageListings @sendRequest @positive @P2_ML_REQ_001
Scenario: Send a skill-trade request and verify it after refresh
  Given I have a listing created using "ActiveListing.json"
  And I switch to the requester account
  And I open the seller's listing in Search
  When I submit a skill-trade request with a valid message
  And I open Sent Requests and refresh the page
  Then exactly one request should match the listing title, message, and recipient
  And that request should have status "Pending" and type "Exchange"

 @manageListings @positive @P2_ML_TOGGLE_001
Scenario: Disable an active listing and verify that it disappears from Search
    Given I have a listing created using "ActiveListing.json"
    And exactly one search result matches the listing title and seller
    When I open Manage Listings
    And I turn off Active for that listing
    Then I should see the listing notification "Service has been deactivated"
    When I refresh Manage Listings
    Then that listing should appear exactly once in Manage Listings
    And its Active switch should be off
    When I search again for the same listing title
    Then no search result should match the listing title and seller

@manageListings @positive @P2_ML_TOGGLE_002
Scenario: Reactivate a disabled listing and verify it reappears in Search
    Given I have a listing created using "ActiveListing.json"
    When I open Manage Listings
    And I turn off Active for that listing
    Then its Active switch should be off

    When I turn on Active for that listing
    Then I should see the listing notification "Service has been activated"

    When I refresh Manage Listings
    Then that listing should appear exactly once in Manage Listings
    And its Active switch should be on

    When I search again for the same listing title
    Then exactly one search result should match the listing title and seller