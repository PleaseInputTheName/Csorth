using Csorth.src.CsorthExceptions;

namespace Csorth.src
{
    public static class Crossreferencer
    {
        public static ProgramType CrossreferenceBlocks(
            ProgramType program
        )
        {
            var stack = new Stack<ulong>();
            for (ulong ip = 0; ip < (ulong)program.Count; ip++)
            {
                var op = program[(int)ip];
                switch (op["type"])
                {
                    case Operations.If:
                    {
                        stack.Push(ip);
                        break;
                    }
                    case Operations.Else:
                    {
                        var ifIp = stack.Pop();
                        if ((Operations)program[(int)ifIp]["type"] != Operations.If)
                        {
                            throw new CsorthFormatException(
                                "'else' can only be used in 'if'-blocks"
                            );
                        }
                        program[(int)ifIp] = new()
                        {
                            ["type"] = Operations.If,
                            ["value"] = ip + 1,
                        };
                        stack.Push(ip);
                        break;
                    }
                    case Operations.End:
                    {
                        var blockIp = stack.Pop();
                        switch (program[(int)blockIp]["type"])
                        {
                            case Operations.If:
                            case Operations.Else:
                                program[(int)blockIp] = new() { ["type"] = (Operations)program[(int)blockIp]["type"], ["value"] = ip };
                                program[(int)ip] = new() { ["type"] = program[(int)blockIp]["type"], ["value"] = ip + 1 };
                                break;
                            case Operations.Do:
                                if (!program[(int)blockIp].TryGetValue("value", out _))
                                {
                                    throw new CsorthFormatException(
                                        "the argument after do should not be null"
                                    );
                                }
                                program[(int)ip] = new() { ["type"] = Operations.End, ["value"] = program[(int)blockIp]["value"] };
                                program[(int)blockIp] = new() { ["type"] = Operations.Do, ["value"] = ip + 1 };
                                break;
                            default:
                                throw new CsorthFormatException(
                                    "'end' can only close 'if', 'else' or 'do' blocks for now"
                                );
                        }
                        break;
                    }
                    case Operations.While:
                    {
                        stack.Push(ip);
                        break;
                    }
                    case Operations.Do:
                    {
                        var whileIp = stack.Pop();
                        program[(int)ip] = new() { ["type"] = Operations.Do, ["value"] = whileIp };
                        stack.Push(ip);
                        break;
                    }
                }
            }
            return program;
        }
    }
}
