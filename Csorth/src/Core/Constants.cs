using Csorth.src.Types;

namespace Csorth.src.Core
{
    public static class Constants
    {
        public static readonly Dictionary<string, OpType> BuildInWords = new()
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
    }
}