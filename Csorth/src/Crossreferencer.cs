using Csorth.src.CsorthExceptions;

namespace Csorth.src
{
    public static class Crossreferencer
    {
        public static ProgramType CrossreferenceBlocks(ProgramType program)
        {
            var stack = new Stack<int>();
            for (int ip = 0; ip < program.Count; ip++)
            {
                var op = program[ip];
                switch (op.Typ)
                {
                    case OpType.If:
                    {
                        stack.Push(ip);
                        break;
                    }
                    case OpType.Else:
                    {
                        var ifIp = stack.Pop();
                        if (program[ifIp].Typ != OpType.If)
                        {
                            throw new CsorthFormatException(
                                "'else' can only be used in 'if'-blocks"
                            );
                        }
                        program[ifIp] = program[ip] with { Typ = OpType.If, Value = ip + 1 };
                        stack.Push(ip);
                        break;
                    }
                    case OpType.End:
                    {
                        var blockIp = stack.Pop();
                        switch (program[blockIp].Typ)
                        {
                            case OpType.If:
                            case OpType.Else:
                                program[blockIp] = program[blockIp] with { Value = ip };
                                program[ip] = program[ip] with { Typ = program[blockIp].Typ, Value = ip + 1 };
                                break;
                            case OpType.Do:
                                if (program[blockIp].Value is null)
                                {
                                    throw new CsorthFormatException(
                                        "the argument after do should not be null"
                                    );
                                }
                                program[ip] = program[ip] with { Typ = OpType.End, Value = program[blockIp].Value };
                                program[blockIp] = program[blockIp] with { Typ = OpType.Do, Value = ip + 1 };
                                break;
                            default:
                                throw new CsorthFormatException(
                                    "'end' can only close 'if', 'else' or 'do' blocks for now"
                                );
                        }
                        break;
                    }
                    case OpType.While:
                    {
                        stack.Push(ip);
                        break;
                    }
                    case OpType.Do:
                    {
                        var whileIp = stack.Pop();
                        program[ip] = program[ip] with { Typ = OpType.Do, Value = whileIp };
                        stack.Push(ip);
                        break;
                    }
                }
            }
            return program;
        }
    }
}
