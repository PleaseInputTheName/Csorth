using System.Diagnostics;

namespace Csorth.src.Compiletion
{
    public static class Compilation
    {
        const int MemCapacity = 640_000;

        public static void CompileProgram(List<(Op, ulong?)> program, string outFilePath)
        {
            using var outFile = new StreamWriter(outFilePath, append: false);
            outFile.WriteLine(
                """
                bits 64
                extern ExitProcess, __imp__write
                section .text
                dump:
                    sub     rsp, 72
                    lea     r9, [rsp + 63]
                    mov     byte [rsp + 63], 10
                    mov     r8d, 1
                    movabs  r10, -3689348814741910323
                .LBB0_1:
                    mov     rax, rcx
                    mul     r10
                    shr     rdx, 3
                    lea     eax, [rdx + rdx]
                    lea     eax, [rax + 4*rax]
                    mov     r11d, ecx
                    sub     r11d, eax
                    or      r11b, 48
                    mov     byte [r9 - 1], r11b
                    dec     r9
                    inc     r8d
                    cmp     rcx, 9
                    mov     rcx, rdx
                    ja      .LBB0_1
                    mov     ecx, 1
                    mov     rdx, r9
                    call    [rel __imp__write]
                    nop
                    add     rsp, 72
                    ret
                global _start
                _start:
                """
            );
            for (ulong ip = 0; ip < (ulong)program.Count; ip++)
            {
                var op = program[(int)ip];
                outFile.WriteLine($"addr_{ip}:");
                switch (op.Item1)
                {
                    case Op.Push:
                    {
                        outFile.WriteLine(
                            $"""
                                ;; -- push {op.Item2} --
                                push {op.Item2}
                            """
                        );
                        break;
                    }
                    case Op.Plus:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- plus --
                                pop rax
                                pop rbx
                                add rax, rbx
                                push rax
                            """
                        );
                        break;
                    }
                    case Op.Minus:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- minus --
                                pop rax
                                pop rbx
                                sub rbx, rax
                                push rbx
                            """
                        );
                        break;
                    }
                    case Op.Dump:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- dump --
                                pop rcx
                                call dump
                            """
                        );
                        break;
                    }
                    case Op.Equal:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- equal --
                                mov rcx, 0
                                mov rdx, 1
                                pop rax
                                pop rbx
                                cmp rax, rbx
                                cmove rcx, rdx
                                push rcx
                            """
                        );
                        break;
                    }
                    case Op.If:
                    {
                        Debug.Assert(
                            op.Item2 != null,
                            "'if' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to compile it"
                        );
                        outFile.WriteLine(
                            $"""
                                ;; -- if --
                                pop rax
                                test rax, rax
                                jz addr_{op.Item2}
                            """
                        );
                        break;
                    }
                    case Op.Else:
                    {
                        Debug.Assert(
                            op.Item2 != null,
                            "'else' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to compile it"
                        );
                        outFile.WriteLine(
                            $"""
                                ;; -- else --
                                jmp addr_{op.Item2}
                            addr_{ip + 1}:
                            """
                        );
                        break;
                    }
                    case Op.End:
                    {
                        Debug.Assert(
                            op.Item2 != null,
                            "'end' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to compile it"
                        );
                        outFile.WriteLine("    ;; -- end --");
                        if (ip + 1 != op.Item2)
                        {
                            outFile.WriteLine($"    jmp addr_{op.Item2}");
                        }
                        outFile.WriteLine($"addr_{ip + 1}:");
                        break;
                    }
                    case Op.Dup:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- dup --
                                pop rax
                                push rax
                                push rax
                            """
                        );
                        break;
                    }
                    case Op.Gt:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- gt --
                                mov rcx, 0
                                mov rdx, 1
                                pop rbx
                                pop rax
                                cmp rax, rbx
                                cmovg rcx, rdx
                                push rcx
                            """
                        );
                        break;
                    }
                    case Op.While:
                    {
                        outFile.WriteLine("    ;; -- while --");
                        break;
                    }
                    case Op.Do:
                    {
                        Debug.Assert(
                            op.Item2 != null,
                            "'do' instruction does not have a reference to the end of its block. Pleace call CrossreferenceBlocks() on the program before trying to compile it"
                        );
                        outFile.WriteLine(
                            $"""
                                ;; -- do --
                                pop rax
                                test rax, rax
                                jz addr_{op.Item2}
                            """
                        );
                        break;
                    }
                    case Op.Mem:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- mem --
                                push mem
                            """
                        );
                        break;
                    }
                    case Op.Load:
                    {
                        break;
                    }
                    default:
                        throw new UnreachableException();
                }
            }
            // exit
            outFile.WriteLine(
                $"""
                    ;; -- exit --
                    sub rsp, 28h
                    mov ecx, 0
                    call ExitProcess
                """
            );
            // bss
            outFile.WriteLine(
                $"""
                segment .bss
                mem: resb {MemCapacity}
                """
            );
        }
    }
}
