namespace Csorth.src.Types
{
    public record class Macro
    {
        public Loc Loc { get; set; }
        public List<Token> Tokens { get; set; } = [];
    }
}
