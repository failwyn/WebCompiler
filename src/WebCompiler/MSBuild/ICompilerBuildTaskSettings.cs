namespace WebCompiler
{
    public interface ICompilerBuildTaskSettings
    {
        public string Configuration { get; }

        /// <summary>
        /// The file path of the compilerconfig.json file
        /// </summary>
        public string FileName { get; }

        /// <summary>
        /// The initial directory in the build process. This is used to resolve relative paths in the config file.
        /// </summary>
        public string StartupDirectory { get; }
    }
}
