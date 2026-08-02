using Csorth.src.CsorthExceptions;
using Csorth.src.Types;
using System.Diagnostics;
using System.Text;

namespace Csorth.src.Services
{
    public static class Simulation
    {
        const int StrCapacity = 640_000;
        const int MemCapacity = 640_000;

        public static void SimulateProgram(ProgramType program)
        {
            var stack = new Stack<int>();
            var mem = new byte[StrCapacity + MemCapacity];
            int strSize = 0;
            int ip = 0;
            while (ip < program.Count)
            {
                var op = program[ip];
                switch (op.Typ)
                {
                    case OpType.PushInt:
                    {
                        stack.Push(op.Value!.Value.AsT0); // int;
                        ip++;
                        break;
                    }
                    case OpType.PushStr:
                    {
                        byte[] bytes = Encoding.UTF8.GetBytes(op.Value!.Value.AsT1);
                        int strLength = op.Value.Value.AsT1.Length;
                        stack.Push(strLength);
                        int value = 0;
                        if (!op.Jmp.HasValue)
                        {
                            value = strSize;
                            op.Jmp = value;
                            Span<byte> slice = mem.AsSpan(strSize, strLength);
                            bytes.CopyTo(slice);
                            strSize += strLength;
                            if (strSize > StrCapacity)
                            {
                                throw new CsorthMemoryException("string buffer overflow");
                            }
                        }
                        stack.Push(value);
                        ip++;
                        break;
                    }
                    case OpType.Plus:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a + b);
                        ip++;
                        break;
                    }
                    case OpType.Minus:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(b - a);
                        ip++;
                        break;
                    }
                    case OpType.Mul:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a * b);
                        ip++;
                        break;
                    }
                    case OpType.Mod:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(b % a);
                        ip++; 
                        break;
                    }
                    case OpType.Shr:
                    {
                        var count = stack.Pop();
                        var value = stack.Pop();
                        stack.Push(value >> (int)(count));
                        ip++;
                        break;
                    }
                    case OpType.Shl:
                    {
                        var count = stack.Pop();
                        var value = stack.Pop();
                        stack.Push(value << (int)count);
                        ip++;
                        break;
                    }
                    case OpType.Bor:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a | b);
                        ip++;
                        break;
                    }
                    case OpType.Band:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a & b);
                        ip++;
                        break;
                    }
                    case OpType.Equal:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a == b ? 1 : 0);
                        ip++;
                        break;
                    }
                    case OpType.If:
                    {
                        var a = stack.Pop();
                        if (a == 0)
                        {
                            Debug.Assert(
                                op.Jmp != null,
                                "'if' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to simulate it"
                            );
                            ip = op.Jmp.Value; // int;
                        }
                        else
                        {
                            ip++;
                        }
                        break;
                    }
                    case OpType.Else:
                    {
                        Debug.Assert(
                            op.Jmp != null,
                            "'else' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to simulate it"
                        );
                        ip = op.Jmp.Value; // int
                        break;
                    }
                    case OpType.End:
                    {
                        Debug.Assert(
                            op.Jmp != null,
                            "'end' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to simulate it"
                        );
                        ip = op.Jmp.Value; // int
                        break;
                    }
                    case OpType.Include:
                    {
                        throw new UnreachableException(
                            "all of the file includes should have been elimenated in CrossreferenceBlocks()"
                        );
                    }
                    case OpType.Macro:
                    {
                        throw new UnreachableException(
                            "all of the macro definition should have been elimenated in CrossreferenceBlocks()"
                        );
                    }
                    case OpType.Dump:
                    {
                        var a = stack.Pop();
                        Console.WriteLine(a);
                        ip++;
                        break;
                    }
                    case OpType.Dup:
                    {
                        var a = stack.Pop();
                        stack.Push(a);
                        stack.Push(a);
                        ip++;
                        break;
                    }
                    case OpType.Gt:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a < b ? 1 : 0);
                        ip++;
                        break;
                    }
                    case OpType.Lt:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a > b ? 1 : 0);
                        ip++;
                        break;
                    }
                    case OpType.Ge:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a <= b ? 1 : 0);
                        ip++;
                        break;
                    }
                    case OpType.Le:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a >= b ? 1 : 0);
                        ip++;
                        break;
                    }
                    case OpType.Ne:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a != b ? 1 : 0);
                        break;
                    }
                    case OpType.Swap:
                    {
                        var a = stack.Pop();
                        var b = stack.Pop();
                        stack.Push(a);
                        stack.Push(b);
                        ip++;
                        break;
                    }
                    case OpType.Drop:
                    {
                        stack.Pop();
                        ip++;
                        break;
                    }
                    case OpType.Over:
                    {
                        var b = stack.Pop();
                        var a = stack.Pop();
                        stack.Push(a);
                        stack.Push(b);
                        stack.Push(a);
                        ip++;
                        break;
                    }
                    case OpType.While:
                    {
                        ip++;
                        break;
                    }
                    case OpType.Do:
                    {
                        var a = stack.Pop();
                        if (a == 0)
                        {
                            Debug.Assert(
                                op.Jmp != null,
                                "'do' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to simulate it"
                            );
                            ip = op.Jmp.Value; // int;
                        }
                        else
                        {
                            ip++;
                        }
                        break;
                    }
                    case OpType.Mem:
                    {
                        stack.Push(StrCapacity); // offset is StrCapacity + 0, it pointer to the first of mem
                        ip++;
                        break;
                    }
                    case OpType.Load:
                    {
                        var addr = stack.Pop();
                        var addrByte = mem[addr];
                        stack.Push(addrByte);
                        ip++;
                        break;
                    }
                    case OpType.Store:
                    {
                        var value = stack.Pop();
                        var addr = stack.Pop();
                        mem[addr] = (byte)(value & 0xFF);
                        ip++;
                        break;
                    }
                    case OpType.Write:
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
                    case OpType.Dup2:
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
                    default:
                        throw new UnreachableException();
                }
            }
        }
    }
}
