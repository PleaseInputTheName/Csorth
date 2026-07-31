using DotNetCampus.Cli.Compiler;

namespace Csorth.src.Commands
{
    public class CommandOptions
    {
        [Option('m', "mode")]
        public string Mode { get; init; } = string.Empty;

        [Option('i', "input")]
        public string InFilePath { get; init; } = string.Empty;

        [Option('h', "help")]
        public bool Help { get; init; }

        [Option('r', "run")]
        public bool Run { get; init; }

        [Option('o', "out")]
        public string OutFilePath { get; set; } = string.Empty;
    }
}
