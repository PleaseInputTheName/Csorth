namespace Csorth.src.Extensions
{
    public static class LocFormatExtensions
    {
        public static string FormatWithLoc(this string msg, Loc loc)
        {
            var (filePath, line, column) = loc;
            return $"{filePath}:{line}:{column}: {msg}";
        }
    }
}