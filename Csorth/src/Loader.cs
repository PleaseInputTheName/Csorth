using Csorth.src.Simulation;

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
                res.Add(Parser.ParseTokenAsOp(token));
            }
            return Crossreferencer.CrossreferenceBlocks(res);
        }
    }
}
