namespace Csorth.src
{
    public class CsorthFormatException : ApplicationException
    {
        public CsorthFormatException() { }

        public CsorthFormatException(string message)
            : base(message) { }

        public CsorthFormatException(string? message, Exception? innerException)
            : base(message, innerException) { }
    }
}
