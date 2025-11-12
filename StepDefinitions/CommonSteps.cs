using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using Reqnroll;
using RestSharp;
using SampleAPITestingCSharp.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleAPITestingCSharp.StepDefinitions
{
        [Binding]
        public class CommonSteps : BaseStep
        {
            [Given(@"I have access to the {string} API Service")]
            public void GivenIHaveAccessToTheAPIService(string serviceName)
            {
                InitializeServicePaths(serviceName);
                Console.WriteLine($"Initialized paths for service: {serviceName}");
            }

            [Then(@"I receive a response with HTTP status code {string} with status text {string}")]
        public void ThenIReceiveAResponseWithHTTPStatusCode(string expectedStatusCode, string expectedStatusText)
        {
            var actualStatusCode = (int)_response.StatusCode;
            var actualStatusDescription = _response.StatusDescription;

            Assert.AreEqual(
                int.Parse(expectedStatusCode),
                actualStatusCode,
                $"Expected HTTP status code {expectedStatusCode} but got {actualStatusCode} with response: {_response.Content}"
            );

            Assert.IsTrue(
                actualStatusDescription.Contains(expectedStatusText, StringComparison.OrdinalIgnoreCase),
                $"Expected status text to contain '{expectedStatusText}', but was: '{actualStatusDescription}' with response: {_response.Content}"
            );
        }

        [Then(@"I confirm that the expected headers {string} are present")]
        public void ThenIConfirmThatTheExpectedHeadersArePresent(string expectedHeaders)
        {
            var actualHeaders = _response.Headers
                .Select(h => h.Name.ToLower())
                .ToList();

            Console.WriteLine($"Actual headers: {string.Join(", ", actualHeaders)}");

            var expectedHeadersList = expectedHeaders.Split(',')
                .Select(h => h.Trim().ToLower())
                .ToList();

            Console.WriteLine($"Expected headers: {string.Join(", ", expectedHeadersList)}");

            var missingHeaders = expectedHeadersList
                .Where(expected => !actualHeaders.Contains(expected))
                .ToList();

            Assert.IsTrue(
                !missingHeaders.Any(),
                $"Missing headers (case-insensitive): {string.Join(", ", missingHeaders)}"
            );
        }

        [Then(@"the response received should match the schema {string}")]
        public void ThenTheResponseReceivedShouldMatchTheSchema(string expectedSchemaFile)
        {
            var schemaPath = Path.Combine(SchemaFilePath, expectedSchemaFile);
            var responseBody = _response.Content;

            try
            {
                var schemaContent = File.ReadAllText(schemaPath);
                var schema = JSchema.Parse(schemaContent);
                var json = JToken.Parse(responseBody);

                var isValid = json.IsValid(schema, out IList<string> errors);

                Assert.IsTrue(
                    isValid,
                    $"Response does not match the expected schema: {schemaPath}\nErrors: {string.Join(", ", errors)}\nResponse body:\n{responseBody}"
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Schema validation failed:");
                Console.WriteLine($"Schema file: {schemaPath}");
                Console.WriteLine($"Response body:\n{responseBody}");
                throw new AssertFailedException($"Schema validation error: {ex.Message}");
            }
        }

        [Then(@"I verify that the field {string} in the response is {string}")]
        public void ThenIVerifyThatTheFieldInTheResponseIs(string jsonKeyName, string clause)
        {
            if (clause.Equals("skipCheck", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"*****Skipping check for field '{jsonKeyName}' due to clause: {clause}");
                return;
            }

            var json = JObject.Parse(_response.Content);
            var token = json.SelectToken(jsonKeyName);
            var fullResponse = _response.Content;

            switch (clause)
            {
                case "Exists":
                    Assert.IsNotNull(token, $"Expected field '{jsonKeyName}' to exist, but not found. {fullResponse}");
                    break;

                case "DoesNotExist":
                    Assert.IsNull(token, $"Expected field '{jsonKeyName}' does not exist, but found: {fullResponse}");
                    break;

                case "NotEmpty":
                    Assert.IsNotNull(token, $"Expected field '{jsonKeyName}' must be present and not null. {fullResponse}");

                    if (token.Type == JTokenType.String)
                    {
                        Assert.IsFalse(
                            string.IsNullOrWhiteSpace(token.ToString()),
                            $"Expected field '{jsonKeyName}' to be a non-empty string. {fullResponse}"
                        );
                    }
                    else if (token.Type == JTokenType.Array)
                    {
                        Assert.IsTrue(
                            token.HasValues,
                            $"Expected field '{jsonKeyName}' to be a non-empty array. {fullResponse}"
                        );
                    }
                    else if (token.Type == JTokenType.Object)
                    {
                        Assert.IsTrue(
                            token.HasValues,
                            $"Expected field '{jsonKeyName}' to be a non-empty object. {fullResponse}"
                        );
                    }
                    break;

                case "Empty":
                    Assert.IsNotNull(token, $"Expected field '{jsonKeyName}' to exist for 'Empty' check. {fullResponse}");

                    if (token.Type == JTokenType.String)
                    {
                        Assert.IsTrue(
                            string.IsNullOrWhiteSpace(token.ToString()),
                            $"Expected field '{jsonKeyName}' to be an empty string. {fullResponse}"
                        );
                    }
                    else if (token.Type == JTokenType.Array || token.Type == JTokenType.Object)
                    {
                        Assert.IsFalse(
                            token.HasValues,
                            $"Expected field '{jsonKeyName}' to be empty. {fullResponse}"
                        );
                    }
                    break;

                default:
                    Assert.Fail($"Do not know the provided clause: {clause}. Only acceptable strings are: 'Exists, DoesNotExist, NotEmpty, Empty'");
                    break;
            }
        }

        [Then(@"the response should contain the expected {string} text {string}")]
        public void ThenTheResponseShouldContainTheExpectedText(string messageKey, string expectedMessageText)
        {
            var actualMessageText = JsonUtilities.GetFieldValue(_response, messageKey);
            var fullResponse = _response.Content;

            Assert.IsTrue(
                actualMessageText != null && actualMessageText.Contains(expectedMessageText),
                $"Expected message text to contain: '{expectedMessageText}' but was: '{actualMessageText}'.\nFull response:\n{fullResponse}"
            );
        }

        [Then(@"the size of the {string} array in the response is (.*)")]
        public void ThenTheSizeOfTheArrayInTheResponseIs(string jsonKey, int expectedSize)
        {
            var actualSize = JsonUtilities.GetArraySize(_response, jsonKey);

            Assert.AreEqual(
                expectedSize,
                actualSize,
                $"Expected array '{jsonKey}' to have size {expectedSize} but got {actualSize}"
            );
        }

        [Then(@"the response should contain the expected error message text {string}")]
        public void ThenTheResponseShouldContainTheExpectedErrorMessageText(string expectedMessageText)
        {
            var errorMessage = JsonUtilities.GetFieldValue(_response, "errorMessage");
            Console.WriteLine($"Error message: {errorMessage}");

            Assert.IsTrue(
                errorMessage.Contains(expectedMessageText),
                $"Expected error message to contain '{expectedMessageText}' but got '{errorMessage}'"
            );
        }

        //#endregion

        //#region GET Request Steps

        [When(@"I create a GET request with test case {string} uri params {string} query params {string} headers none with payload none")]
        public void WhenICreateAGETRequestWithTestCaseUriParamsQueryParamsHeadersNoneWithPayloadNone(
            string testCaseNo, string uriParams, string queryParamsFile)
        {
            var fullQueryParamsPath = Path.Combine(QueryParamsFilePath, queryParamsFile);
            _response = ApiHelper.GetApiResponseWithQueryParamsFromFile(ApiBaseUrl + uriParams, fullQueryParamsPath, testCaseNo);
            SessionUtils.Set(SessionUtils.Keys.Response, _response);
            Console.WriteLine($"********API Request Executed for Test Case: {testCaseNo}");
        }

        [When(@"I create a GET request with test case {string} uri params {string} query params {string} headers {string} with payload none")]
        public void WhenICreateAGETRequestWithTestCaseUriParamsQueryParamsHeadersWithPayloadNone(
            string testCaseNo, string uriParams, string queryParamsFile, string headers)
        {
            var headersMap = ParseHeaders(headers);
            var fullQueryParamsPath = Path.Combine(QueryParamsFilePath, queryParamsFile);

            _response = ApiHelper.GetApiResponseWithQueryParamsFromFileAndHeaders(
                ApiBaseUrl + uriParams, fullQueryParamsPath, testCaseNo, headersMap);

            SessionUtils.Set(SessionUtils.Keys.Response, _response);
            Console.WriteLine($"********API Request Executed for Test Case: {testCaseNo}");
        }

        [When(@"I create a GET request with uri params {string} query params none headers {string} with payload none")]
        public void WhenICreateAGETRequestWithUriParamsQueryParamsNoneHeadersWithPayloadNone(string resource, string headers)
        {
            var headersMap = ParseHeaders(headers);
            _response = ApiHelper.GetApiResponseWithHeaders(ApiBaseUrl + resource, headersMap);
            SessionUtils.Set(SessionUtils.Keys.Response, _response);
        }

        [When(@"I create a GET request with uri params {string} and url encoding disabled and headers {string}")]
        public void WhenICreateAGETRequestWithUriParamsUrlEncodingDisabledAndHeaders(string endpoint, string headers)
        {
            var headersMap = ParseHeaders(headers);
            _response = ApiHelper.GetApiResponseUrlEncodingDisabled(ApiBaseUrl + endpoint, headersMap);
            SessionUtils.Set(SessionUtils.Keys.Response, _response);
        }

        //#endregion

        //#region POST Request Steps

        [When(@"I create a POST request on the resource {string} with uri params none query params none headers ""([^""]*)"" with payload ""([^""]*)""")]
        public void WhenICreateAPOSTRequestOnTheResourceWithPayload(string resource, string headers, string payloadFile)
        {
            var headersMap = ParseHeaders(headers);
            var payloadContent = FileUtilities.LoadPayloadContent(PayloadsFilePath, payloadFile);

            _response = ApiHelper.PostApiResponse(ApiBaseUrl + resource, headersMap, payloadContent);
            SessionUtils.Set(SessionUtils.Keys.Response, _response);
        }

        [When(@"I create a POST request on the resource ""([^""]*)"" with headers ""([^""]*)""")]
        public void WhenICreateAPOSTRequestOnTheResourceWithHeaders(string resource, string headers)
        {
            var headersMap = ParseHeaders(headers);
            _response = ApiHelper.PostApiResponseNoBody(ApiBaseUrl + resource, headersMap);
            SessionUtils.Set(SessionUtils.Keys.Response, _response);
        }

        [When(@"I create a POST request with test case ""([^""]*)"" uri params ""([^""]*)"" query params ""([^""]*)"" headers ""([^""]*)"" with payload ""([^""]*)""")]
        public void WhenICreateAPOSTRequestWithTestCaseUriParamsQueryParamsHeadersWithPayload(
            string testCaseNo, string uriParams, string queryParamsFile, string headers, string payloadFile)
        {
            var headersMap = ParseHeaders(headers);
            var payloadContent = FileUtilities.LoadPayloadContent(PayloadsFilePath, payloadFile);
            var fullQueryParamsPath = Path.Combine(QueryParamsFilePath, queryParamsFile);

            _response = ApiHelper.PostApiResponseWithQueryParamsFromFileAndHeaders(
                ApiBaseUrl + uriParams, fullQueryParamsPath, testCaseNo, headersMap, payloadContent);

            SessionUtils.Set(SessionUtils.Keys.Response, _response);
        }

        [When(@"I create a POST request on the resource ""([^""]*)"" with uri params none query params none headers ""([^""]*)"" with payload ""([^""]*)"" and a dynamic ""([^""]*)"" field")]
        public void WhenICreateAPOSTRequestWithDynamicField(string resource, string headers, string payloadFile, string field)
        {
            var headersMap = ParseHeaders(headers);
            var payloadContent = FileUtilities.LoadPayloadContent(PayloadsFilePath, payloadFile);

            var newFieldValue = Guid.NewGuid().ToString();
            payloadContent = System.Text.RegularExpressions.Regex.Replace(
                payloadContent,
                $"\"{field}\"\\s*:\\s*\"[A-Za-z0-9-]+\",?",
                $"\"{field}\": \"{newFieldValue}\","
            );

            _response = ApiHelper.PostApiResponse(ApiBaseUrl + resource, headersMap, payloadContent);
            SessionUtils.Set(SessionUtils.Keys.Response, _response);
        }

        [When(@"I create a PUT request with test case ""([^""]*)"" uri params ""([^""]*)"" query params ""([^""]*)"" headers ""([^""]*)"" with payload ""([^""]*)""")]
        public void WhenICreateAPUTRequestWithTestCaseUriParamsQueryParamsHeadersWithPayload(
            string testCaseNo, string uriParams, string queryParamsFile, string headers, string payloadFile)
        {
            var headersMap = ParseHeaders(headers);
            var payloadContent = FileUtilities.LoadPayloadContent(PayloadsFilePath, payloadFile);
            var fullQueryParamsPath = Path.Combine(QueryParamsFilePath, queryParamsFile);

            _response = ApiHelper.PutApiResponseWithQueryParamsFromFileAndHeaders(
                ApiBaseUrl + uriParams, fullQueryParamsPath, testCaseNo, headersMap, payloadContent);

            SessionUtils.Set(SessionUtils.Keys.Response, _response);
        }

        [When(@"I create a PUT request on the resource ""([^""]*)"" with uri params none query params none headers ""([^""]*)"" with payload ""([^""]*)""")]
        public void WhenICreateAPUTRequestOnTheResourceWithPayload(string resource, string headers, string payloadFile)
        {
            var headersMap = ParseHeaders(headers);

            string payloadContent = string.Empty;
            if (!string.IsNullOrEmpty(payloadFile) && !payloadFile.Equals("none", StringComparison.OrdinalIgnoreCase))
            {
                payloadContent = FileUtilities.LoadPayloadContent(PayloadsFilePath, payloadFile);
            }

            _response = ApiHelper.PutApiResponse(ApiBaseUrl + resource, headersMap, payloadContent);
            SessionUtils.Set(SessionUtils.Keys.Response, _response);
        }

        [When(@"I create a PATCH request on the resource ""([^""]*)"" with uri params none query params none headers ""([^""]*)"" with payload ""([^""]*)""")]
        public void WhenICreateAPATCHRequestOnTheResourceWithPayload(string resource, string headers, string payloadFile)
        {
            var headersMap = ParseHeaders(headers);
            var payloadContent = FileUtilities.LoadPayloadContent(PayloadsFilePath, payloadFile);

            _response = ApiHelper.PatchApiResponse(ApiBaseUrl + resource, headersMap, payloadContent);
            SessionUtils.Set(SessionUtils.Keys.Response, _response);
        }

        [When(@"I create a PATCH request on the resource ""([^""]*)"" with uri params none query params none headers ""([^""]*)"" with payload none")]
        public void WhenICreateAPATCHRequestOnTheResourceWithPayloadNone(string resource, string headers)
        {
            var headersMap = ParseHeaders(headers);
            _response = ApiHelper.PatchApiResponseWithoutPayload(ApiBaseUrl + resource, headersMap);
            SessionUtils.Set(SessionUtils.Keys.Response, _response);
        }

        [When(@"I create a PATCH request with test case ""([^""]*)"" uri params ""([^""]*)"" query params ""([^""]*)"" headers ""([^""]*)"" with payload none")]
        public void WhenICreateAPATCHRequestWithTestCaseUriParamsQueryParamsHeadersWithPayloadNone(
            string testCaseNo, string uriParams, string queryParamsFile, string headers)
        {
            var headersMap = ParseHeaders(headers);
            var fullQueryParamsPath = Path.Combine(QueryParamsFilePath, queryParamsFile);

            _response = ApiHelper.PatchApiResponseWithQueryParamsFromFileAndHeaders(
                ApiBaseUrl + uriParams, fullQueryParamsPath, testCaseNo, headersMap);

            SessionUtils.Set(SessionUtils.Keys.Response, _response);
            Console.WriteLine($"********API Request(PATCH) Executed for Test Case: {testCaseNo}");
        }


        [When(@"I create a DELETE request on the resource ""([^""]*)"" with uri params none query params none headers ""([^""]*)""")]
        public void WhenICreateADELETERequestOnTheResourceWithHeaders(string resource, string headers)
        {
            var headersMap = ParseHeaders(headers);
            _response = ApiHelper.DeleteApiResponse(ApiBaseUrl + resource, headersMap);
            SessionUtils.Set(SessionUtils.Keys.Response, _response);
        }

        [When(@"I create a DELETE request with test case ""([^""]*)"" uri params ""([^""]*)"" query params ""([^""]*)"" headers ""([^""]*)"" with payload none")]
        public void WhenICreateADELETERequestWithTestCaseUriParamsQueryParamsHeadersWithPayloadNone(
            string testCaseNo, string uriParams, string queryParamsFile, string headers)
        {
            var headersMap = ParseHeaders(headers);
            var fullQueryParamsPath = Path.Combine(QueryParamsFilePath, queryParamsFile);

            _response = ApiHelper.DeleteApiResponseWithQueryParamsFromFileAndHeaders(
                ApiBaseUrl + uriParams, fullQueryParamsPath, testCaseNo, headersMap);

            SessionUtils.Set(SessionUtils.Keys.Response, _response);
            Console.WriteLine($"********API Request(DELETE) Executed for Test Case: {testCaseNo}");
        }
        private Dictionary<string, string> ParseHeaders(string headers)
        {
            var headersMap = new Dictionary<string, string>();

            if (string.IsNullOrEmpty(headers) || headers.Equals("none", StringComparison.OrdinalIgnoreCase))
            {
                return headersMap;
            }

            var pairs = headers.Split('&');
            foreach (var pair in pairs)
            {
                var kv = pair.Split('=', 2);
                if (kv.Length == 2)
                {
                    headersMap[kv[0].Trim()] = kv[1].Trim();
                }
            }

            return headersMap;
        }

        [Given(@"I load the response from session")]
        public void GivenILoadTheResponseFromSession()
        {
            _response = SessionUtils.Get<RestResponse>(SessionUtils.Keys.Response);
        }
    }
}
