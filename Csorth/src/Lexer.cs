using Csorth.src.CsorthExceptions;
using System.Text.RegularExpressions;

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

        private static IEnumerable<((Tokens token, object), int col)> LexLine(string line)
        {
            var col = FindCol(line, 0, x => !char.IsWhiteSpace(x));
            while (col < line.Length)
            {
                if (line[col] == '"')
                {
                    var colEnd = FindCol(line, col + 1, x => x == '"');
                    // TODO report the errors for unclosed string
                    if (line[colEnd] != '"')
                    {
                        throw new CsorthFormatException(
                            "could not find  '\"' to finish the first '\"'"
                        );
                    }
                    string textOfToken = line[(col + 1)..colEnd];
                    yield return ((Tokens.Str, Regex.Unescape(textOfToken)), col);
                    col = FindCol(line, colEnd + 1, x => !char.IsWhiteSpace(x));
                }
                else
                {
                    var colEnd = FindCol(line, col, char.IsWhiteSpace);
                    string textOfToken = line[col..colEnd];
                    if (int.TryParse(textOfToken, out var result))
                    {
                        yield return ((Tokens.Int, result), col);
                    }
                    else
                    {
                        yield return ((Tokens.Word, textOfToken), col);
                    }
                    col = FindCol(line, colEnd, x => !char.IsWhiteSpace(x));
                }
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
