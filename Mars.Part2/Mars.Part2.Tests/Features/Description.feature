Feature: Profile description

Background:
    Given I am signed in to Mars

@description @positive
Scenario: Save a valid profile description
    Given I remember my current profile description
    When I update my profile description using "UpdateValidDescription.json"
    Then my profile description should match the submitted text
    When I refresh the profile
    Then my profile description should match the submitted text

@description @positive
Scenario: Edit an existing profile description
    Given I remember my current profile description
    And my profile already has a description
    When I update my profile description using "EditExistingDescription.json"
    And I refresh the profile
    Then my profile description should match the submitted text

@description @positive
Scenario: Save a description that starts with a digit
    Given I remember my current profile description
    When I update my profile description using "DescriptionStartsWithDigit.json"
    And I refresh the profile
    Then my profile description should match the submitted text

@description
Scenario: Refresh the profile while editing a description
    Given I remember my current profile description
    And my profile already has a description
    When I enter an unsaved description using "UnsavedDescription.json"
    And I refresh the profile
    Then my profile description should match the original text

@description @positive
Scenario Outline: Save a description of exactly <length> characters
    Given I remember my current profile description
    When I update my profile description with exactly <length> characters
    And I refresh the profile
    Then my profile description should match the submitted text

    Examples:
      | length |
      | 599    |
      | 600    |

@description @boundry
Scenario: Block the 601st character in the Description field
    Given I remember my current profile description
    When I enter exactly 600 characters into the Description field without saving
    And I attempt to type "Z" as the 601st character
    Then the Description field should still contain the original 600 characters
    When I refresh the profile
    Then my profile description should match the original text

@description
Scenario: Limit a pasted description to 600 characters
    Given I remember my current profile description
    When I paste a 601-character description into the empty Description field
    Then the Description field should contain only the first 600 pasted characters
    When I refresh the profile
    Then my profile description should match the original text

@description @negative
Scenario: Reject an empty description over an existing description
    Given I remember my current profile description
    And my profile already has a description
    When I attempt to save an empty description
    Then the description validation message "Please, a description is required" should appear
    And the Description editor should remain open
    When I refresh the profile
    Then my profile description should match the original text

@description @negative
Scenario: Reject replacing a saved description with five spaces
    Given I remember my current profile description
    And my profile already has a description
    When I attempt to replace the description with 5 spaces
    Then the description validation message "First character can only be digit or letters" should appear
    When I refresh the profile
    Then my profile description should match the original text

@description @negative
Scenario: Reject a description starting with #
    Given I remember my current profile description
    And my profile already has a description
    When I attempt to save a description using "DescriptionStartsWithHash.json"
    Then the description validation message "First character can only be digit or letters" should appear
    When I refresh the profile
    Then my profile description should match the original text