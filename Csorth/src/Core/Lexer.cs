using Csorth.src.CsorthExceptions;
using Csorth.src.Extensions;
using Csorth.src.Types;
using OneOf;
using System.Text.RegularExpressions;

namespace Csorth.src.Core
{
    public static class Lexer
    {
        public static IEnumerable<Token> LexFile(string filePath)
        {
            foreach (
                var (line, row) in File.ReadLines(filePath).Select((str, index) => (str, index))
            )
            {
                // tokenType: Token
                // tokenValue: object
                // col: int
                foreach (var ((tokenType, tokenValue), col) in LexLine(filePath, row, line.Split("//")[0]))
                {
                    yield return new() { Typ = tokenType, Loc = (filePath, row + 1, col + 1), Value = tokenValue };
                }
            }
        }

        private static IEnumerable<((TokenType token, OneOf<int, string, char>), int col)> LexLine(string filePath, int row, string line)
        {
            var col = FindCol(line, 0, x => !char.IsWhiteSpace(x));
            while (col < line.Length)
            {
                var loc = (filePath, row + 1, col + 1);
                if (line[col] == '"')
                {
                    var colEnd = FindCol(line, col + 1, x => x == '"');
                    // TODO report the errors for unclosed string
                    if (colEnd >= line.Length || line[colEnd] != '"')
                    {
                        throw new CsorthSyntaxException(
                            $"ERROR: unclosed string literal".FormatWithLoc(loc)
                        );
                    }
                    string textOfToken = line[(col + 1)..colEnd];
                    yield return ((TokenType.Str, Regex.Unescape(textOfToken)), col);
                    col = FindCol(line, colEnd + 1, x => !char.IsWhiteSpace(x));
                }
                else if (line[col] == '\'')
                {
                    var colEnd = FindCol(line, col + 1, x => x == '\'');
                    if (colEnd >= line.Length || line[colEnd] != '\'')
                    {
                        throw new CsorthSyntaxException(
                            $"ERROR: unclosed character literal".FormatWithLoc(loc)
                        );
                    }
                    string textOfToken = line[(col + 1)..colEnd];
                    yield return ((TokenType.Char, Regex.Unescape(textOfToken)[0]), col);
                    col = FindCol(line, colEnd + 1, x => !char.IsWhiteSpace(x));
                }
                else
                {
                    var colEnd = FindCol(line, col, char.IsWhiteSpace);
                    string textOfToken = line[col..colEnd];
                    if (int.TryParse(textOfToken, out var result))
                    {
                        yield return ((TokenType.Int, result), col);
                    }
                    else
                    {
                        yield return ((TokenType.Word, textOfToken), col);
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
