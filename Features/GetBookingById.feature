Feature: GET request test by id

@getBookingByID
Scenario: Get Booking By Id
	Given the URL "https://restful-booker.herokuapp.com"
	When I send a GET request to the /booking/:id endpoint
	Then the response status code should be OK
	And the response body should be a non-empty booking object