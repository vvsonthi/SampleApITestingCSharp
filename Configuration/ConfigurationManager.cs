using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleAPITestingCSharp.Configuration
{
    internal class ConfigurationManager
    {
        private static string _baseUrl;

        public static string GetBaseUrl()
        {
            if (string.IsNullOrEmpty(_baseUrl))
            {
                // Try to get from environment variable first
                _baseUrl = Environment.GetEnvironmentVariable("API_BASE_URL");

                // If not set, use default
                if (string.IsNullOrEmpty(_baseUrl))
                {
                    _baseUrl = "http://localhost:8080"; // Default value
                }
            }

            return _baseUrl;
        }

        public static void SetBaseUrl(string baseUrl)
        {
            _baseUrl = baseUrl;
        }
    }
}
