Feature: User authentication

  Scenario: Login failure on unknown credentials
    Given I navigate to the home page
    And the login page shows "Log in"
    When I open the login page
    And I enter invalid credentials
    Then I see login error "Error: Invalid login attempt."

  Scenario: Registration, login, logout
    Given I navigate to the home page
    When I open the register page
    And I register with valid credentials
    Then I see register confirmation page
    When I click the confirmation link
    And I login with the registered credentials
    Then I am on the todo page after successful login
    When I click logout
    Then I am back on the login page
