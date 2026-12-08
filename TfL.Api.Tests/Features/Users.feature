@users
Feature: User Management
  As an API consumer
  I want to retrieve and create users
  So that user information can be managed accurately

  @TC03
  Scenario: Verify users with red hair
    Given the complete user dataset has been retrieved
    When users are filtered by hair colour "Red"
    Then the users response status should be 200
    And the returned user count should match the reference dataset
    And every returned user should have hair colour "Red"
    And the returned user IDs should match the reference dataset

  @TC04
  Scenario: Add a new user with complete personal and address details
    Given a new user with complete personal and address details
    When the new user creation request is submitted
    Then the users response status should be 201
    And a new user ID should be returned
    And the returned personal details should match the request
    And the returned hair details should match the request
    And the returned full address should match the request