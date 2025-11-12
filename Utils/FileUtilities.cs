using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleAPITestingCSharp.Utils
{
    public class FileUtilities
    {
        public static string LoadPayloadContent(string payloadDirectory, string fileName)
        {
            try
            {
                var filePath = Path.Combine(payloadDirectory, fileName);
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"Payload file not found: {filePath}");
                }
                return File.ReadAllText(filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading payload content: {ex.Message}");
                throw;
            }
        }

        public static string GetAbsolutePath(string relativePath)
        {
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            return Path.Combine(baseDirectory, relativePath);
        }

        public static string ConvertJsonContentAsString(string jsonFilePath)
        {
            try
            {
                if (!File.Exists(jsonFilePath))
                {
                    throw new FileNotFoundException($"JSON file not found: {jsonFilePath}");
                }
                return File.ReadAllText(jsonFilePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error converting JSON content: {ex.Message}");
                throw;
            }
        }

        public static JObject GetRootNode(string directory, string fileName)
        {
            try
            {
                var filePath = Path.Combine(directory, fileName);

                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"File not found: {filePath}");
                }

                var jsonContent = File.ReadAllText(filePath);
                return JObject.Parse(jsonContent);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting root node: {ex.Message}");
                throw;
            }
        }

        public static FileInfo LoadMultiPartFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Multipart file not found: {filePath}");
            }
            return new FileInfo(filePath);
        }
    }
}
