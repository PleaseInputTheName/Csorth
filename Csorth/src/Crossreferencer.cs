namespace Csorth.src
{
    public static class Crossreferencer
    {
        public static List<(Operations, ulong?)> CrossreferenceBlocks(
            List<(Operations, ulong?)> program
        )
        {
            var stack = new Stack<ulong>();
            for (ulong ip = 0; ip < (ulong)program.Count; ip++)
            {
                var op = program[(int)ip];
                switch (op.Item1)
                {
                    case Operations.If:
                    {
                        stack.Push(ip);
                        break;
                    }
                    case Operations.Else:
                    {
                        var ifIp = stack.Pop();
                        if (program[(int)ifIp].Item1 != Operations.If)
                        {
                            throw new CsorthFormatException(
                                "'else' can only be used in 'if'-blocks"
                            );
                        }
                        program[(int)ifIp] = (Operations.If, ip + 1);
                        stack.Push(ip);
                        break;
                    }
                    case Operations.End:
                    {
                        var blockIp = stack.Pop();
                        switch (program[(int)blockIp].Item1)
                        {
                            case Operations.If:
                            case Operations.Else:
                                program[(int)blockIp] = (program[(int)blockIp].Item1, ip);
                                program[(int)ip] = (program[(int)blockIp].Item1, ip + 1);
                                break;
                            case Operations.Do:
                                if (program[(int)blockIp].Item2 == null)
                                {
                                    throw new CsorthFormatException(
                                        "the argument after do should not be null"
                                    );
                                }
                                program[(int)ip] = (Operations.End, program[(int)blockIp].Item2);
                                program[(int)blockIp] = (Operations.Do, ip + 1);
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
                        program[(int)ip] = (Operations.Do, whileIp);
                        stack.Push(ip);
                        break;
                    }
                }
            }
            return program;
        }
    }
}
