using System.Diagnostics;

namespace Csorth.src
{
    public static class Compilation
    {
        const int MemCapacity = 640_000;

        public static void CompileProgram(List<(Operations, ulong?)> program, string outFilePath)
        {
            Console.WriteLine($"[INFO] Generating {outFilePath}");
            using var outFile = new StreamWriter(outFilePath, append: false);
            outFile.WriteLine(
                $$"""
                #include <io.h>
                #include <stdint.h>

                #define STACK_SIZE 4096
                #define MEM_CAPACITY {{MemCapacity}}

                static intptr_t stack[STACK_SIZE];
                static size_t rsp = 0; 
                static unsigned char mem[MEM_CAPACITY];

                static void push(uint64_t x) { stack[rsp++] = (intptr_t)x; }

                static uint64_t pop() { return (uint64_t)stack[--rsp]; }  

                void dump(uint64_t x) {
                    char buf[32];
                    size_t buf_size = 1;
                    buf[sizeof(buf) - buf_size] = '\n';
                    do {
                        buf[sizeof(buf) - buf_size - 1] = x % 10 + '0';
                        ++buf_size;
                        x /= 10;
                    } while (x);
                    _write(1, &buf[sizeof(buf) - buf_size], buf_size);
                }

                int main() {
                """
            );
            ulong ip = 0;
            for (; ip < (ulong)program.Count; ip++)
            {
                var op = program[(int)ip];
                outFile.WriteLine($"addr_{ip}:");
                switch (op.Item1)
                {
                    case Operations.Push:
                    {
                        outFile.WriteLine(
                            $"""
                                // -- push {op.Item2} --
                                push({op.Item2}); 
                            """
                        );
                        break;
                    }
                    case Operations.Plus:
                    {
                        outFile.WriteLine(
                            """
                                // -- plus --
                                {
                                    uint64_t a = pop();
                                    uint64_t b = pop();
                                    push(a + b);
                                }
                            """
                        );
                        break;
                    }
                    case Operations.Minus:
                    {
                        outFile.WriteLine(
                            """
                                // -- minus --
                                {
                                    uint64_t a = pop();
                                    uint64_t b = pop();
                                    push(b - a);
                                }
                            """
                        );
                        break;
                    }
                    case Operations.Shr:
                    {
                        outFile.WriteLine(
                            """
                                // -- shr --
                                {
                                    uint64_t count = pop();
                                    uint64_t value = pop();
                                    push(value >> count);
                                }
                            """
                        );
                        break;
                    }
                    case Operations.Shl:
                    {
                        outFile.WriteLine(
                            """
                                // -- shl --
                                {
                                    uint64_t count = pop();
                                    uint64_t value = pop();
                                    push(value << count);
                                }
                            """
                        );
                        break;
                    }
                    case Operations.Bor:
                    {
                        outFile.WriteLine(
                            """
                                // -- bor --
                                {
                                    uint64_t a = pop();
                                    uint64_t b = pop();
                                    push(a | b);
                                }
                            """
                        );
                        break;
                    }
                    case Operations.Band:
                    {
                        outFile.WriteLine(
                            """
                                // -- band --
                                {
                                    uint64_t a = pop();
                                    uint64_t b = pop();
                                    push(a & b);
                                }
                            """
                        );
                        break;
                    }
                    case Operations.Dump:
                    {
                        outFile.WriteLine(
                            """
                                // -- dump --
                                dump(pop());
                            """
                        );
                        break;
                    }
                    case Operations.Equal:
                    {
                        outFile.WriteLine(
                            """
                                // -- equal --
                                {
                                    uint64_t a = pop();
                                    uint64_t b = pop();
                                    push(a == b ? 1ULL : 0ULL);
                                }
                            """
                        );
                        break;
                    }
                    case Operations.If:
                    {
                        Debug.Assert(
                            op.Item2 != null,
                            "'if' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to compile it"
                        );
                        outFile.WriteLine(
                            $$"""
                                // -- if --
                                if (!pop()) {
                                    goto addr_{{op.Item2}};
                                }
                            """
                        );
                        break;
                    }
                    case Operations.Else:
                    {
                        Debug.Assert(
                            op.Item2 != null,
                            "'else' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to compile it"
                        );
                        outFile.WriteLine(
                            $"""
                                // -- else --
                                goto addr_{op.Item2};
                            """
                        );
                        break;
                    }
                    case Operations.End:
                    {
                        Debug.Assert(
                            op.Item2 != null,
                            "'end' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to compile it"
                        );
                        outFile.WriteLine("    // -- end --");
                        if (ip + 1 != op.Item2)
                        {
                            outFile.WriteLine($"    goto addr_{op.Item2};");
                        }
                        break;
                    }
                    case Operations.Dup:
                    {
                        outFile.WriteLine(
                            """
                                // -- dup --
                                stack[rsp] = stack[rsp - 1];
                                ++rsp;
                            """
                        );
                        break;
                    }
                    case Operations.Gt:
                    {
                        outFile.WriteLine(
                            """
                                // -- gt --
                                {
                                    uint64_t a = pop();
                                    uint64_t b = pop();
                                    push(b > a ? 1ULL : 0ULL);
                                }
                            """
                        );
                        break;
                    }
                    case Operations.Lt:
                    {
                        outFile.WriteLine(
                            """
                                // -- lt --
                                {
                                    uint64_t a = pop();
                                    uint64_t b = pop();
                                    push(b < a ? 1ULL : 0ULL);
                                }
                            """
                        );
                        break;
                    }
                    case Operations.Ge:
                    {
                        outFile.WriteLine(
                            """
                                // -- ge --
                                {
                                    uint64_t a = pop();
                                    uint64_t b = pop();
                                    push(b >= a ? 1ULL : 0ULL);
                                }
                            """
                        );
                        break;
                    }
                    case Operations.Le:
                    {
                        outFile.WriteLine(
                            """
                                // -- le --
                                {
                                    uint64_t a = pop();
                                    uint64_t b = pop();
                                    push(b <= a ? 1ULL : 0ULL);
                                }
                            """
                        );
                        break;
                    }
                    case Operations.Swap:
                    {
                        outFile.WriteLine(
                            """
                                // -- swap --
                                {
                                    intptr_t temp = stack[rsp - 2];
                                    stack[rsp - 2] = stack[rsp - 1];
                                    stack[rsp - 1] = temp;
                                }
                            """
                        );
                        break;
                    }
                    case Operations.Drop:
                    {
                        outFile.WriteLine(
                            """
                                // -- drop --
                                --rsp;
                            """
                        );
                        break;
                    }
                    case Operations.Over:
                    {
                        outFile.WriteLine(
                            """
                                // -- over --
                                push((uint64_t)stack[rsp - 2]);
                            """
                        );
                        break;
                    }
                    case Operations.While:
                    {
                        outFile.WriteLine("    // -- while --");
                        break;
                    }
                    case Operations.Do:
                    {
                        Debug.Assert(
                            op.Item2 != null,
                            "'do' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to compile it"
                        );
                        outFile.WriteLine(
                            $$"""
                                // -- do --
                                if (!pop()) {
                                    goto addr_{{op.Item2}};
                                }
                            """
                        );
                        break;
                    }
                    case Operations.Mem:
                    {
                        outFile.WriteLine(
                            $"""
                                // -- mem --
                                push((uint64_t)&mem[0]);
                            """
                        );
                        break;
                    }
                    case Operations.Load:
                    {
                        outFile.WriteLine(
                            """
                                // -- load --
                                {
                                    uint64_t addr = pop();
                                    unsigned char byte = *(unsigned char*)addr;
                                    push((uint64_t)byte);
                                }
                            """
                        );
                        break;
                    }
                    case Operations.Store:
                    {
                        outFile.WriteLine(
                            """
                                // -- store --
                                {
                                    uint64_t value = pop();
                                    uint64_t addr = pop();
                                    *(unsigned char*)addr = (unsigned char)(value & 0xFF);
                                }
                            """
                        );
                        break;
                    }
                    case Operations.Write:
                    {
                        outFile.WriteLine(
                            $$"""
                                // -- write --
                            #ifndef CSORTH_USE_API_WRITE
                            #define CSORTH_USE_API_WRITE
                            #include <io.h>
                            #endif
                                {
                                    uint64_t count = pop();
                                    uint64_t buf   = pop();
                                    uint64_t fd = pop();
                                    _write(fd, (const void*)buf, count);
                                }
                            """
                        );
                        break;
                    }
                    case Operations.Dup2:
                    {
                        outFile.WriteLine(
                            """
                                // -- 2dup --
                                {
                                    uint64_t b = stack[rsp - 1];
                                    uint64_t a = stack[rsp - 2];
                                    push(a);
                                    push(b);
                                }
                            """
                        );
                        break;
                    }
                    default:
                        throw new UnreachableException();
                }
            }
            // exit
            outFile.WriteLine(
                $$"""
                addr_{{ip}}:
                    return 0;
                }
                """
            );
        }
    }
}
