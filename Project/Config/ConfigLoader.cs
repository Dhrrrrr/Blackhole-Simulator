using System.Text.Json;
using System.Text.Json.Nodes;

namespace BlackholeProject.Utilities.Config
{
    /// <summary>
    /// This class handles config input and output. It also loads both the global and local and handles layering them.
    /// </summary>
    public class ConfigLoader
    {
        private readonly JsonObject CombinedConfig = new();

        /// <summary>
        /// Generates a config loader for the system
        /// </summary>
        /// <param name="path">Path of the local config to be accessed</param>
        public ConfigLoader(String path)
        {
            String globalPath = "./Config/Config.json";


            LoadConfigs(globalPath);
            LoadConfigs(path);
        }

        /// <summary>
        /// Returns result from config
        /// </summary>
        /// <param name="arg">Argument to be used to get result from .json</param>
        /// <returns>Value of item</returns>
        public T GetValue<T>(String arg)
        {
            // Copy the config into local variable
            JsonNode? node = CombinedConfig;

            // Split each argument by the . and go through until ending found
            foreach (string key in arg.Split('.'))
            {
                node = node?[key];

                if (node == null) throw new KeyNotFoundException("Failed to locate key for argument " + arg);
            }

            // Return the final node result
            return node.Deserialize<T>() ?? throw new InvalidDataException($"Could not convert '{arg}' to {typeof(T).Name}.");
        }

        /// <summary>
        /// Takes both the config files as defined by path and loads them both
        /// </summary>
        private void LoadConfigs(String path)
        {
            // Throw exception if files doesn't exist
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Configuration file could not be found: {path}");
            } 

            // Check its valid object
            JsonNode? node = JsonNode.Parse(File.ReadAllText(path));

            if (node is not JsonObject json) {
                throw new InvalidDataException($"Invalid JSON configuration: {path}");
            }

            MergeJson(CombinedConfig, json);
        }

        /// <summary>
        /// Internal private representation of GetConfig. Used to find a config in the json files.
        /// </summary>
        /// <param name="arg">Argument to be used to get result from json</param>
        /// <returns></returns>
        private String ParseConfig(String arg)
        {
            return "";
        }

        /// <summary>
        /// Recursive function to merge json's
        /// </summary>
        /// <param name="target">Json to put into</param>
        /// <param name="source">Source json file to add from</param>
        private void MergeJson(JsonNode? target, JsonNode? source)
        {
            // End if input is invalid
            if (target is not JsonObject targetObj || source is not JsonObject sourceObj)
            {
                return;
            }

            // Go through each property and add it
            foreach (var property in sourceObj)
            {
                // If in both then recur through
                if (property.Value is JsonObject sourceChildObj && targetObj[property.Key] is JsonObject targetChildObj)
                {
                    MergeJson(targetChildObj, sourceChildObj);
                }
                else
                {
                    targetObj[property.Key] = property.Value?.DeepClone();
                }
            }
        }
    }
}

