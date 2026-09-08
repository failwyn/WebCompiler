namespace WebCompiler.Config
{
    class ConfigMsBuild: ConfigEntry
    {
        public ConfigMsBuild(ICompilerBuildTaskSettings buildSettings, ConfigEntry c, string fileName)
            : base(c)
        {
            Configuration = buildSettings.Configuration;
            StartupDirectory = buildSettings.StartupDirectory;
            FileName = fileName;
        }

        /// <summary>
        /// Usually the build flavor , such as "Debug" or "Release". This is used to determine which config file to use
        /// when multiple config files exist for the same project.
        /// </summary>
        public string Configuration { get; set; }

        /// <summary>
        /// The directory in which the compiler was started. This is used to resolve relative paths in the config file.
        /// </summary>
        public string StartupDirectory { get; set; }
    }
}
