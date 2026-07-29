namespace Csorth.src
{
    public static class Loader
    {
        public static List<(Operations, ulong?)> LoadProgramFromFile(string filePath)
        {
            var res = new List<(Operations, ulong?)>();
            if (!Path.Exists(filePath))
            {
                throw new FileNotFoundException($"ERROR: could not load file {filePath}");
            }
            foreach (var token in Lexer.LexFile(filePath))
            {
                if (Parser.ParseTokenAsOp(token).TryGetValue("value", out var value))
                {
                    res.Add(((Operations)Parser.ParseTokenAsOp(token)["type"], (ulong)value));
                }
                else
                {
                    res.Add(((Operations)Parser.ParseTokenAsOp(token)["type"], null));
                }
            }
            return Crossreferencer.CrossreferenceBlocks(res);
        }
    }
}
