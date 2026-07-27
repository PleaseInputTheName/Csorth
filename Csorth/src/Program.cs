using Csorth.src.Compiletion;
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
            var args = CommandLine.Parse(Environment.GetCommandLineArgs());
            var programName = Environment.GetCommandLineArgs()[0];
            var options = new CommandOptions() { ProgramName = programName };
            try
            {
                options = args.As<CommandOptions>();
            }
            catch (CommandLineParseException e)
            {
                Console.WriteLine($"ERROR: could not parse arguments: {e.Message}");
                return 1;
            }

            if (options.help)
            {
                Usage(options.ProgramName);
                return 0;
            }

            if (options.Mode == string.Empty)
            {
                Usage(options.ProgramName);
                Console.WriteLine("ERROR: no subcommand is provided");
                return 1;
            }

            if (options.InFilePath.Equals(string.Empty, StringComparison.Ordinal))
            {
                Usage(options.ProgramName);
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
                    Simulation.Simulation.SimulateProgram(program);
                    break;
                }
                case "com":
                {
                    var compilationOptions = new CompilationOptions() { ProgramName = programName };
                    try
                    {
                        compilationOptions = args.As<CompilationOptions>();
                    }
                    catch (CommandLineParseException e)
                    {
                        Console.WriteLine($"ERROR: could not parse arguments: {e.Message}");
                        return 1;
                    }
                    var outFilePath = Path.GetFileNameWithoutExtension(options.InFilePath);
                    Compilation.CompileProgram(program, $"{outFilePath}.asm");
                    RunCommand("nasm", $"-f win64 -F cv8 -o {outFilePath}.obj {outFilePath}.asm");
                    RunCommand(
                        "ld",
                        $"-m i386pep -e _start -o {outFilePath}.exe {outFilePath}.obj -lkernel32 -lmsvcrt -s"
                    );
                    if (compilationOptions.Run)
                    {
                        RunCommand($@".\{outFilePath}.exe", string.Empty);
                    }
                    break;
                }
                default:
                {
                    Usage(options.ProgramName);
                    Console.WriteLine($"ERROR: unkown subcommand {options.Mode}");
                    return 1;
                }
            }

            return 0;
        }
    }
}
