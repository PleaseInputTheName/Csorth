using Csorth.src.Compiletion;
using System.Diagnostics;

namespace Csorth.src
{
    internal class Program
    {
        static void Usage(string program)
        {
            Console.WriteLine($"Usage: {program} <SUBCOMMAND> [ARGS]");
            Console.WriteLine("SUBCOMMANDS:");
            Console.WriteLine("    sim <file>       Simulate the programName");
            Console.WriteLine("    com <file>       Compile the programName");
            Console.WriteLine(
                "    help             Print this help to stdout and exit with 0 code"
            );
            Console.WriteLine("ERROR: no subcommand is provided");
        }

        static async void RunCommand(string command, string args)
        {
            const int TimeOutMilliseconds = 5000;

            Console.WriteLine($"[INFO] {command} {args}");
            var process = Process.Start(
                new ProcessStartInfo(command, args)
                {
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = false,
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
            var args = Environment.GetCommandLineArgs();
            (var programName, args) = args;
            if (args.Length < 1)
            {
                Usage(programName!);
                Console.WriteLine("ERROR: no subcommand is provided");
                return 1;
            }
            (var subcommand, args) = args;

            switch (subcommand)
            {
                case "sim":
                {
                    if (args.Length < 1)
                    {
                        Usage(programName!);
                        Console.WriteLine("ERROR: no input file is provided for the simulation");
                        return 1;
                    }
                    (var programPath, _) = args;
                    List<(Op, ulong?)> program;
                    try
                    {
                        program = [.. Loader.LoadProgramFromFile(programPath!)];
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
                    Simulation.Simulation.SimulateProgram(program);
                    break;
                }
                case "com":
                {
                    if (args.Length < 1)
                    {
                        Usage(programName!);
                        Console.WriteLine("ERROR: no input file is provided for the simulation");
                        return 1;
                    }
                    (var programPath, _) = args;
                    List<(Op, ulong?)> program;
                    try
                    {
                        program = [.. Loader.LoadProgramFromFile(programPath!)];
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
                    catch (CsorthFormatException e)
                    {
                        Console.WriteLine(e.Message);
                        return 1;
                    }
                    var outFilePath = Path.GetFileNameWithoutExtension(programPath);
                    Compilation.CompileProgram(program, $"{outFilePath}.asm");
                    RunCommand("nasm", $"-fwin64 -o {outFilePath}.obj {outFilePath}.asm");
                    RunCommand(
                        "ld",
                        $"-m i386pep -e _start -o {outFilePath}.exe {outFilePath}.obj -lkernel32 -lmsvcrt"
                    );
                    break;
                }
                case "help":
                    Usage(programName!);
                    break;
                default:
                {
                    Usage(programName!);
                    Console.WriteLine($"ERROR: unkown subcommand {subcommand}");
                    return 1;
                }
            }

            return 0;
        }
    }
}
