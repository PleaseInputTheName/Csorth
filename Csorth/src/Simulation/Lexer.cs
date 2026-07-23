namespace Csorth.src.Simulation
{
    public static class Lexer
    {
        public static IEnumerable<(string filePath, int row, int col, string word)> LexFile(
            string filePath
        )
        {
            foreach (
                var (line, row) in File.ReadLines(filePath).Select((str, index) => (str, index))
            )
            {
                foreach (var (word, col) in LexLine(line.Split("//")[0]))
                {
                    yield return (filePath, row, col, word);
                }
            }
        }

        private static IEnumerable<(string token, int col)> LexLine(string line)
        {
            var col = FindCol(line, 0, x => !char.IsWhiteSpace(x));
            while (col < line.Length)
            {
                var colEnd = FindCol(line, col, x => char.IsWhiteSpace(x));
                yield return (line[col..colEnd], col);
                col = FindCol(line, colEnd, x => !char.IsWhiteSpace(x));
            }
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
