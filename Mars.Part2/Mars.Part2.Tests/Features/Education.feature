Feature: Profile education

  Background:
    Given I am signed in to Mars
    And I am on the Education tab

  Scenario: Cancel adding an education record to an empty profile
    Given my profile has no education records
    When I select Add New
    And I cancel without saving
    Then the education form should close
    And the education list should remain empty

  @education @positive @P2_EDU_001
  Scenario: Add a valid education record and keep it after refresh
    Given no education record matches the details in "AddValidEducation.json"
    And I record the current education count
    When I add an education record using "AddValidEducation.json"
    Then the education count should be one more than the original count
    And exactly one education record should match the details in "AddValidEducation.json"
    When I refresh the profile and reopen the Education tab
    Then the education count should be one more than the original count
    And exactly one education record should match the details in "AddValidEducation.json"

@education @positive
Scenario: Add a second education record
    Given an education record exists using "AddValidEducation.json"
    And I record the current education count
    When I add a second education record using "AddSecondEducation.json"
    Then the education count should be one more than the original count
    When I refresh the profile and reopen the Education tab
    Then the education count should be one more than the original count
    And both education records should still be displayed exactly once

@education @negative @P2_EDU_002
Scenario: Reject a duplicate education record
    Given my Education list contains only the record in "DuplicateEducation.json"
    When I attempt to add an education record using "DuplicateEducation.json"
    Then a duplicate education validation message should appear
    And the education count should be 1
    When I cancel without saving
    And I refresh the profile and reopen the Education tab
    Then the education count should be 1
    And exactly one education record should match the details in "DuplicateEducation.json"

@education @negative
Scenario Outline: Reject an education record when <field> is missing
    Given I record the current education count
    When I submit an education record using "<fileName>"
    Then the Education validation message "Please enter all the fields" should appear
    And the Education form should remain open
    And the education count should remain unchanged
    When I cancel without saving
    And I refresh the profile and reopen the Education tab
    Then the education count should remain unchanged

    Examples:
      | field           | fileName                                |
      | University      | MissingUniversityEducation.json         |
      | Country         | MissingCountryEducation.json            |
      | Title           | MissingTitleEducation.json              |
      | Degree          | MissingDegreeEducation.json             |
      | Graduation Year | MissingGraduationYearEducaotin.json     |

@education @negative
Scenario Outline: Reject an education record when a field contains only spaces
    Given I record the current education count
    When I attempt to add an education record using "<fileName>"
    Then the Education validation message "Education information was invalid" should appear
    And the education count should remain unchanged
    When I refresh the profile and reopen the Education tab
    Then the education count should remain unchanged

    Examples:
      | fileName                       |
      | SpacesOnlyUniversityEducation.json |
      | SpacesOnlyDegreeEducation.json     |

@education @positive
Scenario: Save an education record with a 10,000-character university name
    Given I have valid education details from "LongUniversityEducation.json"
    And the university name is exactly 10000 characters long
    When I add the education record
    Then the Education success message "Education has been added" should appear
    When I refresh the profile and reopen the Education tab
    Then exactly one education record should match the submitted details

@education @positive
Scenario: Delete an existing education record
    Given an education record exists using "DeleteEducation.json"
    And I record the current education count
    When I delete that education record
    Then the education count should be one less than the original count
    And the deleted education record should no longer be displayed
    When I refresh the profile and reopen the Education tab
    Then the education count should be one less than the original count
    And the deleted education record should no longer be displayed

@education @positive
Scenario: Delete the last remaining education record
    Given my profile has no education records
    And an education record exists using "DeleteLastEducation.json"
    And I record the current education count
    When I delete that education record
    Then the education count should be one less than the original count
    When I refresh the profile and reopen the Education tab
    Then the education count should be one less than the original count


    