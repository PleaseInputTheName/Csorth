namespace Csorth.src.CsorthExceptions
{
    public class CsorthSyntaxException : ApplicationException
    {
        public CsorthSyntaxException() { }

        public CsorthSyntaxException(string message)
            : base(message) { }

        public CsorthSyntaxException(string? message, Exception? innerException)
            : base(message, innerException) { }
    }
}
