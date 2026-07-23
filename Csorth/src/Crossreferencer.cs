namespace Csorth.src
{
    public static class Crossreferencer
    {
        public static List<(Op, ulong?)> CrossreferenceBlocks(List<(Op, ulong?)> program)
        {
            var stack = new Stack<ulong>();
            for (ulong ip = 0; ip < (ulong)program.Count; ip++)
            {
                var op = program[(int)ip];
                switch (op.Item1)
                {
                    case Op.If:
                    {
                        stack.Push(ip);
                        break;
                    }
                    case Op.Else:
                    {
                        var ifIp = stack.Pop();
                        if (program[(int)ifIp].Item1 != Op.If)
                        {
                            throw new CsorthFormatException(
                                "'else' can only be used in 'if'-blocks"
                            );
                        }
                        program[(int)ifIp] = (Op.If, ip + 1);
                        stack.Push(ip);
                        break;
                    }
                    case Op.End:
                    {
                        var blockIp = stack.Pop();
                        switch (program[(int)blockIp].Item1)
                        {
                            case Op.If:
                            case Op.Else:
                                program[(int)blockIp] = (program[(int)blockIp].Item1, ip);
                                program[(int)ip] = (program[(int)blockIp].Item1, ip + 1);
                                break;
                            case Op.Do:
                                if (program[(int)blockIp].Item2 == null)
                                {
                                    throw new CsorthFormatException(
                                        "the argument after do should not be null"
                                    );
                                }
                                program[(int)ip] = (Op.End, program[(int)blockIp].Item2);
                                program[(int)blockIp] = (Op.Do, ip + 1);
                                break;
                            default:
                                throw new CsorthFormatException(
                                    "'end' can only close 'if', 'else' or 'do' blocks for now"
                                );
                        }
                        break;
                    }
                    case Op.While:
                    {
                        stack.Push(ip);
                        break;
                    }
                    case Op.Do:
                    {
                        var whileIp = stack.Pop();
                        program[(int)ip] = (Op.Do, whileIp);
                        stack.Push(ip);
                        break;
                    }
                }
            }
            return program;
        }
    }
}
