using Csorth.src.CsorthExceptions;
using System.Diagnostics;

namespace Csorth.src
{
    public static class Parser
    {
        static readonly Dictionary<string, Operations> BuildInWords = new()
        {
            ["+"] = Operations.Plus,
            ["-"] = Operations.Minus,
            ["dump"] = Operations.Dump,
            ["="] = Operations.Equal,
            [">"] = Operations.Gt,
            ["<"] = Operations.Lt,
            [">="] = Operations.Ge,
            ["<="] = Operations.Le,
            ["shr"] = Operations.Shr,
            ["shl"] = Operations.Shl,
            ["bor"] = Operations.Bor,
            ["band"] = Operations.Band,
            ["if"] = Operations.If,
            ["else"] = Operations.Else,
            ["end"] = Operations.End,
            ["dup"] = Operations.Dup,
            ["2dup"] = Operations.Dup2,
            ["swap"] = Operations.Swap,
            ["drop"] = Operations.Drop,
            ["over"] = Operations.Over,
            ["while"] = Operations.While,
            ["do"] = Operations.Do,
            ["mem"] = Operations.Mem,
            ["."] = Operations.Store,
            [","] = Operations.Load,
            ["write"] = Operations.Write,
        };

        // token:
        //  ["type"] = tokenType,
        //   tokenType: Token
        //  ["loc"] = (filePath, row + 1, col + 1),
        //  ["value"] = tokenValue,
        //   tokenValue: object
        public static Dictionary<string, object> ParseTokenAsOp(Dictionary<string, object> token)
        {
            switch ((Tokens)token["type"])
            {
                case Tokens.Word: // token["value"]: string
                {
                    if (BuildInWords.TryGetValue((string)token["value"], out Operations value))
                    {
                        return new() { ["type"] = value, ["loc"] = token["loc"] };
                    }
                    else
                    {
                        var (file_path, row, col) = ((string, int, int))token["loc"];
                        throw new CsorthFormatException(
                            $"{file_path}:{row}:{col}: unknown word '{(string)token["value"]}'"
                        );
                    }
                }
                case Tokens.Str:
                {
                    return new()
                    {
                        ["type"] = Operations.PushStr,
                        ["value"] = token["value"],
                        ["loc"] = token["loc"],
                    };
                }
                case Tokens.Int: // token["value"]: int
                {
                    return new()
                    {
                        ["type"] = Operations.PushInt,
                        ["value"] = (ulong)(int)token["value"],
                        ["loc"] = token["loc"],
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
