namespace Csorth.src
{
    public static class Lexer
    {
        public static IEnumerable<Dictionary<string, object>> LexFile(string filePath)
        {
            foreach (
                var (line, row) in File.ReadLines(filePath).Select((str, index) => (str, index))
            )
            {
                // tokenType: Token
                // tokenValue: object
                // col: int
                foreach (var ((tokenType, tokenValue), col) in LexLine(line.Split("//")[0]))
                {
                    yield return new()
                    {
                        ["type"] = tokenType,
                        ["loc"] = (filePath, row + 1, col + 1),
                        ["value"] = tokenValue,
                    };
                }
            }
        }

        private static IEnumerable<((Token token, object), int col)> LexLine(string line)
        {
            var col = FindCol(line, 0, x => !char.IsWhiteSpace(x));
            while (col < line.Length)
            {
                var colEnd = FindCol(line, col, char.IsWhiteSpace);
                yield return (LexWord(line[col..colEnd]), col);
                col = FindCol(line, colEnd, x => !char.IsWhiteSpace(x));
            }
        }

        private static (Token token, object result) LexWord(string textOfToken)
        {
            if (int.TryParse(textOfToken, out var result))
            {
                return (Token.Int, result);
            }
            return (Token.Word, textOfToken);
        }

        private static int FindCol(string line, int start, Predicate<char> predicate)
        {
            while (start < line.Length && !predicate(line[start]))
            {
                start++;
            }
            return start;
        }
    }
}
