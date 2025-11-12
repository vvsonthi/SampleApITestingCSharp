@api @sample
Feature: Sample REST API Tests
  Demonstrating all HTTP methods and step definitions

  Background:
    Given I have access to the "Sample API" API Service

  @get @success
  Scenario: GET request with query parameters from file
    When I create a GET request with test case "1" uri params "users" query params "userQueryParams.txt" headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And I confirm that the expected headers "content-type,content-length" are present
    And I verify that the field "users" in the response is "NotEmpty"

  @get @success
  Scenario: GET request with simple headers
    When I create a GET request with uri params "users/123" query params none headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And I verify that the field "id" in the response is "NotEmpty"
    And I verify that the field "name" in the response is "NotEmpty"

  @post @success
  Scenario: POST request with payload
    When I create a POST request on the resource "users" with uri params none query params none headers "Content-Type=application/json&Accept=application/json" with payload "createUser.json"
    Then I receive a response with HTTP status code "201" with status text "Created"
    And I verify that the field "id" in the response is "Exists"
    And the response should contain the expected "name" text "John Doe"

  @post @success
  Scenario: POST request with dynamic field
    When I create a POST request on the resource "users" with uri params none query params none headers "Content-Type=application/json" with payload "createUser.json" and a dynamic "email" field
    Then I receive a response with HTTP status code "201" with status text "Created"
    And I verify that the field "email" in the response is "NotEmpty"

  @put @success
  Scenario: PUT request to update resource
    When I create a PUT request on the resource "users/123" with uri params none query params none headers "Content-Type=application/json" with payload "updateUser.json"
    Then I receive a response with HTTP status code "200" with status text "OK"
    And the response should contain the expected "message" text "User updated successfully"

  @patch @success
  Scenario: PATCH request to partially update resource
    When I create a PATCH request on the resource "users/123" with uri params none query params none headers "Content-Type=application/json" with payload "patchUser.json"
    Then I receive a response with HTTP status code "200" with status text "OK"
    And I verify that the field "updated" in the response is "Exists"

  @patch @success
  Scenario: PATCH request without payload
    When I create a PATCH request on the resource "users/123/activate" with uri params none query params none headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And the response should contain the expected "status" text "activated"

  @delete @success
  Scenario: DELETE request to remove resource
    When I create a DELETE request on the resource "users/123" with uri params none query params none headers "Accept=application/json"
    Then I receive a response with HTTP status code "204" with status text "No Content"

  @get @validation
  Scenario: Validate response schema
    When I create a GET request with uri params "users/123" query params none headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And the response received should match the schema "userSchema.json"

  @get @validation
  Scenario: Validate array size in response
    When I create a GET request with uri params "users" query params none headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And the size of the "users" array in the response is 10

  @post @error
  Scenario: POST request with invalid payload
    When I create a POST request on the resource "users" with uri params none query params none headers "Content-Type=application/json" with payload "invalidUser.json"
    Then I receive a response with HTTP status code "400" with status text "Bad Request"
    And the response should contain the expected error message text "Invalid user data"
