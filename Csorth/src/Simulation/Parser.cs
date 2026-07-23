namespace Csorth.src.Simulation
{
    public static class Parser
    {
        public static (Op, ulong?) ParseTokenAsOp(
            (string filePath, int row, int col, string word) token
        )
        {
            var (filePath, row, col, word) = token;
            switch (word)
            {
                case "+":
                    return (Op.Plus, null);
                case "-":
                    return (Op.Minus, null);
                case "dump":
                    return (Op.Dump, null);
                case "=":
                    return (Op.Equal, null);
                case "if":
                    return (Op.If, null);
                case "end":
                    return (Op.End, null);
                case "else":
                    return (Op.Else, null);
                case "dup":
                    return (Op.Dup, null);
                case ">":
                    return (Op.Gt, null);
                case "while":
                    return (Op.While, null);
                case "do":
                    return (Op.Do, null);
                case "mem":
                    return (Op.Mem, null);
                case ".":
                    return (Op.Store, null);
                case ",":
                    return (Op.Load, null);
                default:
                    try
                    {
                        return (Op.Push, ulong.Parse(word));
                    }
                    catch (FormatException e)
                    {
                        throw new FormatException($"{filePath}:{row}:{col}: {e.Message}");
                    }
            }
        }
    }
}
