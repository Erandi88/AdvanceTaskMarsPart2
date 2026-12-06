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