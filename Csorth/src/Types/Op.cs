using OneOf;

namespace Csorth.src.Types
{
    public record class Op
    {
        public OpType Typ { get; set; }
        public Loc Loc { get; set; }
        public int? Jmp { get; set; } = null;
        public OneOf<int, string>? Value { get; set; } = null;
    }
}
