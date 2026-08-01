/* Csorth
 *
 * Program is a list of Tokens.
 * Op is a dict with the following possible fields:
 *  type - the type of Op, one of PushInt, Plus, Minus, etc., defined bellow.
 *  loc - location of the Op within a file. It's a tuple of 3 elements: (filePath, row, col). 'row' and 'col' are 1-based indices.
 *  value - optional field. Exists only for PushInt. Contains the value taht need to be pushed onto the stack.
 *  jmp - optional field. Exists only for block Tokens like 'if', 'else', 'while', etc. Contains an index of an Op within the Program that the execution has to jump to depending on the circumstantces. In case of 'if', it's the place of 'else' branch. In case of 'else', it's the end of the construction, etc. The field is created suring CrossreferenceBlocks() step.
 *
 * Token is a dict with the following possible fields:
 *  type - type of the Token. One of Word, Int, etc. difined below.
 *  loc - location of the Op within a file. It's a tuple of 3 elements: (filePath, row, col). 'row' and 'col' are 1-based indices.
 *  value - the value of the token deppending on the type of the Token. For Word is a string, for Int is a integer.
 *
 *  main process:
 *   parse the input text from console ->
 *   lexfile ->
 *   parse tokens ->
 *   loader return the program to main function ->
 *   simulate/compile
 */

global using Loc = (string filePath, int row, int col);
global using ProgramType = System.Collections.Generic.List<Csorth.src.Types.Op>;
using Csorth.src.Commands;
using Csorth.src.CsorthExceptions;
using Csorth.src.Services;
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

            Console.WriteLine($"[CMD] {command} {args}");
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
                options.OutFilePath = Path.ChangeExtension(options.OutFilePath, null);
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

            ProgramType program;
            try
            {
                program = [.. Loader.LoadProgramFromFile(options.InFilePath)];
            }
            catch (FileNotFoundException e)
            {
                Console.WriteLine(e.Message);
                return 1;
            }
            catch (CsorthSyntaxException e)
            {
                Console.WriteLine(e.Message);
                return 1;
            }
            catch (CsorthBufferException e)
            {
                Console.WriteLine(e.Message);
                return 1;
            }

            switch (options.Mode)
            {
                case "sim":
                {
                    try
                    {
                        Simulation.SimulateProgram(program);
                    }
                    catch (CsorthMemoryException e)
                    {
                        Console.WriteLine(e.Message);
                        return 1;
                    }
                    catch (NotSupportedException e)
                    {
                        Console.WriteLine(e.Message);
                        return 1;
                    }
                    break;
                }
                case "com":
                {
                    Compilation.CompileProgram(program, $"{options.OutFilePath}.csorth.il.c");
                    RunCommand(
                        "gcc",
                        $"-O2 -o \"{options.OutFilePath}.exe\" \"{options.OutFilePath}.csorth.il.c\""
                    );
                    if (options.Run)
                    {
                        RunCommand($"\"{options.OutFilePath}.exe\"", string.Empty);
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
