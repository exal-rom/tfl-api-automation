
@carts
Feature: Cart Management
  As an API consumer
  I want to create and delete shopping carts
  So that cart contents and discount calculations are accurate

  @TC08
  Scenario: Add five products to a cart and validate discount percentages
    Given five distinct products have been selected for a cart
    And their original catalogue prices and discounts have been retrieved
    When the cart creation request is submitted
    Then the carts response status should be 201
    And a new cart ID should be returned
    And the returned cart contents should match the request
    And the returned product prices and discounts should match the catalogue
    And the individual product totals and discounted prices should be correct
    And the aggregate cart totals should be correct
    And the combined product discount percentages should be correct
    And the effective cart discount percentage should be correct

  @TC09
  Scenario: Delete an existing cart
    Given the original cart with ID 1 has been retrieved
    When the cart deletion request is submitted
    Then the carts response status should be 200
    And the deleted cart ID should match the original cart
    And the cart should be marked as deleted
    And a valid deletion timestamp should be returned
    And the original cart contents and totals should remain unchanged
