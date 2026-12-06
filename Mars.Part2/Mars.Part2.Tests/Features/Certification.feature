Feature: Profile certifications

Background:
    Given I am signed in to Mars
    And I am on the Certifications tab

@certification @positive
Scenario: Add a valid certification and keep it after refresh
    Given no certification record matches the details in "AddValidCertification.json"
    When I add a certification record using "AddValidCertification.json"
    Then exactly one certification record should match the submitted details
    When I refresh the profile and reopen the Certifications tab
    Then exactly one certification record should match the submitted details

@certification @positive
Scenario: Add a second certification
    Given no certification record matches the details in "AddValidCertification.json"
    And no certification record matches the details in "AddSecondCertification.json"
    When I add a certification record using "AddValidCertification.json"
    Then exactly one certification record should match the submitted details
    When I add a second certification record using "AddSecondCertification.json"
    Then both certification records should still be displayed exactly once
    When I refresh the profile and reopen the Certifications tab
    Then both certification records should still be displayed exactly once

@certification @positive
Scenario: Keep certification row controls visible with a 10000-character certificate name
    Given I have valid certification details from "LongCertificateName.json"
    And the certificate name is exactly 10000 characters long
    When I add the prepared certification
    Then exactly one certification record should match the submitted details
    When I refresh the profile and reopen the Certifications tab
    Then the saved certificate name should exactly match the submitted name

@certification
Scenario: Cancel a completed Add New certification form
    Given I record the current certification count
    When I fill in the Add New certification form using "CancelCertification.json"
    And I cancel the certification form without saving
    Then the certification form should close
    And the certification count should remain unchanged
    When I refresh the profile and reopen the Certifications tab
    Then the certification count should remain unchanged

@certification @positive @Delete
Scenario: Delete one certification from a profile containing multiple records
    Given no certification record matches the details in "AddValidCertification.json"
    And no certification record matches the details in "AddSecondCertification.json"
    When I add a certification record using "AddValidCertification.json"
    Then exactly one certification record should match the submitted details
    When I add a second certification record using "AddSecondCertification.json"
    Then both certification records should still be displayed exactly once
    Given I record the current certification count
    When I delete the second certification record
    Then the certification count should be one less than the original count
    And the second certification record should no longer be displayed
    And exactly one certification record should match the submitted details
    When I refresh the profile and reopen the Certifications tab
    Then the certification count should be one less than the original count
    And the second certification record should no longer be displayed
    And exactly one certification record should match the submitted details

@certification @positive @Delete
Scenario: Delete the final certification
    Given my profile has no certification records
    When I add a certification record using "AddValidCertification.json"
    Then exactly one certification record should match the submitted details
    Given I record the current certification count
    When I delete the submitted certification record
    Then the certification count should be one less than the original count
    When I refresh the profile and reopen the Certifications tab
    Then the certification count should be one less than the original count

@certification @negative
Scenario: Reject a duplicate certification
    Given no certification record matches the details in "DuplicateCertification.json"
    When I add a certification record using "DuplicateCertification.json"
    Then exactly one certification record should match the submitted details
    When I attempt to add the same certification again
    Then a duplicate certification validation message should appear
    And exactly one certification record should match the submitted details
    When I refresh the profile and reopen the Certifications tab
    Then exactly one certification record should match the submitted details

@certification @negative
Scenario Outline: Reject a certification without <required field>
    Given I record the current certification count
    When I attempt to add a certification record using "<fileName>"
    Then the certification validation message "Please enter Certification Name, Certification From and Certification Year" should appear
    And the certification count should remain unchanged
    When I refresh the profile and reopen the Certifications tab
    Then the certification count should remain unchanged

    Examples:
      | required field          | fileName                       |
      | a certificate name      | MissingCertificateName.json    |
      | an issuing organization | MissingCertifiedFrom.json       |
      | a selected year         | MissingCertificationYear.json   |

@certification @negative @knownDefect
Scenario Outline: Reject a certification when <field> contains only spaces
    Given I record the current certification count
    When I attempt to add a certification record using "<fileName>"
    Then the certification count should remain unchanged
    When I refresh the profile and reopen the Certifications tab
    Then the certification count should remain unchanged

    Examples:
      | field          | fileName                          |
      | Certificate    | SpacesOnlyCertificateName.json    |
      | Certified From | SpacesOnlyCertifiedFrom.json       |



   
    
