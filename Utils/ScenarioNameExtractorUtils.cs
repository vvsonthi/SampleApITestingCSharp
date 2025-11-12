using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleAPITestingCSharp.Utils
{
    public class ScenarioNameExtractorUtils
    {
        /// <summary>
        /// Gets the current scenario name from ScenarioContext
        /// </summary>
        public static string GetScenarioName(ScenarioContext scenarioContext)
        {
            return scenarioContext?.ScenarioInfo?.Title ?? "Unknown Scenario";
        }

        /// <summary>
        /// Gets the current scenario tags from ScenarioContext
        /// </summary>
        public static string[] GetScenarioTags(ScenarioContext scenarioContext)
        {
            return scenarioContext?.ScenarioInfo?.Tags ?? new string[0];
        }

        /// <summary>
        /// Gets the current feature name from FeatureContext
        /// </summary>
        public static string GetFeatureName(FeatureContext featureContext)
        {
            return featureContext?.FeatureInfo?.Title ?? "Unknown Feature";
        }

        /// <summary>
        /// Checks if scenario has a specific tag
        /// </summary>
        public static bool HasTag(ScenarioContext scenarioContext, string tag)
        {
            var tags = GetScenarioTags(scenarioContext);
            foreach (var t in tags)
            {
                if (t.Equals(tag, System.StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Gets a formatted scenario identifier (feature + scenario)
        /// </summary>
        public static string GetScenarioIdentifier(ScenarioContext scenarioContext, FeatureContext featureContext)
        {
            var featureName = GetFeatureName(featureContext);
            var scenarioName = GetScenarioName(scenarioContext);
            return $"{featureName} - {scenarioName}";
        }
    }
}
