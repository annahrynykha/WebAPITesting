Feature: Delete booking

@deletebooking
Scenario: Delete Booking
	Given the URL "https://restful-booker.herokuapp.com"
	When I send a POST request to the "/auth" endpoint with login "admin" and password "password123"
	Then the response status code should be OK and contain auth token
	Then I send a DELETE request to the "/booking/5" endpoint
    Then the response status code should be Created
