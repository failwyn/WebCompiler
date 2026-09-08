namespace WebCompiler
{
    internal interface ICompiler
    {
        CompilerResult Compile(ConfigEntry config);
    }
}