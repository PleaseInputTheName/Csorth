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
                if (Parser.ParseTokenAsOp(token).TryGetValue("value", out var value))
                {
                    res.Add(new() { ["type"] = (Operations)Parser.ParseTokenAsOp(token)["type"], ["value"] = value });
                }
                else
                {
                    res.Add(new() { ["type"] = (Operations)Parser.ParseTokenAsOp(token)["type"], ["value"] = token["value"] });
                }
            }
            return Crossreferencer.CrossreferenceBlocks(res);
        }
    }
}
