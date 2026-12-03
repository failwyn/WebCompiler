using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WebCompiler.Config;

namespace WebCompiler
{
    /// <summary>
    /// Base class containing methods to all extensions options
    /// </summary>
    public abstract class BaseOptions<T> where T : BaseOptions<T>, new()
    {
        /// <summary>
        /// Loads the options based on the config object
        /// </summary>
        public static T FromConfig(ConfigEntry config)
        {
            ConfigMsBuild msBuildConfig = config as ConfigMsBuild;
            string defaultFile = config.FileName + ".defaults";

            if (msBuildConfig != null)
            {
                List<string> configsToTry = new List<string> {
                    defaultFile.Replace(".defaults", $".{msBuildConfig.Configuration}"),
                    defaultFile,
                };
                if (!string.IsNullOrEmpty(msBuildConfig.StartupDirectory))
                {
                    configsToTry.Add($"{msBuildConfig.StartupDirectory}\\" + 
                        defaultFile.Replace(".defaults", $".{msBuildConfig.Configuration}"));
                    configsToTry.Add($"{msBuildConfig.StartupDirectory}\\{defaultFile}");
                }

                foreach(string fileToTry in configsToTry)
                {
                    if (File.Exists(fileToTry))                        
                    { 
                        defaultFile = fileToTry; 
                        break; 
                    }
                }
            }

            T options = new T();

            if (File.Exists(defaultFile))
            {
                JObject json = JObject.Parse(File.ReadAllText(defaultFile));
                var jsonOptions = json["compilers"][options.CompilerFileName];

                // backwards compatibility for default files that have not been updated
                if(jsonOptions == null && options.CompilerFileName.Equals("nodesass", StringComparison.OrdinalIgnoreCase))
                {
                    jsonOptions = json["compilers"]["sass"];
                }

                // backwards compatibility with old default value for loadPaths
                if (jsonOptions != null)
                    options = JsonConvert.DeserializeObject<T>(jsonOptions.ToString().Replace("[]", "\"\""));
            }

            options.LoadSettings(config);

            return options;
        }

        /// <summary>
        /// The file name should match the compiler name
        /// </summary>
        protected abstract string CompilerFileName { get; }

        /// <summary>
        /// Load the settings from the config object
        /// </summary>
        protected virtual void LoadSettings(ConfigEntry config)
        {
            var sourceMap = GetValue(config, "sourceMap");
            if (sourceMap != null)
                SourceMap = sourceMap.ToLowerInvariant() == "true";
        }

        /// <summary>
        /// Generate Source Map v3
        /// </summary>
        [JsonProperty("sourceMap")]
        public bool SourceMap { get; set; }

        /// <summary>
        /// Gets a value from a string keyed dictionary
        /// </summary>
        protected string GetValue(ConfigEntry config, string key)
        {
            if (config.Options.ContainsKey(key))
                return config.Options[key].ToString();

            return null;
        }
    }
}
