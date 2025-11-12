using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleAPITestingCSharp.Utils
{
    public class JsonUtilities
    {
        public string GetFieldValue(RestResponse response, string fieldPath)
        {
            if (string.IsNullOrEmpty(response.Content))
                return null;

            try
            {
                var json = JObject.Parse(response.Content);
                var token = json.SelectToken(fieldPath);
                return token?.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting field value: {ex.Message}");
                return null;
            }
        }

        public void WriteDataToJsonFile(string fileName, string key, string data)
        {
            var dataToWrite = new Dictionary<string, string>
            {
                { key, data }
            };

            try
            {
                var jsonContent = JsonConvert.SerializeObject(dataToWrite, Formatting.Indented);
                File.WriteAllText(fileName, jsonContent);
                Console.WriteLine("*******JSON file written successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing JSON file: {ex.Message}");
            }
        }

        public bool JsonContainsKey(string jsonString, string key)
        {
            try
            {
                var json = JObject.Parse(jsonString);
                return json.ContainsKey(key);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking JSON key: {ex.Message}");
                return false;
            }
        }

        public string ConvertToJsonString(object obj)
        {
            return JsonConvert.SerializeObject(obj, Formatting.Indented);
        }

        public int GetArraySize(RestResponse response, string arrayFieldPath)
        {
            try
            {
                var json = JObject.Parse(response.Content);
                var token = json.SelectToken(arrayFieldPath);

                if (token is JArray array)
                {
                    return array.Count;
                }

                Console.WriteLine($"Field is not an array: {arrayFieldPath}");
                return -1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting array size: {ex.Message}");
                return -1;
            }
        }

        public bool ValidateJsonSchema(string jsonContent, string schemaPath)
        {
            try
            {
                var schemaContent = File.ReadAllText(schemaPath);
                var schema = JSchema.Parse(schemaContent);
                var json = JToken.Parse(jsonContent);

                return json.IsValid(schema, out IList<string> errors);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Schema validation error: {ex.Message}");
                return false;
            }
        }

        public Dictionary<string, string> LoadJsonAsMap(string jsonFilePath)
        {
            try
            {
                var jsonContent = File.ReadAllText(jsonFilePath);
                var map = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonContent);

                // Replace placeholders with random values
                var uniqueValue = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
                SessionUtils.Set("RANDOM_INT", uniqueValue);

                if (map != null)
                {
                    var updatedMap = new Dictionary<string, string>();
                    foreach (var kvp in map)
                    {
                        updatedMap[kvp.Key] = kvp.Value.Replace("${RANDOM_INT}", uniqueValue)
                                                        .Replace("${{RANDOM_INT}}", uniqueValue);
                    }
                    return updatedMap;
                }

                return new Dictionary<string, string>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading JSON as map: {ex.Message}"); 
                throw;
            }
        }
    }
}
