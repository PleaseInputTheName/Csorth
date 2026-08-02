using Csorth.src.Types;
using System.Diagnostics;
using System.Text;

namespace Csorth.src.Services
{
    public static class Compilation
    {
        const int MemCapacity = 640_000;

        public static void CompileProgram(ProgramType program, string outFilePath)
        {
            var strs = new List<string>();
            Console.WriteLine($"[INFO] Generating {outFilePath}");
            using var outFile = new StreamWriter(outFilePath, append: false);
            outFile.WriteLine(
                $$"""
                #include <io.h>
                #include <stdint.h>
                #include <stdlib.h>

                #define STACK_INIT_SIZE 8
                #define MEM_CAPACITY {{MemCapacity}}

                typedef struct {
                    uintptr_t* data;
                    size_t size;
                    size_t capacity;
                } Stack;

                static Stack stack;
                static size_t rsp = 0; 
                static unsigned char mem[MEM_CAPACITY];

                static void push(uintptr_t x) {
                    if (stack.size == stack.capacity) {
                        stack.capacity *= 2;
                        stack.data = (uintptr_t*)realloc(stack.data, stack.capacity * sizeof(uintptr_t));
                    }
                    stack.data[rsp++] = x;
                    ++stack.size;
                }

                static uintptr_t pop() {
                    if (stack.capacity > 16 && stack.size <= stack.capacity / 4) {
                        stack.capacity /= 2;
                        stack.data = (uintptr_t*)realloc(stack.data, stack.capacity * sizeof(uintptr_t));
                        if (!stack.data) {
                            exit(1);
                        }
                    }
                    --stack.size;
                    return stack.data[--rsp];
                }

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
                    // -- init --
                    stack.data = (intptr_t*)malloc(STACK_INIT_SIZE * sizeof(intptr_t));
                    stack.size = 0;
                    stack.capacity = STACK_INIT_SIZE;
                """
            );
            int ip = 0;
            for (; ip < program.Count; ip++)
            {
                var op = program[ip];
                outFile.WriteLine($"addr_{ip}:");
                switch (op.Typ)
                {
                    case OpType.PushInt:
                    {
                        outFile.WriteLine(
                            $"""
                                // -- push int {op.Value!.Value.AsT0} --
                                push({op.Value.Value.AsT0});
                            """
                        );
                        break;
                    }
                    case OpType.PushStr:
                    {
                        outFile.WriteLine(
                            $"""
                                // -- push str --
                                push({(op.Value!.Value.AsT1).Length});
                                extern const unsigned char str_{strs.Count}[];
                                push((uintptr_t)str_{strs.Count});
                            """
                        );
                        strs.Add(op.Value.Value.AsT1);
                        break;
                    }
                    case OpType.Plus:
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
                    case OpType.Minus:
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
                    case OpType.Mul:
                    {
                        outFile.WriteLine(
                            """
                                // -- mul --
                                {
                                    uint64_t a = pop();
                                    uint64_t b = pop();
                                    push(a * b);
                                }
                            """
                        );
                        break;
                    }
                    case OpType.Mod:
                    {
                        outFile.WriteLine(
                            """
                                // -- mod --
                                {
                                    uint64_t a = pop();
                                    uint64_t b = pop();
                                    push(b % a);
                                }
                            """
                        );
                        break;
                    }
                    case OpType.Shr:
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
                    case OpType.Shl:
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
                    case OpType.Bor:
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
                    case OpType.Band:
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
                    case OpType.Dump:
                    {
                        outFile.WriteLine(
                            """
                                // -- dump --
                                dump(pop());
                            """
                        );
                        break;
                    }
                    case OpType.Equal:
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
                    case OpType.While:
                    {
                        outFile.WriteLine("    // -- while --");
                        break;
                    }
                    case OpType.Do:
                    {
                        Debug.Assert(
                            op.Jmp != null,
                            "'do' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to compile it"
                        );
                        outFile.WriteLine(
                            $$"""
                                // -- do --
                                if (!pop()) {
                                    goto addr_{{op.Jmp}};
                                }
                            """
                        );
                        break;
                    }
                    case OpType.If:
                    {
                        Debug.Assert(
                            op.Jmp != null,
                            "'if' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to compile it"
                        );
                        outFile.WriteLine(
                            $$"""
                                // -- if --
                                if (!pop()) {
                                    goto addr_{{op.Jmp}};
                                }
                            """
                        );
                        break;
                    }
                    case OpType.Else:
                    {
                        Debug.Assert(
                            op.Jmp != null,
                            "'else' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to compile it"
                        );
                        outFile.WriteLine(
                            $"""
                                // -- else --
                                goto addr_{op.Jmp};
                            """
                        );
                        break;
                    }
                    case OpType.End:
                    {
                        Debug.Assert(
                            op.Jmp != null,
                            "'end' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to compile it"
                        );
                        outFile.WriteLine("    // -- end --");
                        if (ip + 1 != op.Jmp)
                        {
                            outFile.WriteLine($"    goto addr_{op.Jmp};");
                        }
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
                    case OpType.Dup:
                    {
                        outFile.WriteLine(
                            """
                                // -- dup --
                                push(stack.data[rsp - 1]);
                            """
                        );
                        break;
                    }
                    case OpType.Gt:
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
                    case OpType.Lt:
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
                    case OpType.Ge:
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
                    case OpType.Le:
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
                    case OpType.Ne:
                    {
                        outFile.WriteLine(
                            """
                                // -- ne --
                                {
                                    uint64_t a = pop();
                                    uint64_t b = pop();
                                    push(b != a ? 1ULL : 0ULL);
                                }
                            """
                        );
                        break;
                    }
                    case OpType.Swap:
                    {
                        outFile.WriteLine(
                            """
                                // -- swap --
                                {
                                    uintptr_t temp = stack.data[rsp - 2];
                                    stack.data[rsp - 2] = stack.data[rsp - 1];
                                    stack.data[rsp - 1] = temp;
                                }
                            """
                        );
                        break;
                    }
                    case OpType.Drop:
                    {
                        outFile.WriteLine(
                            """
                                // -- drop --
                                pop();
                            """
                        );
                        break;
                    }
                    case OpType.Over:
                    {
                        outFile.WriteLine(
                            """
                                // -- over --
                                push((uint64_t)stack.data[rsp - 2]);
                            """
                        );
                        break;
                    }
                    case OpType.Mem:
                    {
                        outFile.WriteLine(
                            $"""
                                // -- mem --
                                push((uintptr_t)&mem[0]);
                            """
                        );
                        break;
                    }
                    case OpType.Load:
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
                    case OpType.Store:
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
                    case OpType.Write:
                    {
                        outFile.WriteLine(
                            $$"""
                                // -- write --
                                {
                                    uint64_t fd = pop();
                                    uint64_t buf = pop();
                                    uint64_t count = pop();
                                    _write(fd, (const void*)buf, count);
                                }
                            """
                        );
                        break;
                    }
                    case OpType.Dup2:
                    {
                        outFile.WriteLine(
                            """
                                // -- 2dup --
                                {
                                    uint64_t b = (uint64_t)stack.data[rsp - 1];
                                    uint64_t a = (uint64_t)stack.data[rsp - 2];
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
            // destroy and exit
            outFile.WriteLine(
                $$"""
                addr_{{ip}}:
                    // exit
                    free(stack.data);
                    stack.data = NULL;
                    stack.size = 0;
                    stack.capacity = 0;
                    rsp = 0;
                    return 0;
                }

                """
            );
            /* strings
             * example:
             *  "hello, world":
             *   const unsigned char str_0[] = {0x68, 0x65, 0x6c, 0x6c, 0x6f, 0x20, 0x77, 0x6f, 0x72, 0x6c, 0x64};
             */
            foreach (var (str, index) in strs.Select((s, i) => (s, i)))
            {
                outFile.WriteLine(
                    $$"""
                    const unsigned char str_{{index}}[] = {{{string.Join(
                        ", ",
                        Encoding.UTF8.GetBytes(str).Select(b => $"0x{b:x2}")
                    )}}};
                    """
                );
            }
        }
    }
}
