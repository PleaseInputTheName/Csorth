using Csorth.src.CsorthExceptions;
using System.Diagnostics;
using System.Text;

namespace Csorth.src
{
    public static class Simulation
    {
        const int StrCapacity = 640_000;
        const int MemCapacity = 640_000;
        static int strSize = 0;

        public static void SimulateProgram(ProgramType program)
        {
            var stack = new Stack<ulong>();
            var mem = new byte[StrCapacity + MemCapacity];
            ulong ip = 0UL;
            while (ip < (ulong)program.Count)
            {
                var op = program[(int)ip];
                switch (op["type"])
                {
                    case Operations.PushInt:
                    {
                        stack.Push((ulong)op["value"]);
                        ip++;
                        break;
                    }
                    case Operations.PushStr:
                    {
                        byte[] bytes = Encoding.UTF8.GetBytes((string)op["value"]);
                        int strLength = ((string)op["value"]).Length;
                        stack.Push((ulong)strLength);
                        if (!op.TryGetValue("addr", out var value))
                        {
                            value = strSize;
                            op["addr"] = value;
                            Span<byte> slice = mem.AsSpan(strSize, strLength);
                            bytes.CopyTo(slice);
                            strSize += strLength;
                            if (strSize > StrCapacity)
                            {
                                throw new CsorthMemoryException("string buffer overflow");
                            }
                        }
                        stack.Push((ulong)(int)value);
                        ip++;
                        break;
                    }
                    case Operations.Plus:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a + b);
                        ip++;
                        break;
                    }
                    case Operations.Minus:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(b - a);
                        ip++;
                        break;
                    }
                    case Operations.Shr:
                    {
                        var count = stack.Pop();
                        var value = stack.Pop();
                        stack.Push(value >> (int)(count));
                        ip++;
                        break;
                    }
                    case Operations.Shl:
                    {
                        var count = stack.Pop();
                        var value = stack.Pop();
                        stack.Push(value << (int)count);
                        ip++;
                        break;
                    }
                    case Operations.Bor:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a | b);
                        ip++;
                        break;
                    }
                    case Operations.Band:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a & b);
                        ip++;
                        break;
                    }
                    case Operations.Equal:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a == b ? 1UL : 0UL);
                        ip++;
                        break;
                    }
                    case Operations.If:
                    {
                        var a = stack.Pop();
                        if (a == 0)
                        {
                            Debug.Assert(
                                op.TryGetValue("value", out _),
                                "'if' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to simulate it"
                            );
                            ip = (ulong)op["value"];
                        }
                        else
                        {
                            ip++;
                        }
                        break;
                    }
                    case Operations.Else:
                    {
                        Debug.Assert(
                            op.TryGetValue("value", out _),
                            "'else' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to simulate it"
                        );
                        ip = (ulong)op["value"];
                        break;
                    }
                    case Operations.End:
                    {
                        Debug.Assert(
                            op.TryGetValue("value", out _),
                            "'end' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to simulate it"
                        );
                        ip = (ulong)op["value"];
                        break;
                    }
                    case Operations.Dump:
                    {
                        var a = stack.Pop();
                        Console.WriteLine(a);
                        ip++;
                        break;
                    }
                    case Operations.Dup:
                    {
                        var a = stack.Pop();
                        stack.Push(a);
                        stack.Push(a);
                        ip++;
                        break;
                    }
                    case Operations.Gt:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a < b ? 1UL : 0UL);
                        ip++;
                        break;
                    }
                    case Operations.Lt:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a > b ? 1UL : 0UL);
                        ip++;
                        break;
                    }
                    case Operations.Ge:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a <= b ? 1UL : 0UL);
                        ip++;
                        break;
                    }
                    case Operations.Le:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a >= b ? 1UL : 0UL);
                        ip++;
                        break;
                    }
                    case Operations.Swap:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a);
                        stack.Push(b);
                        ip++;
                        break;
                    }
                    case Operations.Drop:
                    {
                        stack.Pop();
                        ip++;
                        break;
                    }
                    case Operations.Over:
                    {
                        var b = stack.Pop();
                        var a = stack.Pop();
                        stack.Push(a);
                        stack.Push(b);
                        stack.Push(a);
                        ip++;
                        break;
                    }
                    case Operations.While:
                    {
                        ip++;
                        break;
                    }
                    case Operations.Do:
                    {
                        var a = stack.Pop();
                        if (a == 0)
                        {
                            Debug.Assert(
                                op.TryGetValue("value", out _),
                                "'do' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to simulate it"
                            );
                            ip = (ulong)op["value"];
                        }
                        else
                        {
                            ip++;
                        }
                        break;
                    }
                    case Operations.Mem:
                    {
                        stack.Push(StrCapacity); // offset is StrCapacity + 0, it pointer to the first of mem
                        ip++;
                        break;
                    }
                    case Operations.Load:
                    {
                        var addr = stack.Pop();
                        var addrByte = mem[addr];
                        stack.Push(addrByte);
                        ip++;
                        break;
                    }
                    case Operations.Store:
                    {
                        var value = stack.Pop();
                        var addr = stack.Pop();
                        mem[addr] = (byte)(value & 0xFF);
                        ip++;
                        break;
                    }
                    case Operations.Write:
                    {
                        /* for string:
                         *  push string:
                         *   push strLength ->
                         *   push strAddr ->
                         *   push fd (need to write down)
                         * 
                         *  when need writing:
                         *   pop fd
                         *   pop strAddr
                         *   pop strLength
                         */
                        var fd = stack.Pop();
                        var buf = stack.Pop();
                        var count = stack.Pop();
                        var s = Encoding.UTF8.GetString(mem, (int)buf, (int)count);
                        if (fd == 1 || fd == 2)
                        {
                            Console.Write(s);
                        }
                        else
                        {
                            throw new NotSupportedException($"unknown file descriptor {fd}");
                        }
                        ip++;
                        break;
                    }
                    case Operations.Dup2:
                    {
                        var b = stack.Pop();
                        var a = stack.Pop();
                        stack.Push(a);
                        stack.Push(b);
                        stack.Push(a);
                        stack.Push(b);
                        ip++;
                        break;
                    }
#if DEBUG
                    default:
                        throw new UnreachableException();
#endif
                }
            }
        }
    }
}
