using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleAPITestingCSharp.Utils
{
    public class QueryParamReader
    {
        public static Dictionary<string, string> GetQueryParamsFromFile(string queryParamsFile, string testCaseNo)
        {
            var queryParams = new Dictionary<string, string>();

            try
            {
                if (!File.Exists(queryParamsFile))
                    throw new FileNotFoundException($"Query params file not found: {queryParamsFile}");

                var lines = File.ReadAllLines(queryParamsFile)
                                .Where(l => !string.IsNullOrWhiteSpace(l))
                                .ToArray();

                if (lines.Length == 0)
                {
                    Console.WriteLine($"Query params file is empty: {queryParamsFile}");
                    return queryParams;
                }

                // Find the test case line
                var line = lines.FirstOrDefault(l => l.StartsWith(testCaseNo + ":", StringComparison.OrdinalIgnoreCase));
                if (line == null)
                {
                    Console.WriteLine($"Test case {testCaseNo} not found in {queryParamsFile}");
                    return queryParams;
                }

                // Split the line into test case and query string
                var parts = line.Split(new[] { ':' }, 2);
                if (parts.Length == 2)
                {
                    queryParams = ParseQueryParamsString(parts[1]);
                }

                Console.WriteLine($"Loaded {queryParams.Count} query parameters for test case {testCaseNo}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading query params from file: {ex.Message}");
                throw;
            }

            return queryParams;
        }

        public static Dictionary<string, string> ParseQueryParamsString(string queryParamString)
        {
            var queryParams = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(queryParamString) ||
                queryParamString.Equals("none", StringComparison.OrdinalIgnoreCase))
            {
                return queryParams;
            }

            var pairs = queryParamString.Split('&');
            foreach (var pair in pairs)
            {
                var keyValue = pair.Split('=');
                if (keyValue.Length == 2)
                {
                    queryParams[keyValue[0].Trim()] = keyValue[1].Trim();
                }
            }

            return queryParams;
        }
    }
}
