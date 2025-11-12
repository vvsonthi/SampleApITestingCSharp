using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleAPITestingCSharp.Utils
{
    public class SessionUtils
    {
        [ThreadStatic]
        private static Dictionary<string, object> _sessionData;

        private static Dictionary<string, object> SessionData
        {
            get
            {
                if (_sessionData == null)
                {
                    _sessionData = new Dictionary<string, object>();
                }
                return _sessionData;
            }
        }

        public static void Set(string key, object value)
        {
            SessionData[key] = value;
        }

        public static T Get<T>(string key)
        {
            if (SessionData.ContainsKey(key))
            {
                return (T)SessionData[key];
            }

            throw new KeyNotFoundException($"Session key '{key}' not found");
        }

        public static object Get(string key)
        {
            if (SessionData.ContainsKey(key))
            {
                return SessionData[key];
            }

            throw new KeyNotFoundException($"Session key '{key}' not found");
        }

        public static bool TryGet<T>(string key, out T value)
        {
            if (SessionData.ContainsKey(key))
            {
                value = (T)SessionData[key];
                return true;
            }

            value = default(T);
            return false;
        }

        public static bool Contains(string key)
        {
            return SessionData.ContainsKey(key);
        }

        public static void Clear()
        {
            SessionData.Clear();
        }

        public static void Remove(string key)
        {
            if (SessionData.ContainsKey(key))
            {
                SessionData.Remove(key);
            }
        }

        // Common session keys (enums for usage later)
        public static class Keys
        {
            public const string Response = "Response";
            public const string RandomInt = "RANDOM_INT";
            public const string TestCaseNo = "TestCaseNo";
            public const string ApiBaseUrl = "ApiBaseUrl";
            public const string PayloadsPath = "PayloadsPath";
            public const string SchemaPath = "SchemaPath";
            public const string QueryParamsPath = "QueryParamsPath";
            public const string TestFilesPath = "TestFilesPath";
        }
    }
}

