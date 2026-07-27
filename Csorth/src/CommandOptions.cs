using DotNetCampus.Cli.Compiler;

namespace Csorth.src
{
    public class CommandOptions
    {
        [Value(0)]
        public required string ProgramName { get; init; }

        [Option('m', "mode")]
        public string Mode { get; init; } = string.Empty;

        [Option('i', "input-file")]
        public string InFilePath { get; init; } = string.Empty;

        [Option('h', "help")]
        public bool help { get; init; }
    }

    public class CompilationOptions : CommandOptions
    {
        [Option('r', "run")]
        public bool Run { get; init; }
    }
}
