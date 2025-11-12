using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;
using RestSharp;
using SampleAPITestingCSharp.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleAPITestingCSharp.ApiHelpers
{
    public class RetryHelper
    {
        private readonly int _maxRetries;
        private readonly int _waitMs;
        private readonly ApiHelper _apiHelper;

        public RetryHelper (ApiHelper apiHelper, int maxRetries = 60, int waitMs = 2000)
        {
            _apiHelper = apiHelper;
            _maxRetries = maxRetries;
            _waitMs = waitMs;
        }

        //GET Retry Methods

        /// <summary>
        /// Polls a GET endpoint until the expected status code is returned
        /// </summary>
        public RestResponse GetUntilStatusCode(string url, Dictionary<string, string> headers, int expectedStatus, bool urlEncodingEnabled = true)
        {
            RestResponse response = null;

            for (int i = 1; i <= _maxRetries; i++)
            {
                try
                {
                    if (urlEncodingEnabled)
                    {
                        response = _apiHelper.GetApiResponseWithHeaders(url, headers);
                    }
                    else
                    {
                        response = _apiHelper.GetApiResponseUrlEncodingDisabled(url, headers);
                    }

                    if (response != null && (int)response.StatusCode == expectedStatus)
                    {
                        SessionUtils.Set(SessionUtils.Keys.Response, response);
                        Console.WriteLine($"✅ Got expected status {expectedStatus} after {i} attempt(s)");
                        return response;
                    }

                    Console.WriteLine($"Attempt {i}/{_maxRetries}: Got status {(int)response.StatusCode}, expected {expectedStatus}. Retrying...");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Attempt {i}/{_maxRetries} failed with error: {ex.Message}");
                }

                if (i < _maxRetries)
                {
                    Thread.Sleep(_waitMs);
                }
            }

            var lastResponse = response != null ? response.Content : "(none)";
            var lastStatus = response != null ? (int)response.StatusCode : 0;
            Assert.Fail($"Never saw status {expectedStatus} after {_maxRetries} attempts. Last status: {lastStatus}\nLast response:\n{lastResponse}");
            throw new Exception("Assertion failed");
        }

        /// <summary>
        /// Polls a GET endpoint until a field equals the expected value
        /// </summary>
        public RestResponse GetUntilFieldEquals(string url, Dictionary<string, string> headers, string jsonPath, object expectedValue, bool urlEncodingEnabled = true)
        {
            RestResponse response = null;

            for (int i = 1; i <= _maxRetries; i++)
            {
                try
                {
                    if (urlEncodingEnabled)
                    {
                        response = _apiHelper.GetApiResponseWithHeaders(url, headers);
                    }
                    else
                    {
                        response = _apiHelper.GetApiResponseUrlEncodingDisabled(url, headers);
                    }

                    if (response != null && !string.IsNullOrEmpty(response.Content))
                    {
                        var json = JObject.Parse(response.Content);
                        var token = json.SelectToken(jsonPath);
                        var actualValue = token?.ToString();

                        if (expectedValue != null && expectedValue.ToString() == actualValue)
                        {
                            SessionUtils.Set(SessionUtils.Keys.Response, response);
                            Console.WriteLine($"✅ Field '{jsonPath}' equals '{expectedValue}' after {i} attempt(s)");
                            return response;
                        }

                        Console.WriteLine($"Attempt {i}/{_maxRetries}: Field '{jsonPath}' = '{actualValue}', expected '{expectedValue}'. Retrying...");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Attempt {i}/{_maxRetries} failed with error: {ex.Message}");
                }

                if (i < _maxRetries)
                {
                    Thread.Sleep(_waitMs);
                }
            }

            var lastResponse = response != null ? response.Content : "(none)";
            Assert.Fail($"Never saw value '{expectedValue}' at json path '{jsonPath}' after {_maxRetries} attempts.\nLast response:\n{lastResponse}");
            throw new Exception("Assertion failed");
        }

        /// <summary>
        /// Polls a GET endpoint until a list/array contains the expected item
        /// </summary>
        public RestResponse GetUntilListContains(string url, Dictionary<string, string> headers, string jsonPath, object expectedItem, bool urlEncodingEnabled = true)
        {
            RestResponse response = null;

            for (int i = 1; i <= _maxRetries; i++)
            {
                try
                {
                    if (urlEncodingEnabled)
                    {
                        response = _apiHelper.GetApiResponseWithHeaders(url, headers);
                    }
                    else
                    {
                        response = _apiHelper.GetApiResponseUrlEncodingDisabled(url, headers);
                    }

                    if (response != null && !string.IsNullOrEmpty(response.Content))
                    {
                        var json = JObject.Parse(response.Content);
                        var token = json.SelectToken(jsonPath);

                        if (token is JArray array)
                        {
                            var list = array.Select(t => t.ToString()).ToList();
                            if (list.Contains(expectedItem.ToString()))
                            {
                                SessionUtils.Set(SessionUtils.Keys.Response, response);
                                Console.WriteLine($"✅ List at '{jsonPath}' contains '{expectedItem}' after {i} attempt(s)");
                                return response;
                            }

                            Console.WriteLine($"Attempt {i}/{_maxRetries}: List at '{jsonPath}' does not contain '{expectedItem}'. Current count: {list.Count}. Retrying...");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Attempt {i}/{_maxRetries} failed with error: {ex.Message}");
                }

                if (i < _maxRetries)
                {
                    Thread.Sleep(_waitMs);
                }
            }

            var lastResponse = response != null ? response.Content : "(none)";
            Assert.Fail($"Never saw value '{expectedItem}' in the array at json path '{jsonPath}' after {_maxRetries} attempts.\nLast response:\n{lastResponse}");
            throw new Exception("Assertion failed");
        }

        /// <summary>
        /// Polls a GET endpoint until a list/array is not empty
        /// </summary>
        public RestResponse GetUntilListNotEmpty(string url, Dictionary<string, string> headers, string jsonPath, bool urlEncodingEnabled = true)
        {
            RestResponse response = null;

            for (int i = 1; i <= _maxRetries; i++)
            {
                try
                {
                    if (urlEncodingEnabled)
                    {
                        response = _apiHelper.GetApiResponseWithHeaders(url, headers);
                    }
                    else
                    {
                        response = _apiHelper.GetApiResponseUrlEncodingDisabled(url, headers);
                    }

                    if (response != null && !string.IsNullOrEmpty(response.Content))
                    {
                        var json = JObject.Parse(response.Content);
                        var token = json.SelectToken(jsonPath);

                        if (token is JArray array && array.Count > 0)
                        {
                            SessionUtils.Set(SessionUtils.Keys.Response, response);
                            Console.WriteLine($"✅ List at '{jsonPath}' is not empty (count: {array.Count}) after {i} attempt(s)");
                            return response;
                        }

                        var count = (token is JArray arr) ? arr.Count : 0;
                        Console.WriteLine($"Attempt {i}/{_maxRetries}: List at '{jsonPath}' is empty (count: {count}). Retrying...");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Attempt {i}/{_maxRetries} failed with error: {ex.Message}");
                }

                if (i < _maxRetries)
                {
                    Thread.Sleep(_waitMs);
                }
            }

            var lastResponse = response != null ? response.Content : "(none)";
            Assert.Fail($"Never saw a non-empty array at json path '{jsonPath}' after {_maxRetries} attempts.\nLast response:\n{lastResponse}");
            throw new Exception("Assertion failed");
        }

        /// <summary>
        /// Polls a GET endpoint until a JSON node matches the expected value
        /// </summary>
        public RestResponse GetUntilJsonNodeMatches(string url, Dictionary<string, string> headers, string jsonPath, JToken expectedNode, bool urlEncodingEnabled = true)
        {
            RestResponse response = null;

            for (int i = 1; i <= _maxRetries; i++)
            {
                try
                {
                    if (urlEncodingEnabled)
                    {
                        response = _apiHelper.GetApiResponseWithHeaders(url, headers);
                    }
                    else
                    {
                        response = _apiHelper.GetApiResponseUrlEncodingDisabled(url, headers);
                    }

                    if (response != null && !string.IsNullOrEmpty(response.Content))
                    {
                        var json = JObject.Parse(response.Content);
                        var actualNode = json.SelectToken(jsonPath);

                        if (JToken.DeepEquals(actualNode, expectedNode))
                        {
                            SessionUtils.Set(SessionUtils.Keys.Response, response);
                            Console.WriteLine($"✅ JSON node at '{jsonPath}' matches expected after {i} attempt(s)");
                            return response;
                        }

                        Console.WriteLine($"Attempt {i}/{_maxRetries}: JSON node at '{jsonPath}' does not match. Retrying...");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Attempt {i}/{_maxRetries} failed with error: {ex.Message}");
                }

                if (i < _maxRetries)
                {
                    Thread.Sleep(_waitMs);
                }
            }

            var lastResponse = response != null ? response.Content : "(none)";
            Assert.Fail($"Never saw the matching response at json path '{jsonPath}' after {_maxRetries} attempts.\nLast response:\n{lastResponse}\nExpected json node:\n{expectedNode}");
            throw new Exception("Assertion failed");
        }

        /// <summary>
        /// Polls a GET endpoint until the entire response matches the expected JSON
        /// </summary>
        public RestResponse GetUntilResponseMatches(string url, Dictionary<string, string> headers, JToken expectedResponse, bool urlEncodingEnabled = true)
        {
            RestResponse response = null;

            for (int i = 1; i <= _maxRetries; i++)
            {
                try
                {
                    if (urlEncodingEnabled)
                    {
                        response = _apiHelper.GetApiResponseWithHeaders(url, headers);
                    }
                    else
                    {
                        response = _apiHelper.GetApiResponseUrlEncodingDisabled(url, headers);
                    }

                    if (response != null && !string.IsNullOrEmpty(response.Content))
                    {
                        var actualResponse = JToken.Parse(response.Content);

                        if (JToken.DeepEquals(actualResponse, expectedResponse))
                        {
                            SessionUtils.Set(SessionUtils.Keys.Response, response);
                            Console.WriteLine($"✅ Response matches expected after {i} attempt(s)");
                            return response;
                        }

                        Console.WriteLine($"Attempt {i}/{_maxRetries}: Response does not match expected. Retrying...");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Attempt {i}/{_maxRetries} failed with error: {ex.Message}");
                }

                if (i < _maxRetries)
                {
                    Thread.Sleep(_waitMs);
                }
            }

            var lastResponse = response != null ? response.Content : "(none)";
            Assert.Fail($"Never saw the matching response after {_maxRetries} attempts.\nLast response:\n{lastResponse}\nExpected response:\n{expectedResponse}");
            throw new Exception("Assertion failed");
        }

        /// <summary>
        /// Polls a GET endpoint until a field exists in the response
        /// </summary>
        public RestResponse GetUntilFieldExists(string url, Dictionary<string, string> headers, string jsonPath, bool urlEncodingEnabled = true)
        {
            RestResponse response = null;

            for (int i = 1; i <= _maxRetries; i++)
            {
                try
                {
                    if (urlEncodingEnabled)
                    {
                        response = _apiHelper.GetApiResponseWithHeaders(url, headers);
                    }
                    else
                    {
                        response = _apiHelper.GetApiResponseUrlEncodingDisabled(url, headers);
                    }

                    if (response != null && !string.IsNullOrEmpty(response.Content))
                    {
                        var json = JObject.Parse(response.Content);
                        var token = json.SelectToken(jsonPath);

                        if (token != null)
                        {
                            SessionUtils.Set(SessionUtils.Keys.Response, response);
                            Console.WriteLine($"✅ Field '{jsonPath}' exists after {i} attempt(s)");
                            return response;
                        }

                        Console.WriteLine($"Attempt {i}/{_maxRetries}: Field '{jsonPath}' does not exist. Retrying...");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Attempt {i}/{_maxRetries} failed with error: {ex.Message}");
                }

                if (i < _maxRetries)
                {
                    Thread.Sleep(_waitMs);
                }
            }

            var lastResponse = response != null ? response.Content : "(none)";
            Assert.Fail($"Field '{jsonPath}' never appeared after {_maxRetries} attempts.\nLast response:\n{lastResponse}");
            throw new Exception("Assertion failed");
        }

        //#endregion

        // Note: POST/PATCH/DELETE retry methods can be added here as needed
        // The Java implementation notes that most race conditions occur with GETs
    }
}
