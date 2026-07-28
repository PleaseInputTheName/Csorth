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
                $"""
                bits 64

                extern ExitProcess
                extern __imp__write

                global _start

                section .data
                next_line:
                    db 10

                section .bss
                mem:
                    resb {MemCapacity}

                section .text
                dump:
                    sub rsp, 72
                    lea r9, [rsp + 63]
                    mov byte [rsp + 63], 10
                    mov r8d, 1
                    movabs r10, -3689348814741910323
                .LBB0_1:
                    mov rax, rcx
                    mul r10
                    shr rdx, 3
                    lea eax, [rdx + rdx]
                    lea eax, [rax + 4*rax]
                    mov r11d, ecx
                    sub r11d, eax
                    or  r11b, 48
                    mov byte [r9 - 1], r11b
                    dec r9
                    inc r8d
                    cmp rcx, 9
                    mov rcx, rdx
                    ja  .LBB0_1
                    mov ecx, 1
                    mov rdx, r9
                    push rbp
                    mov rbp, rsp
                    and rsp, -16
                    sub rsp, 32
                    call [rel __imp__write]
                    mov rsp, rbp
                    pop rbp
                    nop
                    add rsp, 72
                    ret

                _start:
                """
            );
            for (ulong ip = 0; ip < (ulong)program.Count; ip++)
            {
                var op = program[(int)ip];
                outFile.WriteLine($"addr_{ip}:");
                switch (op.Item1)
                {
                    case Operations.Push:
                    {
                        outFile.WriteLine(
                            $"""
                                ;; -- push {op.Item2} --
                                push {op.Item2}
                            """
                        );
                        break;
                    }
                    case Operations.Plus:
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
                    case Operations.Minus:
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
                    case Operations.Shr:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- shr --
                                pop rcx
                                pop rbx
                                shr rbx, cl
                                push rbx
                            """);
                        break;
                    }
                    case Operations.Shl:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- shl --
                                pop rcx
                                pop rbx
                                shl rbx, cl
                                push rbx
                            """);
                        break;
                    }
                    case Operations.Bor:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- bor --
                                pop rax
                                pop rbx
                                or rbx, rax
                                push rbx
                            """);
                        break;
                    }
                    case Operations.Band:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- band --
                                pop rax
                                pop rbx
                                and rbx, rax
                                push rbx
                            """);
                        break;
                    }
                    case Operations.Dump:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- dump --
                                pop rcx
                                push rbp
                                mov rbp, rsp
                                and rsp, -16
                                sub rsp, 32
                                call dump
                                mov rsp, rbp
                                pop rbp
                            """
                        );
                        break;
                    }
                    case Operations.Equal:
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
                    case Operations.If:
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
                    case Operations.Else:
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
                    case Operations.End:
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
                    case Operations.Dup:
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
                    case Operations.Gt:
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
                    case Operations.Lt:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- lt --
                                mov rcx, 0
                                mov rdx, 1
                                pop rbx
                                pop rax
                                cmp rax, rbx
                                cmovl rcx, rdx
                                push rcx
                            """
                        );
                        break;
                    }
                    case Operations.Ge:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- ge --
                                mov rcx, 0
                                mov rdx, 1
                                pop rbx
                                pop rax
                                cmp rax, rbx
                                cmovge rcx, rdx
                                push rcx
                            """
                        );
                        break;
                    }
                    case Operations.Le:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- le --
                                mov rcx, 0
                                mov rdx, 1
                                pop rbx
                                pop rax
                                cmp rax, rbx
                                cmovle rcx, rdx
                                push rcx
                            """
                        );
                        break;
                    }
                    case Operations.Swap:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- swap --
                                pop rax
                                pop rbx
                                push rax
                                push rbx
                            """);
                        break;
                    }
                    case Operations.Drop:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- drop --
                                add rsp, 8
                            """);
                        break;
                    }
                    case Operations.Over:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- over --
                                pop rbx
                                pop rax
                                push rax
                                push rbx
                                push rax
                            """);
                        break;
                    }
                    case Operations.While:
                    {
                        outFile.WriteLine("    ;; -- while --");
                        break;
                    }
                    case Operations.Do:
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
                    case Operations.Mem:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- mem --
                                lea rax, [rel mem]
                                push rax
                            """
                        );
                        break;
                    }
                    case Operations.Load:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- load --
                                pop rax
                                xor rbx, rbx
                                mov bl, [rax]
                                push rbx
                            """
                        );
                        break;
                    }
                    case Operations.Store:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- store --
                                pop rbx
                                pop rax
                                mov [rax], bl
                            """
                        );
                        break;
                    }
                    case Operations.Write:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- write --
                                pop r8
                                pop rdx
                                pop rcx
                                push rbp
                                mov rbp, rsp
                                and rsp, -16
                                sub rsp, 32
                                call [rel __imp__write]
                                mov rsp, rbp
                                pop rbp
                            """);
                        break;
                    }
                    case Operations.Dup2:
                    {
                        outFile.WriteLine(
                            """
                                ;; -- 2dup --
                                pop rbx
                                pop rax
                                push rax
                                push rbx
                                push rax
                                push rbx
                            """);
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
                    push rbp
                    mov rbp, rsp
                    and rsp, -16
                    sub rsp, 32
                    mov rcx, 0
                    call ExitProcess
                    mov rsp, rbp
                    pop rbp
                """
            );
        }
    }
}
