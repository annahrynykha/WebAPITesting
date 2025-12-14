using Newtonsoft.Json;
using NUnit.Framework;
using RestSharp;
using System.Net;
using TechTalk.SpecFlow;
using WebAPITesting.Model;

namespace WebAPITesting.StepDefinitions
{
    [Binding]
    public class GETRequestByIdTestStepDefinitions
    {
        private RestClient client;
        private RestRequest request;
        private RestResponse response;

        [Scope(Tag = "getBookingByID")]
        [Given(@"the URL ""(.*)""")]
        public void GivenTheURL(string URL)
        {
            client = new RestClient(URL);
        }

        [When(@"I send a GET request to the /booking/:id endpoint")]
        public void WhenISendAGETRequestToTheBookingIdEndpoint()
        {
            request = new RestRequest("/booking", Method.Get);
            response = client.Execute(request);

            List<BookingID>? bookingIds = JsonConvert.DeserializeObject<List<BookingID>>(response.Content);
            Assert.That(bookingIds, Is.Not.Null);

            Random rand = new Random();
            int randomBookingIDindex = rand.Next(0, bookingIds.Count);

            request = new RestRequest($"/booking/{bookingIds[randomBookingIDindex].bookingid}", Method.Get)
                            .AddHeader("Accept", "application/json");

            response = client.Execute(request);
        }

        [Scope(Tag = "getBookingByID")]
        [Then(@"the response status code should be OK")]
        public void ThenTheResponseStatusCodeShouldBeOK()
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Then(@"the response body should be a non-empty booking object")]
        public void ThenTheResponseBodyShouldBeANon_EmptyBookingObject()
        {
            Booking? bookingObj = JsonConvert.DeserializeObject<Booking>(response.Content);
            Assert.That(bookingObj, Is.Not.Null);
            Assert.That(bookingObj.FirstName, Is.Not.Null.And.Not.Empty);
            Console.WriteLine(bookingObj);
        }
    }
}
