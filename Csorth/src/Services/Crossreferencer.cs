using Csorth.src.CsorthExceptions;
using Csorth.src.Extensions;
using Csorth.src.Types;
using System.Diagnostics;

namespace Csorth.src.Services
{
    public static class Crossreferencer
    {
        static readonly Dictionary<string, OpType> BuildInWords = new()
        {
            // calculate
            ["+"] = OpType.Plus,
            ["-"] = OpType.Minus,
            ["*"] = OpType.Mul,
            ["mod"] = OpType.Mod,
            ["="] = OpType.Equal,
            [">"] = OpType.Gt,
            ["<"] = OpType.Lt,
            [">="] = OpType.Ge,
            ["<="] = OpType.Le,
            ["!="] = OpType.Ne,
            ["shr"] = OpType.Shr,
            ["shl"] = OpType.Shl,
            ["bor"] = OpType.Bor,
            ["band"] = OpType.Band,
            // condition control statement
            ["if"] = OpType.If,
            ["else"] = OpType.Else,
            ["end"] = OpType.End,
            ["while"] = OpType.While,
            ["do"] = OpType.Do,
            ["macro"] = OpType.Macro,
            ["include"] = OpType.Include,
            // stack
            ["dup"] = OpType.Dup,
            ["2dup"] = OpType.Dup2,
            ["swap"] = OpType.Swap,
            ["drop"] = OpType.Drop,
            ["over"] = OpType.Over,
            // memory
            ["mem"] = OpType.Mem,
            ["."] = OpType.Store,
            [","] = OpType.Load,
            ["dump"] = OpType.Dump,
            ["write"] = OpType.Write,
        };

        // compile tokens to program
        public static ProgramType CrossreferenceBlocks(List<Token> tokens)
        {
            // set the max size of tokens
            const int TokenBufferSize = 1000;
            var stack = new Stack<int>();
            var program = new ProgramType();
            var rtokens = new List<Token>([.. tokens.AsEnumerable().Reverse()]);
            var macros = new Dictionary<string, Macro>();

            if (rtokens.Count >= TokenBufferSize)
            {
                throw new CsorthBufferException("size of tokens is greater than TokenBufferSize");
            }

            int ip = 0;
            while (rtokens.Count > 0)
            {
                Op? op;

                // parse tokens as Ops
                {
                    var token = rtokens.Pop();
                    switch (token.Typ)
                    {
                        case TokenType.Word: // token.Value: string
                        {
                            if (BuildInWords.TryGetValue(token.Value.AsT1, out OpType value))
                            {
                                op = new() { Typ = value, Loc = token.Loc };
                            }
                            else if (macros.TryGetValue(token.Value.AsT1, out var macro))
                            {
                                rtokens.AddRange([.. macro.Tokens.AsEnumerable().Reverse()]);
                                continue;
                            }
                            else
                            {
                                var (file_path, row, col) = token.Loc;
                                throw new CsorthSyntaxException(
                                    $"{file_path}:{row}:{col}: unknown word '{token.Value.AsT1}'"
                                );
                            }
                            break;
                        }
                        case TokenType.Int: // token.Value: int
                        {
                            op = new()
                            {
                                Typ = OpType.PushInt,
                                Value = token.Value,
                                Loc = token.Loc,
                            };
                            break;
                        }
                        case TokenType.Str:
                        {
                            op = new()
                            {
                                Typ = OpType.PushStr,
                                Value = token.Value,
                                Loc = token.Loc,
                            };
                            break;
                        }
                        default:
                        {
                            throw new UnreachableException();
                        }
                    }
                }

                // crossrederence
                {
                    switch (op.Typ)
                    {
                        case OpType.If:
                        {
                            program.Add(op);
                            stack.Push(ip);
                            ip++;
                            break;
                        }
                        case OpType.Else:
                        {
                            program.Add(op);
                            var ifIp = stack.Pop();
                            // deal with the 'else' that not used for 'if'
                            if (program[ifIp].Typ != OpType.If)
                            {
                                throw new CsorthSyntaxException(
                                    $"ERROR: 'else' can only be used in 'if'-blocks".FormatWithLoc(op.Loc)
                                );
                            }
                            program[ifIp].Jmp = ip + 1;
                            stack.Push(ip);
                            ip++;
                            break;
                        }
                        case OpType.End:
                        {
                            program.Add(op);
                            var blockIp = stack.Pop();
                            switch (program[blockIp].Typ)
                            {
                                case OpType.If:
                                case OpType.Else:
                                {
                                    program[blockIp].Jmp = ip;
                                    program[ip].Jmp = ip + 1;
                                    break;
                                }
                                case OpType.Do:
                                {
                                    if (program[blockIp].Jmp is null)
                                    {
                                        throw new CsorthSyntaxException(
                                            $"ERROR: the argument after 'do' should not be null".FormatWithLoc(op.Loc)
                                        );
                                    }
                                    program[ip].Jmp = program[blockIp].Jmp;
                                    program[blockIp].Jmp = ip + 1;
                                    break;
                                }
                                default:
                                // deal with other cases
                                {
                                    throw new CsorthSyntaxException(
                                        $"ERROR: 'end' can only close 'if', 'else' or 'do' blocks for now".FormatWithLoc(op.Loc)
                                    );
                                }
                            }
                            ip++;
                            break;
                        }
                        case OpType.While:
                        {
                            program.Add(op);
                            stack.Push(ip);
                            ip++;
                            break;
                        }
                        case OpType.Do:
                        {
                            program.Add(op);
                            var whileIp = stack.Pop();
                            program[ip].Jmp = whileIp;
                            stack.Push(ip);
                            ip++;
                            break;
                        }
                        case OpType.Include:
                        {
                            // deal with empty tokens
                            if (rtokens.Count == 0)
                            {
                                throw new CsorthSyntaxException(
                                    "ERROR: expected path to the include file but found nothing".FormatWithLoc(op.Loc)
                                );
                            }
                            var token = rtokens.Pop();
                            // deal with wrong types of the path to the include file
                            if (token.Typ != TokenType.Str)
                            {
                                throw new CsorthSyntaxException(
                                    $"ERROR: expected path to the include file to be {TokenType.Str.GetReadableName()} but found {token.Typ.GetReadableName()}".FormatWithLoc(op.Loc)
                                );
                            }

                            // deal with the include file not found
                            try
                            {
                                rtokens.AddRange([.. Lexer.LexFile(token.Value.AsT1).Reverse()]);
                            }
                            catch (FileNotFoundException)
                            {
                                throw new CsorthSyntaxException(
                                    $"ERROR: file '{token.Value.AsT1}' not found".FormatWithLoc(token.Loc)
                                );
                            }
                            break;
                        }
                        case OpType.Macro:
                        {
                            // deal with empty tokens
                            if (rtokens.Count == 0)
                            {
                                throw new CsorthSyntaxException(
                                    "ERROR: expected macro name but found nothing".FormatWithLoc(op.Loc)
                                );
                            }
                            var token = rtokens.Pop();
                            // deal with wrong types of the names of macros
                            if (token.Typ != TokenType.Word)
                            {
                                throw new CsorthSyntaxException(
                                    $"ERROR: expected macro name to be {TokenType.Word.GetReadableName()} but found {token.Typ.GetReadableName()}".FormatWithLoc(op.Loc)
                                );
                            }
                            // deal with redifintion macros
                            if (macros.TryGetValue(token.Value.AsT1, out Macro? value))
                            {
                                throw new CsorthSyntaxException(
                                    $"ERROR: redifinition of already existing macro '{token.Value.AsT1}'\n".FormatWithLoc(token.Loc) +
                                    $"NOTE: the first definition is located here"
                                    .FormatWithLoc(value.Loc)
                                );
                            }
                            // check the name if is in Built-in Words
                            if (BuildInWords.ContainsKey(token.Value.AsT1))
                            {
                                throw new CsorthSyntaxException(
                                    $"ERROR: redifinition of a built-in word '{token.Value.AsT1}'".FormatWithLoc(token.Loc)
                                );
                            }

                            var macro = new Macro() { Loc = op.Loc, Tokens = [] };
                            macros[token.Value.AsT1] = macro;

                            // add the operations to macro.Tokens
                            while (rtokens.Count > 0)
                            {
                                token = rtokens.Pop();
                                if (token.Typ == TokenType.Word && token.Value.AsT1 == "end")
                                {
                                    break;
                                }
                                else
                                {
                                    macro.Tokens.Add(token);
                                }
                            }
                            if (token.Typ != TokenType.Word || token.Value.AsT1 != "end")
                            {
                                throw new CsorthSyntaxException(
                                    $"ERROR: expected 'end' but got {token.Value.AsT1}".FormatWithLoc(token.Loc)
                                );
                            }
                            Console.WriteLine("[INFO] Successfully added a macro definition");
                            // no ip++ in macro case
                            break;
                        }
                        default:
                        {
                            program.Add(op);
                            ip++;
                            break;
                        }
                    }
                }
            }
            if (stack.Count > 0)
            {
                throw new CsorthSyntaxException($"ERROR: unclosed block".FormatWithLoc(program[stack.Pop()].Loc));
            }
            return program;
        }
    }
}
