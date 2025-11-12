@api @parameterized
Feature: Parameterized REST API Tests
  Demonstrating scenario outlines with multiple test cases

  Background:
    Given I have access to the "User Management" API Service

  @get @success @regression
  Scenario Outline: GET Users with different query parameters - <description>
    When I create a GET request with test case "<tcNo>" uri params "users" query params "userQueryParams.txt" headers "<headers>" with payload none
    Then I receive a response with HTTP status code "200" with status text "OK"
    And I confirm that the expected headers "<expectedHeaders>" are present
    And I verify that the field "<fieldName>" in the response is "<fieldContents>"
    And the response should contain the expected "<expectedKey>" text "<expectedValue>"

    Examples:
      | tcNo  | description          | fieldName | fieldContents | expectedKey | expectedValue | headers                 | expectedHeaders                   |
      | 1 | Get active users     | users     | NotEmpty      | status      | active        | Accept=application/json | content-type,content-length       |
      | 2 | Get users with role  | users     | NotEmpty      | role        | admin         | Accept=application/json | content-type,content-length       |
      | 3 | Get paginated users  | users     | NotEmpty      | page        | 1             | Accept=application/json | content-type,content-length       |

  @post @success
  Scenario Outline: POST Create User - <description>
    When I create a POST request with test case "<tcNo>" uri params "users" query params "createUserParams.txt" headers "<headers>" with payload "<payloadFile>"
    Then I receive a response with HTTP status code "<statusCode>" with status text "<statusText>"
    And I verify that the field "id" in the response is "Exists"
    And the response should contain the expected "name" text "<expectedName>"

    Examples:
      | tcNo  | description     | statusCode | statusText | payloadFile      | expectedName | headers                                      |
      | 1 | Create admin    | 201        | Created    | createAdmin.json | Admin User   | Content-Type=application/json                |
      | 2 | Create standard | 201        | Created    | createUser.json  | John Doe     | Content-Type=application/json                |

  @put @success
  Scenario Outline: PUT Update User - <description>
    When I create a PUT request with test case "<tcNo>" uri params "users/<userId>" query params "updateParams.txt" headers "<headers>" with payload "<payloadFile>"
    Then I receive a response with HTTP status code "<statusCode>" with status text "<statusText>"
    And the response should contain the expected "message" text "<expectedMessage>"

    Examples:
      | tcNo  | description      | userId | statusCode | statusText | payloadFile      | expectedMessage         | headers                       |
      | 1 | Update user name | 123    | 200        | OK         | updateUser.json  | User updated            | Content-Type=application/json |
      | 2 | Update user role | 456    | 200        | OK         | updateRole.json  | Role updated            | Content-Type=application/json |

  @patch @success
  Scenario Outline: PATCH Partial Update - <description>
    When I create a PATCH request with test case "<tcNo>" uri params "users/<userId>" query params "patchParams.txt" headers "<headers>" with payload none
    Then I receive a response with HTTP status code "<statusCode>" with status text "<statusText>"
    And I verify that the field "updated" in the response is "Exists"

    Examples:
      | tcNo  | description   | userId | statusCode | statusText | headers                 |
      | 1 | Activate user | 123    | 200        | OK         | Accept=application/json |
      | 2 | Suspend user  | 456    | 200        | OK         | Accept=application/json |

  @delete @success
  Scenario Outline: DELETE User - <description>
    When I create a DELETE request with test case "<tcNo>" uri params "users/<userId>" query params "deleteParams.txt" headers "<headers>" with payload none
    Then I receive a response with HTTP status code "<statusCode>" with status text "<statusText>"

    Examples:
      | tcNo  | description        | userId | statusCode | statusText | headers                 |
      | 1 | Delete active user | 123    | 204        | No Content | Accept=application/json |
      | 2 | Delete admin user  | 456    | 204        | No Content | Accept=application/json |

  @get @error
  Scenario Outline: GET User Errors - <description>
    When I create a GET request with test case "<tcNo>" uri params "users/<userId>" query params "errorParams.txt" headers "<headers>" with payload none
    Then I receive a response with HTTP status code "<statusCode>" with status text "<statusText>"
    And the response should contain the expected error message text "<errorMessage>"
    And the response received should match the schema "errorSchema.json"

    Examples:
      | tcNo  | description       | userId | statusCode | statusText  | errorMessage | headers                 |
      | 1 | User not found    | 99999  | 404        | Not Found   | User not found | Accept=application/json |
      | 2 | Invalid user ID   | abc    | 400        | Bad Request | Invalid ID   | Accept=application/json |