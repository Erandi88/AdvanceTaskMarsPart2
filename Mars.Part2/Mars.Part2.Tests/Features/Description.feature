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