namespace Csorth.src.Services
{
    public static class Loader
    {
        public static ProgramType LoadProgramFromFile(string filePath)
        {
            return !Path.Exists(filePath)
                ? throw new FileNotFoundException($"ERROR: could not load file '{filePath}'")
                : Crossreferencer.CrossreferenceBlocks([.. Lexer.LexFile(filePath)]);
        }
    }
}
