using Newtonsoft.Json;
using NUnit.Framework;
using RestSharp;
using System.Net;
using TechTalk.SpecFlow;
using WebAPITesting.Model;

namespace WebAPITesting.StepDefinitions
{
    [Binding]
    public class UpdateBookingStepDefinitions
    {
        private RestClient client;
        private RestRequest request;
        private RestResponse response;
        private string AuthToken;

        [Scope(Tag = "updatebooking")]
        [Given(@"the URL ""(.*)""")]
        public void GivenTheURL(string URL)
        {
            client = new RestClient(URL);
        }

        [Scope(Tag = "updatebooking")]
        [When(@"I send a POST request to the ""(.*)"" endpoint with login ""(.*)"" and password ""(.*)""")]
        public void WhenISendAPOSTRequestToTheEndpointWithLoginAndPassword(string endpoint, string login, string password)
        {
            request = new RestRequest(endpoint, Method.Post)
                .AddHeader("Content-Type", "application/json")
                .AddJsonBody(JsonConvert.SerializeObject(new { username = login, password = password }));
            response = client.Execute(request);
        }

        [Scope(Tag = "updatebooking")]
        [Then(@"the response status code should be OK and contain auth token")]
        public void ThenTheResponseStatusCodeShouldBeOKAndContainAuthToken()
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            AuthToken = JsonConvert.DeserializeObject<Dictionary<string,string>>(response.Content)["token"];
            Assert.That(AuthToken, Is.Not.Null.And.Not.Empty);
        }

        [Then(@"I send a PUT request to the ""(.*)"" endpoint with following data:")]
        public void ThenISendAPUTRequestToTheEndpointWithFollowingData(string endpoint, Table dataTable)
        {
            request = new RestRequest(endpoint, Method.Put)
                .AddHeader("Content-Type", "application/json")
                .AddHeader("Accept", "application/json")
                .AddJsonBody(JsonConvert.SerializeObject(new Booking(dataTable)))
                .AddHeader("Cookie", $"token={AuthToken}");
            response = client.Execute(request);
        }

        [Scope(Tag = "updatebooking")]
        [Then("the response status code should be OK")]
        public void ThenTheResponseStatusCodeShouldBeOK()
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Then("the response should contain the updated booking data")]
        public void ThenTheResponseShouldContainTheUpdatedBookingData()
        {
            Booking? bookingObj = JsonConvert.DeserializeObject<Booking>(response.Content);
            Assert.That(bookingObj, Is.Not.Null);
            Console.WriteLine(bookingObj);
        }
    }
}
