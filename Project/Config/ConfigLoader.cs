using Microsoft.Extensions.Configuration;

namespace BlackholeProject.Utilities.Config
{
    /// <summary>
    /// This class handles config input and output. It also loads both the global and local and handles layering them.
    /// </summary>
    public class ConfigLoader
    {
        /// <summary>
        /// Generates a config loader for the system
        /// </summary>
        /// <param name="path">Path of the local config to be accessed</param>
        public ConfigLoader(String path)
        {
            System.Console.WriteLine(path);
        }

        /// <summary>
        /// Returns result from config
        /// </summary>
        /// <param name="arg">Argument to be used to get result from .json</param>
        /// <returns></returns>
        public String GetConfig(String arg)
        {
            return ParseConfig(arg);
        }

        /// <summary>
        /// Takes both the config files as defined by path and loads them both
        /// </summary>
        private void LoadConfigs(String path)
        {
            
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
    }
}

