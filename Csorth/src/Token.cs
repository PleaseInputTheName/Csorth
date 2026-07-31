using OneOf;

namespace Csorth.src
{
    public record class Token
    {
        public TokenType Typ { get; set; }
        public Loc Loc { get; set; }
        public OneOf<int, string> Value { get; set; }
    }
}
