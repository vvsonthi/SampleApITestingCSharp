@api @comprehensive
Feature: Comprehensive API Method Coverage
  Testing all methods from ApiHelper and all step definitions

  Background:
    Given I have access to the "Comprehensive Test" API Service

  # ========== GET METHODS ==========

  @get @method-coverage
  Scenario: GET - Basic request with resource only
    When I create a GET request with uri params "users" query params none headers none with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"

  @get @method-coverage
  Scenario: GET - Request with headers
    When I create a GET request with uri params "users/123" headers "Accept=application/json&Authorization=Bearer token123" and payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And I verify that the field "id" in the response is "Exists"

  @get @method-coverage
  Scenario: GET - Request with query params from file
    When I create a GET request with test case "TC001" uri params "users/search" query params "searchParams.txt" headers none with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And the size of the "results" array in the response is 5

  @get @method-coverage
  Scenario: GET - Request with query params from file and headers
    When I create a GET request with test case "TC001" uri params "users/search" query params "searchParams.txt" headers "Accept=application/json&X-Api-Key=abc123" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And I confirm that the expected headers "content-type,x-request-id" are present

  @get @method-coverage
  Scenario: GET - Request with URL encoding disabled
    When I create a GET request with uri params "users?filter=name%3DJohn" and url encoding disabled and headers "Accept=application/json"
    Then I receive a response with HTTP status code "200" with status text "OK"

  # ========== POST METHODS ==========

  @post @method-coverage
  Scenario: POST - Request with payload and headers
    When I create a POST request on the resource "users" with uri params none query params none headers "Content-Type=application/json&Accept=application/json" with payload "createUser.json"
    Then I receive a response with HTTP status code "201" with status text "Created"
    And I verify that the field "id" in the response is "Exists"
    And the response should contain the expected "name" text "John Doe"

  @post @method-coverage
  Scenario: POST - Request without body(headers only)
    When I create a POST request on the resource "users/123/notifications" with headers "Accept=application/json&X-Trigger=manual"
    Then I receive a response with HTTP status code "200" with status text "OK"
    And the response should contain the expected "message" text "Notification sent"

  @post @method-coverage
  Scenario: POST - Request with dynamic field replacement
    When I create a POST request on the resource "users" with uri params none query params none headers "Content-Type=application/json" with payload "createUser.json" and a dynamic "email" field
    Then I receive a response with HTTP status code "201" with status text "Created"
    And I verify that the field "email" in the response is "NotEmpty"

  @post @method-coverage
  Scenario: POST - Request with test case, query params, headers, and payload
    When I create a POST request with test case "TC001" uri params "users" query params "createParams.txt" headers "Content-Type=application/json&X-Request-ID=req-001" with payload "createUser.json"
    Then I receive a response with HTTP status code "201" with status text "Created"
    And I verify that the field "id" in the response is "Exists"

  # Note: Multipart POST tests would require actual file handling
  # Skipping multipart tests in this comprehensive demo

  # ========== PUT METHODS ==========

  @put @method-coverage
  Scenario: PUT - Request with payload and headers
    When I create a PUT request on the resource "users/123" with uri params none query params none headers "Content-Type=application/json&Accept=application/json" with payload "updateUser.json"
    Then I receive a response with HTTP status code "200" with status text "OK"
    And the response should contain the expected "message" text "User updated"

  @put @method-coverage
  Scenario: PUT - Request with test case, query params, headers, and payload
    When I create a PUT request with test case "TC001" uri params "users/123" query params "updateParams.txt" headers "Content-Type=application/json" with payload "updateUser.json"
    Then I receive a response with HTTP status code "200" with status text "OK"
    And I verify that the field "updated" in the response is "Exists"

  @put @method-coverage
  Scenario: PUT - Request with payload set to none
    When I create a PUT request on the resource "users/123/reset" with uri params none query params none headers "Accept=application/json" with payload "none"
    Then I receive a response with HTTP status code "200" with status text "OK"

  # ========== PATCH METHODS ==========

  @patch @method-coverage
  Scenario: PATCH - Request with payload and headers
    When I create a PATCH request on the resource "users/123" with uri params none query params none headers "Content-Type=application/json&Accept=application/json" with payload "patchUser.json"
    Then I receive a response with HTTP status code "200" with status text "OK"
    And I verify that the field "lastModified" in the response is "Exists"

  @patch @method-coverage
  Scenario: PATCH - Request without payload(headers only)
    When I create a PATCH request on the resource "users/123/activate" with uri params none query params none headers "Accept=application/json&X-Admin=true" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And the response should contain the expected "status" text "activated"

  @patch @method-coverage
  Scenario: PATCH - Request with test case, query params, and headers
    When I create a PATCH request with test case "TC001" uri params "users/123/status" query params "statusParams.txt" headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And I verify that the field "statusChanged" in the response is "Exists"

  # ========== DELETE METHODS ==========

  @delete @method-coverage
  Scenario: DELETE - Request with headers
    When I create a DELETE request on the resource "users/123" with uri params none query params none headers "Accept=application/json&X-Confirm=true"
    Then I receive a response with HTTP status code "204" with status text "No Content"

  @delete @method-coverage
  Scenario: DELETE - Request with test case, query params, and headers
    When I create a DELETE request with test case "TC001" uri params "users/123" query params "deleteParams.txt" headers "Accept=application/json&X-Force=true" with payload none
    Then I receive a response with HTTP status code "204" with status text "No Content"

  # ========== VALIDATION METHODS ==========

  @validation @method-coverage
  Scenario: Validation - Status code and status text
    When I create a GET request with uri params "users/123" query params none headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"

  @validation @method-coverage
  Scenario: Validation - Expected headers present
    When I create a GET request with uri params "users/123" query params none headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And I confirm that the expected headers "content-type,content-length,date" are present

  @validation @method-coverage
  Scenario: Validation - JSON schema matching
    When I create a GET request with uri params "users/123" query params none headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And the response received should match the schema "userSchema.json"

  @validation @method-coverage
  Scenario: Validation - Field exists in response
    When I create a GET request with uri params "users/123" query params none headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And I verify that the field "id" in the response is "Exists"
    And I verify that the field "name" in the response is "Exists"
    And I verify that the field "email" in the response is "Exists"

  @validation @method-coverage
  Scenario: Validation - Field does not exist in response
    When I create a GET request with uri params "users/123" query params none headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And I verify that the field "passwordHash" in the response is "DoesNotExist"
    And I verify that the field "internalId" in the response is "DoesNotExist"

  @validation @method-coverage
  Scenario: Validation - Field is not empty
    When I create a GET request with uri params "users/123" query params none headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And I verify that the field "name" in the response is "NotEmpty"
    And I verify that the field "roles" in the response is "NotEmpty"

  @validation @method-coverage
  Scenario: Validation - Field is empty
    When I create a GET request with uri params "users/123" query params none headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And I verify that the field "middleName" in the response is "Empty"

  @validation @method-coverage
  Scenario: Validation - Response contains expected text in field
    When I create a GET request with uri params "users/123" query params none headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And the response should contain the expected "name" text "John"
    And the response should contain the expected "email" text "@example.com"

  @validation @method-coverage
  Scenario: Validation - Array size in response
    When I create a GET request with uri params "users" query params none headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And the size of the "users" array in the response is 10

  @validation @method-coverage
  Scenario: Validation - Error message text
    When I create a GET request with uri params "users/99999" query params none headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "404" with status text "Not Found"
    And the response should contain the expected error message text "User not found"

  # ========== SESSION MANAGEMENT ==========

  @session @method-coverage
  Scenario: Session - Load response from session
    When I create a GET request with uri params "users/123" query params none headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And I verify that the field "id" in the response is "Exists"
    Given I load the response from session
    And I verify that the field "name" in the response is "NotEmpty"

  # ========== SKIP CHECK VALIDATION ==========

  @validation @skip-check
  Scenario: Validation - Skip check for specific field
    When I create a GET request with uri params "users/123" query params none headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And I verify that the field "optionalField" in the response is "skipCheck"

  # ========== MULTIPLE HTTP METHODS IN SEQUENCE ==========

  @integration @method-coverage
  Scenario: Integration - Create, Read, Update, Delete workflow
    # Create
    When I create a POST request on the resource "users" with uri params none query params none headers "Content-Type=application/json" with payload "createUser.json"
    Then I receive a response with HTTP status code "201" with status text "Created"
    And I verify that the field "id" in the response is "Exists"

    # Read
    When I create a GET request with uri params "users/123" query params none headers "Accept=application/json" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And the response should contain the expected "name" text "John Doe"

    # Update
    When I create a PUT request on the resource "users/123" with uri params none query params none headers "Content-Type=application/json" with payload "updateUser.json"
    Then I receive a response with HTTP status code "200" with status text "OK"

    # Patch
    When I create a PATCH request on the resource "users/123" with uri params none query params none headers "Content-Type=application/json" with payload "patchUser.json"
    Then I receive a response with HTTP status code "200" with status text "OK"

    # Delete
    When I create a DELETE request on the resource "users/123" with uri params none query params none headers "Accept=application/json"
    Then I receive a response with HTTP status code "204" with status text "No Content"

  # ========== PARAMETERIZED COMPREHENSIVE TEST ==========

  @parameterized @method-coverage
  Scenario Outline: Comprehensive parameterized test - <httpMethod> - <description>
    When I create a <httpMethod> request with test case "<testCase>" uri params "<uri>" query params "<queryFile>" headers "<headers>" with payload "<payload>"
    Then I receive a response with HTTP status code "<statusCode>" with status text "<statusText>"
    And I verify that the field "<field>" in the response is "<validation>"

    Examples:
      | httpMethod | testCase | description | uri | queryFile | headers | payload | statusCode | statusText | field | validation |
      | GET | TC001 | Get user by ID       | users/123    | none.txt         | Accept=application/json       | none             | 200        | OK         | id      | Exists     |
      | GET        | TC002    | Search users         | users/search | searchParams.txt | Accept=application/json       | none             | 200        | OK         | results | NotEmpty   |
      | POST       | TC003    | Create new user      | users | createParams.txt | Content - Type = application / json | createUser.json | 201 | Created | id | Exists |
      | PUT | TC004 | Update user | users / 123 | updateParams.txt | Content - Type = application / json | updateUser.json | 200 | OK | updated | Exists |
      | DELETE | TC005 | Delete user | users / 123 | deleteParams.txt | Accept = application / json | none | 204 | No Content | none | skipCheck |
