@authentication
Feature: User Authentication
  As a registered user
  I want to authenticate through the API
  So that I can securely access my account information

  @TC01
  Scenario: Authenticate a valid user and store the access token
    Given a registered user with valid credentials
    When the user submits an authentication request
    Then the authentication response status should be 200
    And a valid access token should be returned
    And the access token should be stored for authenticated requests

  @TC02
  Scenario: Validate the identity of the authenticated user
    Given a registered user with valid credentials
    And the user has successfully authenticated
    When the authenticated user requests their account information
    Then the authentication response status should be 200
    And the authenticated user ID should be 1
    And the authenticated user first name should be "Emily"
    And the authenticated user last name should be "Johnson"