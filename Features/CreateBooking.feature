Feature: Create booking

@createbooking
Scenario: Create Booking
	Given the URL "https://restful-booker.herokuapp.com"
	When I send a POST request to the "/booking" endpoint with following data:
    | Key            | Value        |
    | firstname      | Stepan       |
    | lastname       | Baraba       |
    | totalprice     | 444          |
    | depositpaid    | false        |
    | checkin        | 2025-08-24   |
    | checkout       | 2025-09-16   |
    | additionalneeds| big pillows  |
	Then the response status code should be OK
	And the response should contain the created booking data