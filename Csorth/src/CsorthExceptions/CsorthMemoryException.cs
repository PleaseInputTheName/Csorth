namespace Csorth.src.CsorthExceptions
{
    public class CsorthMemoryException : ApplicationException
    {
        public CsorthMemoryException() { }

        public CsorthMemoryException(string message)
            : base(message) { }

        public CsorthMemoryException(string? message, Exception? innerException)
            : base(message, innerException) { }
    }
}
