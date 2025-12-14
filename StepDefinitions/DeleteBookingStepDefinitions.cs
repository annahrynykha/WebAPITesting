using Newtonsoft.Json;
using NUnit.Framework;
using RestSharp;
using System.Net;
using TechTalk.SpecFlow;

namespace WebAPITesting.StepDefinitions
{
    [Binding]
    public class DeleteBookingStepDefinitions
    {
        private RestClient client;
        private RestRequest request;
        private RestResponse response;
        private string AuthToken;

        [Scope(Tag = "deletebooking")]
        [Given(@"the URL ""(.*)""")]
        public void GivenTheURL(string URL)
        {
            client = new RestClient(URL);
        }

        [Scope(Tag = "deletebooking")]
        [When(@"I send a POST request to the ""(.*)"" endpoint with login ""(.*)"" and password ""(.*)""")]
        public void WhenISendAPOSTRequestToTheEndpointWithLoginAndPassword(string endpoint, string login, string password)
        {
            request = new RestRequest(endpoint, Method.Post)
                .AddHeader("Content-Type", "application/json")
                .AddJsonBody(JsonConvert.SerializeObject(new { username = login, password = password }));
            response = client.Execute(request);
        }

        [Scope(Tag = "deletebooking")]
        [Then(@"the response status code should be OK and contain auth token")]
        public void ThenTheResponseStatusCodeShouldBeOKAndContainAuthToken()
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            AuthToken = JsonConvert.DeserializeObject<Dictionary<string, string>>(response.Content)["token"];
            Assert.That(AuthToken, Is.Not.Null.And.Not.Empty);
        }

        [Then(@"I send a DELETE request to the ""(.*)"" endpoint")]
        public void ThenISendADELETERequestToTheEndpoint(string endpoint)
        {
            request = new RestRequest(endpoint, Method.Delete)
                .AddHeader("Cookie", $"token={AuthToken}");
            response = client.Execute(request);
        }

        [Then("the response status code should be Created")]
        public void ThenTheResponseStatusCodeShouldBeCreated()
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        }
    }
}
