using Newtonsoft.Json.Linq;
using NUnit.Framework;
using RestSharp;
using System.Diagnostics;
using System.Threading.Tasks;
using TechTalk.SpecFlow;


namespace WebAPITesting.StepDefinitions
{
    [Binding]
    public class DogFactsSteps
    {
        private RestClient _client;
        private RestResponse _response;

        [Given(@"I set base url to ""(.*)""")]
        public void GivenISetBaseUrl(string url)
        {
            _client = new RestClient(url);
        }

        [When(@"I send GET request to ""(.*)""")]
        public async Task WhenISendGETRequestTo(string endpoint)
        {
            var request = new RestRequest(endpoint, Method.Get);
            _response = await _client.ExecuteAsync(request);
        }

        [Then(@"the response status code should be (.*)")]
        public void ThenTheResponseStatusCodeShouldBe(int code)
        {
            Assert.AreEqual(code, (int)_response.StatusCode);
        }

        [Then(@"the JSON should contain field ""(.*)""")]
        public void ThenTheJSONShouldContainField(string field)
        {
            JObject json = JObject.Parse(_response.Content);
            Assert.IsTrue(json.ContainsKey(field), $"JSON does not contain field '{field}'");
        }

        [Then(@"the array ""(.*)"" should contain exactly (.*) element")]
        public void ThenArrayShouldContainExactly(string field, int expectedCount)
        {
            JObject json = JObject.Parse(_response.Content);
            var arr = json[field] as JArray;

            Assert.IsNotNull(arr, $"{field} is not an array");
            Assert.AreEqual(expectedCount, arr.Count);
        }

        [Then(@"I output the dog fact content")]
        public void ThenIOutputTheDogFactContent()
        {
            JObject json = JObject.Parse(_response.Content);

            JToken firstDataElement = json["data"]?.FirstOrDefault();

            Assert.IsNotNull(firstDataElement);

            string fact = firstDataElement["attributes"]?["body"]?.ToString();

            Assert.IsFalse(string.IsNullOrEmpty(fact));

            Console.WriteLine(fact);
        }
    }
}
