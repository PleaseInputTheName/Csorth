using DotNetCampus.Cli;
using DotNetCampus.Cli.Exceptions;
using System.Diagnostics;

namespace Csorth.src
{
    internal class Program
    {
        static void Usage(string program)
        {
            Console.WriteLine(
                $"""
                Usage: {program} <SUBCOMMAND> [ARGS]
                SUBCOMMANDS:
                    help        Print this help to stdout and exit with 0 code
                    [-m|--mode]
                        sim 
                            -i <file>   Simulate the programName
                        com 
                            -i <file>   Compile the programName
                            -r          run after compilation       
                """
            );
        }

        static async void RunCommand(string command, string args)
        {
            const int TimeOutMilliseconds = 5000;

            Console.WriteLine($"[INFO] {command} {args}");
            var process = Process.Start(
                new ProcessStartInfo(command, args)
                {
                    UseShellExecute = false,
                    RedirectStandardOutput = false,
                }
            );

            if (!process!.WaitForExit(TimeOutMilliseconds))
            {
                process.Kill();
                return;
            }
            else
            {
                return;
            }
        }

        static int Main()
        {
            var args = CommandLine.Parse([.. Environment.GetCommandLineArgs().Skip(1)]);
            var programName = Environment.GetCommandLineArgs()[0];
            CommandOptions? options;
            try
            {
                options = args.As<CommandOptions>();
                options.OutFilePath = Path.GetFileNameWithoutExtension(options.OutFilePath);
            }
            catch (CommandLineParseException e)
            {
                Console.WriteLine($"ERROR: could not parse arguments: {e.Message}");
                return 1;
            }

            if (options.Help)
            {
                Usage(programName);
                return 0;
            }

            if (options.Mode == string.Empty)
            {
                Usage(programName);
                Console.WriteLine("ERROR: no subcommand is provided");
                return 1;
            }

            if (options.InFilePath.Equals(string.Empty, StringComparison.Ordinal))
            {
                Usage(programName);
                Console.WriteLine("ERROR: no input file is provided for the simulation");
                return 1;
            }

            List<(Operations, ulong?)> program;
            try
            {
                program = [.. Loader.LoadProgramFromFile(options.InFilePath)];
            }
            catch (FileNotFoundException e)
            {
                Console.WriteLine(e.Message);
                return 1;
            }
            catch (FormatException e)
            {
                Console.WriteLine(e.Message);
                return 1;
            }

            switch (options.Mode)
            {
                case "sim":
                {
                    Simulation.SimulateProgram(program);
                    break;
                }
                case "com":
                {
                    Compilation.CompileProgram(program, $"{options.OutFilePath}.asm");
                    RunCommand(
                        "nasm",
                        $"-f win64 -F cv8 -o {options.OutFilePath}.obj {options.OutFilePath}.asm"
                    );
                    RunCommand(
                        "ld",
                        $"-Ox -m i386pep -e _start -o {options.OutFilePath}.exe {options.OutFilePath}.obj -lkernel32 -lmsvcrt -s"
                    );
                    if (options.Run)
                    {
                        RunCommand($@".\{options.OutFilePath}.exe", string.Empty);
                    }
                    break;
                }
                default:
                {
                    Usage(programName);
                    Console.WriteLine($"ERROR: unkown subcommand {options.Mode}");
                    return 1;
                }
            }

            return 0;
        }
    }
}
