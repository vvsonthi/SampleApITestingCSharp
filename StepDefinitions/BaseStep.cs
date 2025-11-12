using RestSharp;
using SampleAPITestingCSharp.ApiHelpers;
using SampleAPITestingCSharp.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleAPITestingCSharp.StepDefinitions
{
    public abstract class BaseStep
    {
        // Common path variables
        protected string ApiBaseUrl { get; set; }
        protected string PayloadsFilePath { get; set; }
        protected string SchemaFilePath { get; set; }
        protected string QueryParamsFilePath { get; set; }
        protected string TestFilePath { get; set; }

        // Helpers
        protected ApiHelper ApiHelper { get; set; }
        protected JsonUtilities JsonUtilities { get; set; }
        protected RetryHelper RetryHelper { get; set; }
        protected RestResponse _response { get; set; }

       

        protected void InitializeServicePaths(string serviceName)
        {
            var serviceNameFormatted = serviceName.Replace(" ", "");

            ApiBaseUrl = serviceName.Trim().ToLower().Replace(" ", "-").Replace("/", "-");
            PayloadsFilePath = $"TestData/Payloads/{serviceNameFormatted}/";
            QueryParamsFilePath = $"TestData/QueryParams/{serviceNameFormatted}/";
            SchemaFilePath = $"Schemas/{serviceNameFormatted}/";

            SessionUtils.Set(SessionUtils.Keys.ApiBaseUrl, ApiBaseUrl);
            SessionUtils.Set(SessionUtils.Keys.PayloadsPath, PayloadsFilePath);
            SessionUtils.Set(SessionUtils.Keys.SchemaPath, SchemaFilePath);
            SessionUtils.Set(SessionUtils.Keys.QueryParamsPath, QueryParamsFilePath);
            SessionUtils.Set(SessionUtils.Keys.TestFilesPath, TestFilePath);
            SessionUtils.Set(SessionUtils.Keys.QueryParamsPath, QueryParamsFilePath);

        }
    }
}
