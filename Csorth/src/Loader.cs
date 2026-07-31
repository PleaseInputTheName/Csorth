namespace Csorth.src
{
    public static class Loader
    {
        public static ProgramType LoadProgramFromFile(string filePath)
        {
            var res = new ProgramType();
            if (!Path.Exists(filePath))
            {
                throw new FileNotFoundException($"ERROR: could not load file '{filePath}'");
            }
            foreach (var token in Lexer.LexFile(filePath))
            {
                var op = Parser.ParseTokenAsOp(token);
                if (op.Value.HasValue)
                {
                    res.Add(op);
                }
                else
                {
                    res.Add(new() { Typ = op.Typ, Loc = token.Loc, Value = token.Value });
                }
            }
            return Crossreferencer.CrossreferenceBlocks(res);
        }
    }
}
