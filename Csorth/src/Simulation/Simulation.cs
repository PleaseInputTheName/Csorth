using System.Diagnostics;

namespace Csorth.src.Simulation
{
    public static class Simulation
    {
        public static void SimulateProgram(List<(Op, ulong?)> program)
        {
            var stack = new Stack<ulong>();
            ulong ip = 0;
            while (ip < (ulong)program.Count)
            {
                var op = program[(int)ip];
                switch (op.Item1)
                {
                    case Op.Push:
                    {
                        stack.Push(op.Item2!.Value);
                        ip++;
                        break;
                    }
                    case Op.Plus:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a + b);
                        ip++;
                        break;
                    }
                    case Op.Minus:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(b - a);
                        ip++;
                        break;
                    }
                    case Op.Equal:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a == b ? 1UL : 0UL);
                        ip++;
                        break;
                    }
                    case Op.If:
                    {
                        var a = stack.Pop();
                        if (a == 0)
                        {
                            Debug.Assert(
                                op.Item2 != null,
                                "'if' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to simulate it"
                            );
                            ip = op.Item2!.Value;
                        }
                        else
                        {
                            ip++;
                        }
                        break;
                    }
                    case Op.Else:
                    {
                        Debug.Assert(
                            op.Item2 != null,
                            "'else' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to simulate it"
                        );
                        ip = op.Item2!.Value;
                        break;
                    }
                    case Op.End:
                    {
                        Debug.Assert(
                            op.Item2 != null,
                            "'end' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to simulate it"
                        );
                        ip = op.Item2!.Value;
                        break;
                    }
                    case Op.Dump:
                    {
                        var a = stack.Pop();
                        Console.WriteLine(a);
                        ip++;
                        break;
                    }
                    case Op.Dup:
                    {
                        var a = stack.Pop();
                        stack.Push(a);
                        stack.Push(a);
                        ip++;
                        break;
                    }
                    case Op.Gt:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a < b ? 1UL : 0UL);
                        ip++;
                        break;
                    }
                    case Op.While:
                    {
                        ip++;
                        break;
                    }
                    case Op.Do:
                    {
                        var a = stack.Pop();
                        if (a == 0)
                        {
                            Debug.Assert(
                                op.Item2 != null,
                                "'do' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to simulate it"
                            );
                            ip = op.Item2!.Value;
                        }
                        else
                        {
                            ip++;
                        }
                        break;
                    }
                    case Op.Mem:
                    {
                        break;
                        // TODO: control mem
                    }
                    default:
                    {
                        throw new UnreachableException();
                    }
                }
            }
        }
    }
}
