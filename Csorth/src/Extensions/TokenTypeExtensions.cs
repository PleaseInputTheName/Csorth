using Csorth.src.Types;
using System.Diagnostics;

namespace Csorth.src.Extensions
{
    public static class TokenTypeExtensions
    {
        public static string GetReadableName(this TokenType typ)
        {
            switch (typ)
            {
                case TokenType.Word:
                    return "word";
                case TokenType.Int:
                    return "integer";
                case TokenType.Str:
                    return "string";
#if DEBUG
                default:
                    throw new UnreachableException();
#endif
            }
        }
    }
}
