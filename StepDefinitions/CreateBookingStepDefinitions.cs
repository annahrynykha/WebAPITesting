using Newtonsoft.Json;
using NUnit.Framework;
using RestSharp;
using System.Net;
using TechTalk.SpecFlow;
using WebAPITesting.Model;

namespace WebAPITesting.StepDefinitions
{
    [Binding]
    public class CreateBookingStepDefinitions
    {
        private RestClient client;
        private RestRequest request;
        private RestResponse response;

        [Scope(Tag = "createbooking")]
        [Given(@"the URL ""(.*)""")]
        public void GivenTheURL(string URL)
        {
            client = new RestClient(URL);
        }

        [When(@"I send a POST request to the ""(.*)"" endpoint with following data:")]
        public void WhenISendAPOSTRequestToTheEndpointWithFollowingData(string endpoint, Table table)
        {
            request = new RestRequest(endpoint, Method.Post)
                .AddBody(JsonConvert.SerializeObject(new Booking(table)))
                .AddHeader("Accept", "application/json")
                .AddHeader("Content-Type", "application/json");

            response = client.Execute(request);
        }
        
        [Scope(Tag = "createbooking")]
        [Then("the response status code should be OK")]
        public void ThenTheResponseStatusCodeShouldBeOK()
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Then("the response should contain the created booking data")]
        public void ThenTheResponseShouldContainTheCreatedBookingData()
        {
            Booking? bookingObj = JsonConvert.DeserializeObject<BookingWithId>(response.Content)?.booking;
            Assert.That(bookingObj, Is.Not.Null);
            Console.WriteLine(bookingObj);
        }
    }
}
