Feature: Update booking

@updatebooking
Scenario: Update Booking
	Given the URL "https://restful-booker.herokuapp.com"
	When I send a POST request to the "/auth" endpoint with login "admin" and password "password123"
	Then the response status code should be OK and contain auth token
	Then I send a PUT request to the "/booking/9" endpoint with following data:
    | Key            | Value         |
    | firstname      | Vira          |
    | lastname       | Karma         |
    | totalprice     | 878           |
    | depositpaid    | false         |
    | checkin        | 2024-12-31    |
    | checkout       | 2025-01-10    |
    | additionalneeds| peanut allergy|
    Then the response status code should be OK
	And the response should contain the updated booking data