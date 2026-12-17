Feature: Todo Management

Background:
  Given I am a new user
  And I register with valid credentials

Scenario: Todo creation
  When I open the todo page
  And I add todo "Buy milk"
