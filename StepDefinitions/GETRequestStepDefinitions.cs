using Newtonsoft.Json;
using NUnit.Framework;
using RestSharp;
using System.Net;
using TechTalk.SpecFlow;
using WebAPITesting.Model;

namespace WebAPITesting.StepDefinitions
{
    [Binding]
    public sealed class GETrequestStepDefinitions
    {
        private RestClient client;
        private RestRequest request;
        private RestResponse response;

        [Scope(Tag = "getAllBookings")]
        [Given(@"the URL ""(.*)""")]
        public void GivenTheURL(string URL)
        {
            client = new RestClient(URL);
        }

        [When(@"I send a GET request to the ""(.*)"" endpoint")]
        public void WhenISendAGETRequestToTheEndpoint(string endpoint)
        {
            request = new RestRequest(endpoint, Method.Get);
            response = client.Execute(request);
        }

        [Scope(Tag = "getAllBookings")]
        [Then(@"the response status code should be OK")]
        public void ThenTheResponseStatusCodeShouldBeOK()
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Then(@"the response body should be a non-empty array of booking IDs")]
        public void ThenTheResponseBodyShouldBeANon_EmptyArrayOfBookingIDs()
        {
            List<BookingID>? bookingIds = JsonConvert.DeserializeObject<List<BookingID>>(response.Content);

            Assert.That(bookingIds, Is.Not.Null.And.Not.Empty);

            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine($"bookingid: {bookingIds?[i].bookingid}");
            }
        }

    }
}
