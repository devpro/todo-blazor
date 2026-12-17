Feature: User authentication

  Scenario: Login failure on unknown credentials
    Given I navigate to the home page
    And the login page shows "Log in"
    When I open the login page
    And I enter invalid credentials
    Then I see login error "Error: Invalid login attempt."

  Scenario: Registration with an invitation, logout, login
    Given I have an invitation link
    When I open the invitation link
    And I register with valid credentials
    Then I am on the todo page
    When I click logout
    Then I am back on the login page
    When I login with the registered credentials
    Then I am on the todo page after successful login

  Scenario: Registration without an invitation
    When I open the register page without an invitation
    Then I see that registration needs an invitation
