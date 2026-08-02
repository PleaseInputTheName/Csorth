namespace Csorth.src.Types
{
    public enum OpType
    {
        PushInt,
        PushStr,

        // calculate
        Plus,
        Minus,
        Mod,
        Mul,
        Gt,
        Lt,
        Ge,
        Le,
        Ne,
        Shr,
        Shl,
        Bor,
        Band,
        Equal,
        Dump,

        // condition control statement
        If,
        End,
        Else,
        While,
        Do,
        Macro,
        Include,

        // stack
        Dup,
        Dup2,
        Swap,
        Drop,
        Over,

        // memory
        Mem,
        Load,
        Store,
        Write,
        Count,
    }
}
