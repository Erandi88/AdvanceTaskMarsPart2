Feature: Change password

@P2_PWD_001 @changePassword @positive
Scenario: Change the password and sign in with the new password
    Given I am signed in to Mars with the dedicated password test account
    When I change the password for that account
    Then I should see the confirmation message "Password Changed Successfully"
    When I sign in to the same account with the new password in a fresh browser session
    Then I should reach my Profile page

@changePassword @positive
Scenario: Reject the previous password after a successful password change
    Given I am signed in to Mars with the dedicated password test account
    When I change the password for that account
    Then I should see the confirmation message "Password Changed Successfully"
    When I attempt to sign in to the same account with the previous password in a fresh browser session
    Then I should remain on the Home page without being signed in
    When I sign in to the same account with the new password in a fresh browser session
    Then I should reach my Profile page

@changePassword @negative
Scenario: Reject a password change when the confirmation does not match
    Given I am signed in to Mars with the dedicated password test account
    When I submit a password change with a different confirmation password
    Then I should see the password validation message "Passwords does not match"
    And the Change Password form should remain open
    When I sign in to the same account with the current password in a fresh browser session
    Then I should reach my Profile page

@changePassword @negative
Scenario: Reject a password change when the current password is incorrect
    Given I am signed in to Mars with the dedicated password test account
    When I submit a password change with an incorrect current password
    Then I should see the password validation message "Password Verification Failed"
    When I sign in to the same account with the current password in a fresh browser session
    Then I should reach my Profile page

@changePassword @negative
Scenario: Reject a password change when the current password is blank
    Given I am signed in to Mars with the dedicated password test account
    When I submit a password change with the current password blank
    Then I should see the password validation message "Error while Updating Password details"
    When I sign in to the same account with the current password in a fresh browser session
    Then I should reach my Profile page

@changePassword @negative
Scenario: Reject a password change when the new password and confirmation are blank
    Given I am signed in to Mars with the dedicated password test account
    When I submit a password change with the new password and confirmation blank
    Then I should see the password validation message "Please fill all the details before Submit"
    When I sign in to the same account with the current password in a fresh browser session
    Then I should reach my Profile page

@changePassword @negative
Scenario: Reject a password change when confirmation is blank
    Given I am signed in to Mars with the dedicated password test account
    When I submit a password change with the confirmation password blank
    Then I should see the password validation message "Please fill all the details before Submit"
    When I sign in to the same account with the current password in a fresh browser session
    Then I should reach my Profile page

@changePassword @negative
Scenario: Reject a password change when the new password is blank
    Given I am signed in to Mars with the dedicated password test account
    When I submit a password change with the new password blank
    Then I should see the password validation message "Passwords does not match"
    When I sign in to the same account with the current password in a fresh browser session
    Then I should reach my Profile page

