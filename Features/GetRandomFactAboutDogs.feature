Feature: Dog API testing
  Testing public API https://dogapi.dog/

 Scenario: Get random dog fact
    Given I set base url to "https://dogapi.dog/api/v2"
    When I send GET request to "/facts?limit=1"
    Then the response status code should be 200
    And the JSON should contain field "data"
    And the array "data" should contain exactly 1 element
    And I output the dog fact content