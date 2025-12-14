Feature: GET request test

@getAllBookings
Scenario: Get All Bookings
	Given the URL "https://restful-booker.herokuapp.com"
	When I send a GET request to the "/booking" endpoint
	Then the response status code should be OK
	And the response body should be a non-empty array of booking IDs