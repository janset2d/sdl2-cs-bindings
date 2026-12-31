using System.CommandLine;

namespace Build.Host.Cli.Options;

public static class DumpbinOptions
{
    public static readonly Option<List<string>> DllOption = new("--dll")
    {
        Description = "A native library to analyze, repeated for more. Otool-Analyze takes the libraries that vcpkg installed when there is none.",
        Arity = ArgumentArity.OneOrMore,
    };
}
