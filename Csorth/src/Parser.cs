namespace Csorth.src
{
    public static class Parser
    {
        public static (Operations, ulong?) ParseTokenAsOp(
            (string filePath, int row, int col, string word) token
        )
        {
            var (filePath, row, col, word) = token;
            switch (word)
            {
                case "+":
                    return (Operations.Plus, null);
                case "-":
                    return (Operations.Minus, null);
                case "shr":
                    return (Operations.Shr, null);
                case "shl":
                    return (Operations.Shl, null);
                case "bor":
                    return (Operations.Bor, null);
                case "band":
                    return (Operations.Band, null);
                case "dump":
                    return (Operations.Dump, null);
                case "=":
                    return (Operations.Equal, null);
                case "if":
                    return (Operations.If, null);
                case "end":
                    return (Operations.End, null);
                case "else":
                    return (Operations.Else, null);
                case "dup":
                    return (Operations.Dup, null);
                case ">":
                    return (Operations.Gt, null);
                case "<":
                    return (Operations.Lt, null);
                case ">=":
                    return (Operations.Ge, null);
                case "<=":
                    return (Operations.Le, null);
                case "swap":
                    return (Operations.Swap, null);
                case "drop":
                    return (Operations.Drop, null);
                case "over":
                    return (Operations.Over, null);
                case "while":
                    return (Operations.While, null);
                case "do":
                    return (Operations.Do, null);
                case "mem":
                    return (Operations.Mem, null);
                case ".":
                    return (Operations.Store, null);
                case ",":
                    return (Operations.Load, null);
                case "write":
                    return (Operations.Write, null);
                case "2dup":
                    return (Operations.Dup2, null);
                default:
                    try
                    {
                        return (Operations.Push, ulong.Parse(word));
                    }
                    catch (FormatException e)
                    {
                        throw new FormatException($"{filePath}:{row}:{col}: {e.Message}");
                    }
            }
        }
    }
}
