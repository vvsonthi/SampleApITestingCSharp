using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleAPITestingCSharp.ApiHelpers
{
    public class ApiHelper
    {
        
        private readonly RestClient _client;
        private readonly string _baseUrl;

        public ApiHelper()
        {
            _baseUrl = Configuration.ConfigurationManager.GetBaseUrl();
            Console.WriteLine($"************** My Environment URL is: {_baseUrl}");

            var options = new RestClientOptions(_baseUrl)
            {
                Timeout = TimeSpan.FromSeconds(60)
            };
            _client = new RestClient(options);
        }

       

        public RestResponse GetApiResponse(string resource)
        {
            var request = new RestRequest(resource, Method.Get);
            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        public RestResponse GetApiResponseWithPathParams(string resource, string pathVariable, string pathValue)
        {
            var request = new RestRequest(resource, Method.Get);
            request.AddUrlSegment(pathVariable, pathValue);
            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        public RestResponse GetApiResponseWithQueryParams(string resource, string queryParam)
        {
            var request = new RestRequest(resource, Method.Get);
            var queryParams = ParseQueryParams(queryParam);

            foreach (var param in queryParams)
            {
                request.AddQueryParameter(param.Key, param.Value);
            }

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        public RestResponse GetApiResponseWithQueryParamsFromFile(string resource, string queryParamsFile, string testCaseNo)
        {
            var request = new RestRequest(resource, Method.Get);
            var queryParams = Utils.QueryParamReader.GetQueryParamsFromFile(queryParamsFile, testCaseNo);

            foreach (var param in queryParams)
            {
                request.AddQueryParameter(param.Key, param.Value);
            }

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        public RestResponse GetApiResponseWithQueryParamsFromFileAndHeaders(
            string resource, string queryParamsFile, string testCaseNo, Dictionary<string, string> headers)
        {
            var request = new RestRequest(resource, Method.Get);
            var queryParams = Utils.QueryParamReader.GetQueryParamsFromFile(queryParamsFile, testCaseNo);

            foreach (var param in queryParams)
            {
                request.AddQueryParameter(param.Key, param.Value);
            }

            AddHeaders(request, headers);

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        public RestResponse GetApiResponseWithHeaders(string resource, Dictionary<string, string> headers)
        {
            var request = new RestRequest(resource, Method.Get);
            AddHeaders(request, headers);

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        public RestResponse GetApiResponseUrlEncodingDisabled(string resource, Dictionary<string, string> headers)
        {
            var options = new RestClientOptions(_baseUrl)
            {
                Timeout = TimeSpan.FromSeconds(60)
            };
            var client = new RestClient(options);

            var request = new RestRequest(resource, Method.Get);
            AddHeaders(request, headers);

            var response = client.Execute(request);
            LogRequest(request, response);
            return response;
        }


        public RestResponse PostApiResponse(string resource, Dictionary<string, string> headers, string payload)
        {
            var request = new RestRequest(resource, Method.Post);
            AddHeaders(request, headers);
            request.AddStringBody(payload, ContentType.Json);

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        public RestResponse PostApiResponseNoBody(string resource, Dictionary<string, string> headers)
        {
            var request = new RestRequest(resource, Method.Post);
            AddHeaders(request, headers);

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        public RestResponse PostApiResponseWithQueryParamsFromFileAndHeaders(
            string resource, string queryParamsFile, string testCaseNo,
            Dictionary<string, string> headers, string payload)
        {
            var request = new RestRequest(resource, Method.Post);
            var queryParams = Utils.QueryParamReader.GetQueryParamsFromFile(queryParamsFile, testCaseNo);

            foreach (var param in queryParams)
            {
                request.AddQueryParameter(param.Key, param.Value);
            }

            AddHeaders(request, headers);
            request.AddStringBody(payload, ContentType.Json);

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        public RestResponse PostMultipartWithQueryParamsAndHeaders(
            string resource, string queryParamsFile, string testCaseNo,
            Dictionary<string, string> headers, string fileToUpload,
            string metadataFilePath, string fieldName)
        {
            var request = new RestRequest(resource, Method.Post);
            var queryParams = Utils.QueryParamReader.GetQueryParamsFromFile(queryParamsFile, testCaseNo);

            foreach (var param in queryParams)
            {
                request.AddQueryParameter(param.Key, param.Value);
            }

            AddHeaders(request, headers);

            // Add file
            request.AddFile(fieldName, fileToUpload);

            // Add metadata
            var metadataContent = File.ReadAllText(metadataFilePath);
            request.AddStringBody(metadataContent, ContentType.Json);

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        public RestResponse PostMultipartWithQueryParamsAndHeadersNoMetadata(
            string resource, string queryParamsFile, string testCaseNo,
            Dictionary<string, string> headers, string fileToUpload, string fieldName)
        {
            var request = new RestRequest(resource, Method.Post);
            var queryParams = Utils.QueryParamReader.GetQueryParamsFromFile(queryParamsFile, testCaseNo);

            foreach (var param in queryParams)
            {
                request.AddQueryParameter(param.Key, param.Value);
            }

            AddHeaders(request, headers);
            request.AddFile(fieldName, fileToUpload);

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        public RestResponse PostMultipartWithFormBodyAndHeaders(
            string resource, Dictionary<string, string> headers,
            Dictionary<string, string> formBodyFields, string fileToUpload, string uploadOptionName)
        {
            var request = new RestRequest(resource, Method.Post);
            AddHeaders(request, headers);

            foreach (var field in formBodyFields)
            {
                request.AddParameter(field.Key, field.Value);
            }

            request.AddFile(uploadOptionName, fileToUpload);

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        

        public RestResponse PutApiResponse(string resource, Dictionary<string, string> headers, string payload)
        {
            var request = new RestRequest(resource, Method.Put);
            AddHeaders(request, headers);
            request.AddStringBody(payload, ContentType.Json);

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        public RestResponse PutApiResponseWithQueryParamsFromFileAndHeaders(
            string resource, string queryParamsFile, string testCaseNo,
            Dictionary<string, string> headers, string payload)
        {
            var request = new RestRequest(resource, Method.Put);
            var queryParams = Utils.QueryParamReader.GetQueryParamsFromFile(queryParamsFile, testCaseNo);

            foreach (var param in queryParams)
            {
                request.AddQueryParameter(param.Key, param.Value);
            }

            AddHeaders(request, headers);
            request.AddStringBody(payload, ContentType.Json);

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        public RestResponse PutMultipartWithBodyAndHeaders(
            string resource, Dictionary<string, string> headers,
            string fileToUpload, JObject metadata)
        {
            var request = new RestRequest(resource, Method.Put);
            AddHeaders(request, headers);

            foreach (var prop in metadata.Properties())
            {
                if (prop.Name.Equals("file", StringComparison.OrdinalIgnoreCase))
                {
                    request.AddFile("file", fileToUpload);
                }
                else
                {
                    request.AddParameter(prop.Name, prop.Value.ToString());
                }
            }

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

      

        public RestResponse PatchApiResponse(string resource, Dictionary<string, string> headers, string payload)
        {
            var request = new RestRequest(resource, Method.Patch);
            AddHeaders(request, headers);
            request.AddStringBody(payload, ContentType.Json);

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        public RestResponse PatchApiResponseWithoutPayload(string resource, Dictionary<string, string> headers)
        {
            var request = new RestRequest(resource, Method.Patch);
            AddHeaders(request, headers);

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        public RestResponse PatchApiResponseWithQueryParamsFromFileAndHeaders(
            string resource, string queryParamsFile, string testCaseNo,
            Dictionary<string, string> headers)
        {
            var request = new RestRequest(resource, Method.Patch);
            var queryParams = Utils.QueryParamReader.GetQueryParamsFromFile(queryParamsFile, testCaseNo);

            foreach (var param in queryParams)
            {
                request.AddQueryParameter(param.Key, param.Value);
            }

            AddHeaders(request, headers);

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        public RestResponse PatchApiResponseWithQueryParamsFromFileNoHeaders(
            string resource, string queryParamsFile, string testCaseNo)
        {
            var request = new RestRequest(resource, Method.Patch);
            var queryParams = Utils.QueryParamReader.GetQueryParamsFromFile(queryParamsFile, testCaseNo);

            foreach (var param in queryParams)
            {
                request.AddQueryParameter(param.Key, param.Value);
            }

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

  

        public RestResponse DeleteApiResponse(string resource, Dictionary<string, string> headers)
        {
            var request = new RestRequest(resource, Method.Delete);
            AddHeaders(request, headers);

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }

        public RestResponse DeleteApiResponseWithQueryParamsFromFileAndHeaders(
            string resource, string queryParamsFile, string testCaseNo,
            Dictionary<string, string> headers)
        {
            var request = new RestRequest(resource, Method.Delete);
            var queryParams = Utils.QueryParamReader.GetQueryParamsFromFile(queryParamsFile, testCaseNo);

            foreach (var param in queryParams)
            {
                request.AddQueryParameter(param.Key, param.Value);
            }

            AddHeaders(request, headers);

            var response = _client.Execute(request);
            LogRequest(request, response);
            return response;
        }


        private Dictionary<string, string> ParseQueryParams(string queryParam)
        {
            var queryParamMap = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(queryParam))
                return queryParamMap;

            var queryPairs = queryParam.Split(',');
            foreach (var pair in queryPairs)
            {
                var keyValue = pair.Split('=');
                if (keyValue.Length == 2)
                {
                    queryParamMap[keyValue[0].Trim()] = keyValue[1].Trim();
                }
            }

            return queryParamMap;
        }

        private void AddHeaders(RestRequest request, Dictionary<string, string> headers)
        {
            if (headers != null && headers.Any())
            {
                foreach (var header in headers)
                {
                    request.AddHeader(header.Key, header.Value);
                }
            }
        }

        private void LogRequest(RestRequest request, RestResponse response)
        {
            Console.WriteLine($"Request: {request.Method} {request.Resource}");
            Console.WriteLine($"Response Status: {response.StatusCode} - {response.StatusDescription}");
        }

        public string GetValueFromResponse(RestResponse _response, string field)
        {
            var json = JObject.Parse(_response.Content);
            return json.SelectToken(field)?.ToString();
        }

    
}
}
