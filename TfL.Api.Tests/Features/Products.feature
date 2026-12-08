@products
Feature: Product Management
  As an API consumer
  I want to retrieve and update products
  So that product information can be managed accurately

  @TC05
  Scenario: Verify the price of an iPhone 13 Pro
    Given the expected product is "iPhone 13 Pro"
    When the product is searched by title
    Then the products response status should be 200
    And the expected product should be returned
    And the product ID should be 123
    And the product price should be 1099.99

  @TC06
  Scenario: Retrieve only the fifteenth product using pagination
    Given the expected product is "Wooden Bathroom Sink With Mirror"
    When products are retrieved with skip 14 and limit 1
    Then the products response status should be 200
    And the response should contain exactly 1 product
    And the pagination metadata should show skip 14 and limit 1
    And the expected product should be returned
    And the product ID should be 15
    And the product price should be 799.99

  @TC07
  Scenario: Update the title of an existing product
    Given the original product with ID 121 has been retrieved
    When the product title is updated to "iPhone 5s - Updated Edition"
    Then the products response status should be 200
    And the updated product ID should match the original product
    And the returned product title should match the requested title
    And the other relevant product attributes should remain unchanged