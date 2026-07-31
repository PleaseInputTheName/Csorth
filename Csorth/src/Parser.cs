using Csorth.src.CsorthExceptions;
using System.Diagnostics;

namespace Csorth.src
{
    public static class Parser
    {
        static readonly Dictionary<string, OpType> BuildInWords = new()
        {
            // calculate
            ["+"] = OpType.Plus,
            ["-"] = OpType.Minus,
            ["="] = OpType.Equal,
            [">"] = OpType.Gt,
            ["<"] = OpType.Lt,
            [">="] = OpType.Ge,
            ["<="] = OpType.Le,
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

        // token:
        //  Typ = tokenType,
        //   tokenType: Token
        //  Loc = (filePath, row + 1, col + 1),
        //  ["value"] = tokenValue,
        //   tokenValue: object
        public static Op ParseTokenAsOp(Token token)
        {
            switch ((TokenType)token.Typ)
            {
                case TokenType.Word: // token.Value: string
                {
                    if (BuildInWords.TryGetValue(token.Value.AsT1, out OpType value))
                    {
                        return new() { Typ = value, Loc = token.Loc };
                    }
                    else
                    {
                        var (file_path, row, col) = token.Loc;
                        throw new CsorthFormatException(
                            $"{file_path}:{row}:{col}: unknown word '{token.Value}'"
                        );
                    }
                }
                case TokenType.Str:
                {
                    return new()
                    {
                        Typ = OpType.PushStr,
                        Value = token.Value,
                        Loc = token.Loc,
                    };
                }
                case TokenType.Int: // token.Value: int
                {
                    return new()
                    {
                        Typ = OpType.PushInt,
                        Value = token.Value,
                        Loc = token.Loc,
                    };
                }
                default:
                {
                    throw new UnreachableException();
                }
            }
        }
    }
}
